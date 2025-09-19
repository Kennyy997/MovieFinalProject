using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataAccessLayer.Migrations;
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
        public async Task<IActionResult> CreateCheckoutSession([FromForm] string FullName, [FromForm] string Email, [FromForm] int PlanId, [FromForm] string PaymentMethod)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account");

            var plan = await _context.PricingPlans.FindAsync(PlanId);
            if (plan == null) return BadRequest("Plan not found");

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
                SuccessUrl = Url.Action("Success", "PricingPlan", null, Request.Scheme),
                CancelUrl = Url.Action("Cancel", "PricingPlan", null, Request.Scheme)
            };

            var service = new SessionService();
            var session = await service.CreateAsync(options);

            return Redirect(session.Url);
        }

        public IActionResult Success()
        {
            ViewBag.Message = "Thank you! Your payment was successful and your subscription is active.";
            return View();
        }

        public IActionResult Cancel()
        {
            ViewBag.Message = "Your payment was canceled. You can try again.";
            return View();
        }
    }
}
