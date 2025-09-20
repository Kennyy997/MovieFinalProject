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
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(HomeViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            // Profile info update
            user.FullName = model.UpdateUser.FullName;
            user.Email = model.UpdateUser.Email;
            user.UserName = model.UpdateUser.UserName;

            // Avatar update
            if (model.UpdateUser.ProfilPhoto != null)
            {
                var fileName = $"{Guid.NewGuid()}_{model.UpdateUser.ProfilPhoto.FileName}";
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/assets/img", fileName);

                using var stream = new FileStream(path, FileMode.Create);
                await model.UpdateUser.ProfilPhoto.CopyToAsync(stream);

                user.ProfilPhotoUrl = $"/assets/img/{fileName}";
            }

            // Password change
            if (!string.IsNullOrEmpty(model.UpdateUser.OldPassword) &&
                !string.IsNullOrEmpty(model.UpdateUser.NewPassword))
            {
                var passwordResult = await _userManager.ChangePasswordAsync(user, model.UpdateUser.OldPassword, model.UpdateUser.NewPassword);

                if (!passwordResult.Succeeded)
                {
                    foreach (var error in passwordResult.Errors)
                        ModelState.AddModelError(string.Empty, error.Description);

                    // 🔄 view data yenidən doldur
                    model.User = user;
                    model.WishLists = await _context.WishLists
                        .Include(w => w.Movie)
                        .ThenInclude(m => m.Genre)
                        .Where(w => w.AppUserId == user.Id)
                        .ToListAsync();

                    ViewBag.FilmsWatched = await _context.WishLists.CountAsync(w => w.AppUserId == user.Id);
                    ViewBag.CommentsCount = await _context.Reviews.CountAsync(r => r.AppUserId == user.Id);
                    ViewBag.ReviewsCount = await _context.Reviews.CountAsync(r => r.AppUserId == user.Id);

                    return View("Index", model);
                }
            }

            await _userManager.UpdateAsync(user);
            TempData["Success"] = "Profile updated successfully!";

            // 🔄 view data yenidən doldur
            model.User = user;
            model.WishLists = await _context.WishLists
                .Include(w => w.Movie)
                .ThenInclude(m => m.Genre)
                .Where(w => w.AppUserId == user.Id)
                .ToListAsync();

            ViewBag.FilmsWatched = await _context.WishLists.CountAsync(w => w.AppUserId == user.Id);
            ViewBag.CommentsCount = await _context.Reviews.CountAsync(r => r.AppUserId == user.Id);
            ViewBag.ReviewsCount = await _context.Reviews.CountAsync(r => r.AppUserId == user.Id);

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
