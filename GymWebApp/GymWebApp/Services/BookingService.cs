using GymWebApp.Data;
using GymWebApp.Models.ViewModels;

namespace GymWebApp.Services
{
    public class BookingService : IBookingService
    {
        private readonly ApplicationDbContext _context;

        public BookingService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ScheduleItemViewModel>> GetWeeklyScheduleAsyns()
        {

        }
    }
}
