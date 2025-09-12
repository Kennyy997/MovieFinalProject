using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataContext;

namespace MovieFinalProject.Controllers
{
    public class ActorController : Controller
    {
        private readonly AppDbContext _context;

        public ActorController(AppDbContext context)
        {
            _context = context;
        }

        // Bütün aktyorlar
        public async Task<IActionResult> Details(int id)
        {
            var actor = await _context.Actors
                .Include(a => a.Genres)
                .Include(a => a.Movie)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (actor == null) return NotFound();

            return View(actor);
        }

    }

}
