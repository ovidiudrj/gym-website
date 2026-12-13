using GymWebApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using GymWebApp.Models;

namespace GymWebApp.Controllers
{
    [Authorize]
    public class BookingsController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly UserManager<AppUser> _userManager;
        private readonly ISubscriptionService _subscriptionService;

        public BookingsController(IBookingService bookingService,
                                  UserManager<AppUser> userManager,
                                  ISubscriptionService subscriptionService)
        {
            _bookingService = bookingService;
            _userManager = userManager;
            _subscriptionService = subscriptionService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Schedule()
        {
            var schedule = await _bookingService.GetWeeklyScheduleAsync();

            var userId = _userManager.GetUserId(User);
            ViewBag.CanBook = userId != null
                && await _subscriptionService.HasActiveSubscriptionAsync(userId);

            return View(schedule);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
     
        public async Task<IActionResult> Book(int classSessionId, DateOnly date)
        {
            var userId = _userManager.GetUserId(User);

            var error = await _bookingService.BookAsync(userId!, classSessionId, date);

            if (error != null)
                TempData["Error"] = error;
            else
                TempData["Success"] = "Booking confirmed!";

            return RedirectToAction("Schedule");
        }
    }
}