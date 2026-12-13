using GymWebApp.Data;
using GymWebApp.Models;
using GymWebApp.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration.UserSecrets;

namespace GymWebApp.Services
{
    public class BookingService : IBookingService
    {
        private readonly ApplicationDbContext _context;
        private readonly ISubscriptionService _subscriptionService;

        public BookingService(ApplicationDbContext context, ISubscriptionService subscriptionService)
        {
            _context = context;
            _subscriptionService = subscriptionService;
        }

        public async Task<List<ScheduleItemViewModel>> GetWeeklyScheduleAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var nowTime = TimeOnly.FromDateTime(DateTime.Now);
            var lastDay = today.AddDays(7);

            //toate sesiunile 

            var sessions = await _context.ClassSessions
                .Include(s => s.FitnessClass)
                .ThenInclude(c => c!.Trainer)
                .ToListAsync();

            var bookingCounts = await _context.ClassSessionBookings
                .Where(b => b.Date >= today && b.Date < lastDay)
                .GroupBy(b => new { b.ClassSessionId, b.Date })
                .Select(g => new { g.Key.ClassSessionId, g.Key.Date, Count = g.Count() })
                .ToListAsync();

            var schedule = new List<ScheduleItemViewModel>();

            for (var date = today; date < lastDay; date = date.AddDays(1))
            {
                foreach (var session in sessions.Where(s => s.DayOfWeek == date.DayOfWeek))
                {
                    if (date == today && session.StartTime <= nowTime)
                        continue;

                    var booked = bookingCounts
                        .FirstOrDefault(b => b.ClassSessionId == session.Id && b.Date == date)?.Count ?? 0;

                    schedule.Add(new ScheduleItemViewModel
                    {
                        Session = session,
                        Date = date,
                        SpotsLeft = session.FitnessClass!.Capacity - booked
                    });
                }
            }

            return schedule.OrderBy(i => i.Date).ThenBy(i => i.Session.StartTime).ToList();
        }

        public async Task<string?> BookAsync(string userId, int classSessionId, DateOnly date)
        {
            if (!await _subscriptionService.HasActiveSubscriptionAsync(userId))
                return "You need an active membership to book a class.";

            if (!await IsValidDateAsync(classSessionId, date))
                return "This session is not available on the selected date.";

            if (await AlreadyBookedAsync(userId, classSessionId, date))
                return "You already booked this session.";

            if (await ClassFullAsync(classSessionId, date))
                return "This session is full.";

            _context.ClassSessionBookings.Add(new ClassSessionBooking
            {
                UserId = userId,
                ClassSessionId = classSessionId,
                Date = date
            });

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return "You already booked this session.";
            }

            return null;
        }

        private async Task<bool> IsValidDateAsync(int classSessionId, DateOnly date)
        {
            var session = await _context.ClassSessions.FindAsync(classSessionId);

            if (session == null)
                return false;

            var today = DateOnly.FromDateTime(DateTime.Today);

            if (date < today || date >= today.AddDays(7))
                return false;

            if (date.DayOfWeek != session.DayOfWeek)
                return false;

            if (date == today && session.StartTime <= TimeOnly.FromDateTime(DateTime.Now))
                return false;

            return true;
        }

        private async Task<bool> AlreadyBookedAsync(string userId, int classSessionId, DateOnly date)
        {
            return await _context.ClassSessionBookings
                .AnyAsync(c => c.UserId == userId && c.ClassSessionId == classSessionId && c.Date == date);
        }

        private async Task<bool> ClassFullAsync(int classSessionId, DateOnly date)
        {
            var session = await _context.ClassSessions
                .Include(c => c.FitnessClass)
                .FirstOrDefaultAsync(c => c.Id == classSessionId);

            if (session == null)
                return true;

            var booked = await _context.ClassSessionBookings
                .CountAsync(c => c.ClassSessionId == classSessionId && c.Date == date);

            return booked >= session.FitnessClass!.Capacity;
        }

        public async Task<List<ClassSessionBooking>> GetUserBookingsAsync(string userId)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            return await _context.ClassSessionBookings
                .Include(b => b.ClassSession)
                    .ThenInclude(s => s!.FitnessClass)
                        .ThenInclude(c => c!.Trainer)
                .Where(b => b.UserId == userId && b.Date >= today)
                .OrderBy(b => b.Date)
                .ThenBy(b => b.ClassSession!.StartTime)
                .ToListAsync();
        }

        public async Task<string?> CancelBookingAsync(string userId, int bookingId)
        {
            var booking = await _context.ClassSessionBookings
                .Include(b => b.ClassSession)
                .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId);

            if (booking == null)
                return "Booking not found.";

            var today = DateOnly.FromDateTime(DateTime.Today);
            var now = TimeOnly.FromDateTime(DateTime.Now);

            if (booking.Date < today || (booking.Date == today && booking.ClassSession!.StartTime <= now))
                return "You can't cancel a session that has already started.";

            _context.ClassSessionBookings.Remove(booking);
            await _context.SaveChangesAsync();

            return null;
        }
    }
}
    

