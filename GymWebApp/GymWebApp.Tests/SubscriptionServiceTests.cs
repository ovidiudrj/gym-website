using GymWebApp.Data;
using GymWebApp.Models;
using GymWebApp.Services;
using Microsoft.EntityFrameworkCore;

namespace GymWebApp.Tests
{
    public class SubscriptionServiceTests
    {
        private static ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task HasActiveSubscription_NoSubscription_ReturnsFalse()
        {
            var context = CreateContext();
            var service = new SubscriptionService(context);

            var result = await service.HasActiveSubscriptionAsync("user1");

            Assert.False(result);
        }

        [Fact]
        public async Task AddSubscription_MakesUserActive()
        {
            var context = CreateContext();
            var service = new SubscriptionService(context);
            var plan = new MembershipPlan { Name = "Basic", Price = 100, DurationDays = 30 };
            context.MembershipPlans.Add(plan);
            await context.SaveChangesAsync();

            var subscription = await service.AddSubscriptionAsync("user1", plan);

            Assert.True(await service.HasActiveSubscriptionAsync("user1"));
            Assert.Equal(DateTime.Today.AddDays(30), subscription.EndDate);
        }

        [Fact]
        public async Task HasActiveSubscription_ExpiredSubscription_ReturnsFalse()
        {
            var context = CreateContext();
            var service = new SubscriptionService(context);
            context.Subscriptions.Add(new Subscription
            {
                UserId = "user1",
                StartDate = DateTime.Today.AddDays(-31),
                EndDate = DateTime.Today.AddDays(-1)
            });
            await context.SaveChangesAsync();

            var result = await service.HasActiveSubscriptionAsync("user1");

            Assert.False(result);
        }
    }
}