using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.DataAccessLayer;

namespace MovieFinalProject.Areas.Admin.Controllers
{
    public class ReviewController : AdminController
    {
            private readonly AppDbContext _context;

            public ReviewController(AppDbContext context)
            {
                _context = context;
            }


            public async Task<IActionResult> Index()
            {
            var reviews = await _context.Reviews
                    .Include(r => r.Movie)
                    .Include(r => r.AppUser)
                    .ToListAsync();

                return View(reviews);
            }

            [HttpPost]
            public async Task<IActionResult> Delete(int id)
            {
                var review = await _context.Reviews.FindAsync(id);
                if (review == null) return NotFound();

                _context.Reviews.Remove(review);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
        
    }
}
