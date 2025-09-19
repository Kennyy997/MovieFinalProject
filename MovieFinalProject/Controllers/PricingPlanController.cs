using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataContext.Entities;
using MovieFinalProject.ViewModel;
using Stripe.Checkout;

namespace MovieFinalProject.Controllers
{
    public class PricingPlanController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public PricingPlanController(AppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await _context.PricingPlans
                .Include(p => p.Features)
                .ToListAsync();

            var vm = new HomeViewModel
            {
                PricingPlans = plans
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCheckoutSession([FromForm] int PlanId, [FromForm] string Email)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account");

            var plan = await _context.PricingPlans.FindAsync(PlanId);
            if (plan == null) return BadRequest("Plan tapılmadı.");

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                Mode = "payment",
                CustomerEmail = Email,
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            UnitAmountDecimal = plan.Price * 100,
                            Currency = "usd",
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = plan.Name
                            }
                        },
                        Quantity = 1
                    }
                },
                SuccessUrl = Url.Action("Success", "PricingPlan", new { planId = plan.Id }, Request.Scheme),
                CancelUrl = Url.Action("Cancel", "PricingPlan", null, Request.Scheme)
            };

            var service = new SessionService();
            var session = await service.CreateAsync(options);

            return Redirect(session.Url);
        }

        public async Task<IActionResult> Success(int planId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                var plan = await _context.PricingPlans.FindAsync(planId);
                if (plan != null)
                {
                    // Abunə planını istifadəçiyə əlavə et
                    user.CurrentPlanName = plan.Name;

                    // Duration-u parse et və plan müddətini təyin et
                    var durationParts = plan.Duration.Split(' '); // "1 month", "7 day" kimi
                    if (durationParts.Length == 2 && int.TryParse(durationParts[0], out int amount))
                    {
                        string unit = durationParts[1].ToLower();
                        DateTime expiry = DateTime.UtcNow;

                        if (unit.Contains("day")) expiry = expiry.AddDays(amount);
                        else if (unit.Contains("month")) expiry = expiry.AddMonths(amount);
                        else if (unit.Contains("year")) expiry = expiry.AddYears(amount);

                        user.PlanExpiryDate = expiry;

                        await _userManager.UpdateAsync(user);
                    }
                }
            }

            ViewBag.Message = "Ödəniş uğurla başa çatdı və abunəliyiniz aktivdir.";
            return View();
        }

        public IActionResult Cancel()
        {
            ViewBag.Message = "Ödəniş ləğv edildi. Yenidən cəhd edə bilərsiniz.";
            return View();
        }
    }
}
