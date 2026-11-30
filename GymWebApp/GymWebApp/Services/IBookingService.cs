using GymWebApp.Models.ViewModels;

namespace GymWebApp.Services
{
    public interface IBookingService
    {
        Task<List<ScheduleItemViewModel>> GetWeeklyScheduleAsync();

        Task<string?> BookAsync(string userId, int classSessionId, DateOnly date);
    }
}