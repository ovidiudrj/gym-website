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

        //UserManager clasa Identity care lucreaza cu utilizatorii, <AppUser> spune si cu ce tip de utilizator lucreaza
        public SubscriptionsController(
              UserManager<AppUser> userManager
             ,ISubscriptionService subscriptionService
            ) 
        {
            _userManager = userManager;
            _subscriptionService = subscriptionService;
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
                return RedirectToAction("MyMembership");
            }

            await _subscriptionService.AddSubscriptionAsync(userId!, plan);
            TempData["Success"] = $"You subscribed to {plan.Name}!";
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
