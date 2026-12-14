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
        private readonly ILogger<BookingsController> _logger;

        public BookingsController(IBookingService bookingService,
                                  UserManager<AppUser> userManager,
                                  ISubscriptionService subscriptionService,
                                  ILogger<BookingsController> logger)
        {
            _bookingService = bookingService;
            _userManager = userManager;
            _subscriptionService = subscriptionService;
            _logger = logger;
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
            {
                TempData["Error"] = error;
                _logger.LogWarning("User {User} failed to book session {SessionId} on {Date}: {Error}",
                    User.Identity?.Name, classSessionId, date, error);
            }
            else
            {
                TempData["Success"] = "Booking confirmed!";
                _logger.LogInformation("User {User} booked session {SessionId} on {Date}",
                    User.Identity?.Name, classSessionId, date);
            }

            return RedirectToAction("Schedule");
        }

        public async Task<IActionResult> MyBookings()
        {
            var userId = _userManager.GetUserId(User);
            var bookings = await _bookingService.GetUserBookingsAsync(userId!);
            return View(bookings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int bookingId)
        {
            var userId = _userManager.GetUserId(User);

            var error = await _bookingService.CancelBookingAsync(userId!, bookingId);

            if (error != null)
            {
                TempData["Error"] = error;
                _logger.LogWarning("User {User} failed to cancel booking {BookingId}: {Error}",
                    User.Identity?.Name, bookingId, error);
            }
            else
            {
                TempData["Success"] = "Booking cancelled.";
                _logger.LogInformation("User {User} cancelled booking {BookingId}",
                    User.Identity?.Name, bookingId);
            }

            return RedirectToAction("MyBookings");
        }
    }
}