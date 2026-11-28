using GymWebApp.Data;
using GymWebApp.Models;
using Microsoft.EntityFrameworkCore;

namespace GymWebApp.Services
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly ApplicationDbContext _context;
        public SubscriptionService(ApplicationDbContext context) { _context = context; }


        public async Task<MembershipPlan?> GetPlanAsync(int planId)
        {
            return await _context.MembershipPlans.FindAsync(planId);
        }

        public async Task<bool> HasActiveSubscriptionAsync(string userId)
        {
            return await _context.Subscriptions
                .AnyAsync(s => s.UserId == userId && s.EndDate >= DateTime.Today);
        }

        public async Task<List<Subscription>> GetUserSubscriptionsAsync(string userId)
        {

            return await _context.Subscriptions
                .Include( s => s.MembershipPlan)
                .Where( s => s.UserId == userId)
                .ToListAsync();
        }

        public async Task<Subscription> AddSubscriptionAsync(string userId, MembershipPlan plan)
        {
            var startDate = DateTime.Today;
            var subscription = new Subscription
            {
                UserId = userId,
                MembershipPlanId = plan.Id,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays),
                PricePaid = plan.Price
            };

            _context.Subscriptions.Add(subscription);
            await _context.SaveChangesAsync();
            return subscription;
        }
    }
}
