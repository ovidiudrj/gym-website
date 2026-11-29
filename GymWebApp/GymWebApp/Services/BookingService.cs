using GymWebApp.Data;
using GymWebApp.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GymWebApp.Services
{
    public class BookingService : IBookingService
    {
        private readonly ApplicationDbContext _context;

        public BookingService(ApplicationDbContext context)
        {
            _context = context;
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
    }
}
