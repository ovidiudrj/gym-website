using GymWebApp.Data;
using GymWebApp.Models;
using GymWebApp.Services;
using Microsoft.EntityFrameworkCore;

namespace GymWebApp.Tests
{
    public class BookingServiceTests
    {
        private static readonly DateOnly Tomorrow = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

        private static ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        private static BookingService CreateService(ApplicationDbContext context)
        {
            return new BookingService(context, new SubscriptionService(context));
        }

        private static async Task<int> AddSessionTomorrowAsync(ApplicationDbContext context, int capacity)
        {
            var session = new ClassSession
            {
                FitnessClass = new FitnessClass { Name = "Box", Duration = 60, Capacity = capacity },
                DayOfWeek = Tomorrow.DayOfWeek,
                StartTime = new TimeOnly(18, 0)
            };
            context.ClassSessions.Add(session);
            await context.SaveChangesAsync();
            return session.Id;
        }

        private static async Task AddActiveSubscriptionAsync(ApplicationDbContext context, string userId)
        {
            context.Subscriptions.Add(new Subscription
            {
                UserId = userId,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(30)
            });
            await context.SaveChangesAsync();
        }

        [Fact]
        public async Task Book_ValidBooking_ReturnsNullAndSaves()
        {
            var context = CreateContext();
            var service = CreateService(context);
            var sessionId = await AddSessionTomorrowAsync(context, capacity: 10);
            await AddActiveSubscriptionAsync(context, "user1");

            var result = await service.BookAsync("user1", sessionId, Tomorrow);

            Assert.Null(result);
            Assert.Equal(1, await context.ClassSessionBookings.CountAsync());
        }

        [Fact]
        public async Task Book_NoSubscription_ReturnsError()
        {
            var context = CreateContext();
            var service = CreateService(context);
            var sessionId = await AddSessionTomorrowAsync(context, capacity: 10);

            var result = await service.BookAsync("user1", sessionId, Tomorrow);

            Assert.Equal("You need an active membership to book a class.", result);
        }

        [Fact]
        public async Task Book_WrongDay_ReturnsError()
        {
            var context = CreateContext();
            var service = CreateService(context);
            var sessionId = await AddSessionTomorrowAsync(context, capacity: 10);
            await AddActiveSubscriptionAsync(context, "user1");

            var result = await service.BookAsync("user1", sessionId, Tomorrow.AddDays(1));

            Assert.Equal("This session is not available on the selected date.", result);
        }

        [Fact]
        public async Task Book_Twice_ReturnsError()
        {
            var context = CreateContext();
            var service = CreateService(context);
            var sessionId = await AddSessionTomorrowAsync(context, capacity: 10);
            await AddActiveSubscriptionAsync(context, "user1");
            await service.BookAsync("user1", sessionId, Tomorrow);

            var result = await service.BookAsync("user1", sessionId, Tomorrow);

            Assert.Equal("You already booked this session.", result);
        }

        [Fact]
        public async Task Book_FullClass_ReturnsError()
        {
            var context = CreateContext();
            var service = CreateService(context);
            var sessionId = await AddSessionTomorrowAsync(context, capacity: 1);
            await AddActiveSubscriptionAsync(context, "user1");
            await AddActiveSubscriptionAsync(context, "user2");
            await service.BookAsync("user2", sessionId, Tomorrow);

            var result = await service.BookAsync("user1", sessionId, Tomorrow);

            Assert.Equal("This session is full.", result);
        }

        [Fact]
        public async Task Cancel_PastSession_ReturnsError()
        {
            var context = CreateContext();
            var service = CreateService(context);
            var sessionId = await AddSessionTomorrowAsync(context, capacity: 10);
            var booking = new ClassSessionBooking
            {
                UserId = "user1",
                ClassSessionId = sessionId,
                Date = DateOnly.FromDateTime(DateTime.Today.AddDays(-1))
            };
            context.ClassSessionBookings.Add(booking);
            await context.SaveChangesAsync();

            var result = await service.CancelBookingAsync("user1", booking.Id);

            Assert.Equal("You can't cancel a session that has already started.", result);
        }
    }
}