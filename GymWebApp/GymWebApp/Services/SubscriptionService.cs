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
    }
}
