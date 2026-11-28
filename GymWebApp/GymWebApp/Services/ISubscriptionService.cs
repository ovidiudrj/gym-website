using GymWebApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace GymWebApp.Services
{
    public interface ISubscriptionService
    {
        Task<MembershipPlan?> GetPlanAsync(int planId);
        Task<bool> HasActiveSubscriptionAsync(string userId);
        Task<List<Subscription>> GetUserSubscriptionsAsync( string userId );

        Task<Subscription> AddSubscriptionAsync(string userId, MembershipPlan plan);
    }
}
