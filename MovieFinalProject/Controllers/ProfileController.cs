using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataAccessLayer.Migrations;
using MovieFinalProject.DataContext.Entities;
using MovieFinalProject.ViewModel;

namespace MovieFinalProject.Controllers
{
    public class ProfileController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly AppDbContext _context;

        public ProfileController(UserManager<AppUser> userManager, AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // GET: /Profile/
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var filmsWatched = await _context.WishLists
                .CountAsync(w => w.AppUserId == user.Id);

            var commentsCount = await _context.Reviews
                .CountAsync(r => r.AppUserId == user.Id);

            var reviewsCount = await _context.Reviews
                .CountAsync(r => r.AppUserId == user.Id);
            var wishList = await _context.WishLists
                          .Include(w => w.Movie)
                          .ThenInclude(m => m.Genre)
                          .Where(w => w.AppUserId == user.Id)
                          .ToListAsync();
            var model = new HomeViewModel
            {
                User = user,
                WishLists = await _context.WishLists
                         .Include(w => w.Movie)
                         .Where(w => w.AppUserId == user.Id)
                         .ToListAsync()
            };

            ViewBag.FilmsWatched = filmsWatched;
            ViewBag.CommentsCount = commentsCount;
            ViewBag.ReviewsCount = reviewsCount;

            return View(model);
        }

        // POST: /Profile/UpdateProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(HomeViewModel model)
        {
            if (model.User == null) return BadRequest();

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            // Profile info update
            user.FullName = model.User.FullName;
            user.Email = model.User.Email;
            user.UserName = model.User.UserName;

            // Avatar update
            if (model.User.ProfilPhoto != null)
            {
                var fileName = $"{Guid.NewGuid()}_{model.User.ProfilPhoto.FileName}";
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/assets/img", fileName);

                using var stream = new FileStream(path, FileMode.Create);
                await model.User.ProfilPhoto.CopyToAsync(stream);

                user.ProfilPhotoUrl = $"/assets/img/{fileName}";
            }

            // Password change
            if (!string.IsNullOrEmpty(model.User.OldPassword) && !string.IsNullOrEmpty(model.User.NewPassword))
            {
                var result = await _userManager.ChangePasswordAsync(user, model.User.OldPassword, model.User.NewPassword);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                        ModelState.AddModelError("", error.Description);

                    return View("Index", model);
                }
            }

            await _userManager.UpdateAsync(user);
            TempData["Success"] = "Profile updated successfully!";
            model.User = user;

            return View("Index", model);
        }
        [Authorize]
        [HttpPost]
        public IActionResult AddToFavorites([FromBody] int movieId)
        {
            var userId = _userManager.GetUserId(User);

            var exists = _context.WishLists.Any(w => w.AppUserId == userId && w.MovieId == movieId);
            if (exists)
                return Json(new { success = false, error = "Already in favorites" });

            var wish = new WishList
            {
                AppUserId = userId,
                MovieId = movieId
            };

            _context.WishLists.Add(wish);
            _context.SaveChanges();

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveFromFavorites([FromBody] int movieId)
        {
            var userId = _userManager.GetUserId(User);
            var wish = await _context.WishLists.FirstOrDefaultAsync(w => w.AppUserId == userId && w.MovieId == movieId);
            if (wish == null) return Json(new { success = false, error = "Not found" });

            _context.WishLists.Remove(wish);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

    }
}
