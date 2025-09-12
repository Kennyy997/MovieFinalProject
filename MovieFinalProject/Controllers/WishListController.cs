using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.Areas.Admin.Controllers;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataContext.Entities;

namespace MovieFinalProject.Controllers
{
    public class WishListController : AdminController
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public WishListController(AppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var wishList = await _context.WishLists
                .Where(w => w.AppUserId == user.Id)
                .Include(w => w.Movie)
                .ToListAsync();

            return View(wishList);
        }

        // Əlavə etmək
        public async Task<IActionResult> Add(int movieId)
        {
            var user = await _userManager.GetUserAsync(User);

            bool alreadyExists = _context.WishLists
                .Any(w => w.AppUserId == user.Id && w.MovieId == movieId);

            if (!alreadyExists)
            {
                var wish = new WishList
                {
                    AppUserId = user.Id,
                    MovieId = movieId
                };

                _context.WishLists.Add(wish);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Remove(int id)
        {
            var wish = await _context.WishLists.FindAsync(id);
            if (wish != null)
            {
                _context.WishLists.Remove(wish);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
