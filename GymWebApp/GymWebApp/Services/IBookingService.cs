using GymWebApp.Models;
using GymWebApp.Models.ViewModels;

namespace GymWebApp.Services
{
    public interface IBookingService
    {
        Task<List<ScheduleItemViewModel>> GetWeeklyScheduleAsync();
        Task<List<ClassSessionBooking>> GetUserBookingsAsync(string userId);

        Task<string?> BookAsync(string userId, int classSessionId, DateOnly date);
        Task<string?> CancelBookingAsync(string userId, int bookingId);
    }
}