
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.DataAccessLayer;

namespace MovieFinalProject.Controllers
{
    public class ExpectedMovieController : Controller
    {
        private readonly AppDbContext _context;
        public ExpectedMovieController(AppDbContext context) 
        { 
            _context = context;
        }
           public IActionResult Details(int id)
           {
            var movie = _context.ExpectedMovies.Include(m => m.Genre)
                                       .Include(m => m.Country)
                                       .FirstOrDefault(m => m.Id == id);
            if (movie == null) return NotFound();

            var reviews = _context.Reviews.Where(r => r.MovieId == id).ToList();

            var viewModel = new MovieDetailsViewModel
            {
                Reviews = reviews
            };

            return View(viewModel);
            }
    }
}
