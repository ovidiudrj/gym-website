using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using GymWebApp.Models;
using GymWebApp.Services;

namespace GymWebApp.Controllers
{
    [Authorize] //pentru a avea acces doar cei conectati
    public class SubscriptionsController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly ISubscriptionService _subscriptionService;
        private readonly ILogger<SubscriptionsController> _logger;

        public SubscriptionsController(
              UserManager<AppUser> userManager
             , ISubscriptionService subscriptionService
             , ILogger<SubscriptionsController> logger
            )
        {
            _userManager = userManager;
            _subscriptionService = subscriptionService;
            _logger = logger;
        }

        // Actiunile Subscribe si MyMembership
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Subscribe(int planId)
        {
            var plan = await _subscriptionService.GetPlanAsync(planId);

            if ( plan == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            bool hasActiveSub = await _subscriptionService.HasActiveSubscriptionAsync(userId!);

            if (hasActiveSub)
            {
                TempData["Error"] = "You already have an active membership";
                _logger.LogWarning("User {User} tried to subscribe to {Plan} but already has an active membership",
                    User.Identity?.Name, plan.Name);
                return RedirectToAction("MyMembership");
            }

            await _subscriptionService.AddSubscriptionAsync(userId!, plan);
            TempData["Success"] = $"You subscribed to {plan.Name}!";
            _logger.LogInformation("User {User} subscribed to {Plan} ({Price})",
                User.Identity?.Name, plan.Name, plan.Price);
            return RedirectToAction("MyMembership");
        }
        

        public async Task<IActionResult> MyMembership()
        {
            var userId = _userManager.GetUserId(User); // apelam metoda pe User-ul nostru 
            // cautam in tabelul subscriptions subscriptiile cu id-ul userId
            var subscriptions = await _subscriptionService.GetUserSubscriptionsAsync(userId!);
            return View(subscriptions);
        }

    }
}
