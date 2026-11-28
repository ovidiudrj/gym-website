using GymWebApp.Models;

namespace GymWebApp.Services
{
    public interface ISubscriptionService
    {
        Task<MembershipPlan?> GetPlanAsync(int planId);
        Task<bool> HasActiveSubscriptionAsync(string userId);
    }
}
