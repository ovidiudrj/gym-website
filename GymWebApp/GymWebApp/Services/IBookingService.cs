using GymWebApp.Models;
using GymWebApp.Models.ViewModels;

namespace GymWebApp.Services
{
    public interface IBookingService
    {
        Task<List<ScheduleItemViewModel>> GetWeeklyScheduleAsync();
    }
}
