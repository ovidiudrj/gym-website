using GymWebApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymWebApp.Controllers
{
    [Authorize]
    public class BookingsController : Controller
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Schedule()
        {
            var schedule = await _bookingService.GetWeeklyScheduleAsync();
            return View(schedule);
        }
    }
}