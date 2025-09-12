using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.Areas.Admin.Models;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataContext.Entities;
using MovieFinalProject.ViewModel;

namespace MovieFinalProject.Controllers
{
    public class ProfileController : Controller
    {
        private readonly AppDbContext _context;

        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public ProfileController(UserManager<AppUser> userManager,
                                 SignInManager<AppUser> signInManager,
                                 AppDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var subscription = await _context.Subscriptions
                .Include(s => s.PricingPlan)
                .FirstOrDefaultAsync(s => s.UserId == user.Id);

            var plan = subscription?.PricingPlan;

            var stats = new List<UserStatsViewModel>
    {
        new UserStatsViewModel { Title = "Reviews", Value = _context.Reviews.Count(r => r.AppUserId == user.Id).ToString(), Icon = "ti ti-star" },
        new UserStatsViewModel { Title = "Comments", Value = _context.Reviews.Count(r => r.AppUserId == user.Id).ToString(), Icon = "ti ti-message" },
        new UserStatsViewModel { Title = "Plan", Value = plan?.Name ?? "Free", Icon = "ti ti-crown" }
    };

            var model = new ProfileViewModel
            {
                User = user,
                Stats = stats,
                Favorites = _context.Movies.Take(6).ToList(), // test üçün
                PricingPlans = _context.PricingPlans.Include(p => p.Features).ToList()
            };

            return View(model);
        }


        // Edit profile (GET)
        public async Task<IActionResult> Edit()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var roles = await _userManager.GetRolesAsync(user);

            var model = new UserViewModel
            {
                Id = user.Id,
                UserName = user.UserName!,
                Email = user.Email!,
                Roles = roles.ToList()
            };

            return View(model);
        }

        // Edit profile (POST)
        [HttpPost]
        public async Task<IActionResult> Edit(UserViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null) return NotFound();

            if (!ModelState.IsValid) return View(model);

            user.UserName = model.UserName;
            user.Email = model.Email;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["Success"] = "Profile updated successfully!";
                return RedirectToAction("Index");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        // Delete account
        public async Task<IActionResult> Delete()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            await _signInManager.SignOutAsync();
            await _userManager.DeleteAsync(user);

            return RedirectToAction("Index", "Home");
        }
    }
}