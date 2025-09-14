using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.DataAccessLayer;

namespace MovieFinalProject.Controllers
{
    public class MovieController : Controller
    {
        private readonly AppDbContext _context;
        public MovieController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Details(int id)
        {
            var movie = _context.Movies.Include(m => m.Genre)
                                       .Include(m => m.Country)
                                       .FirstOrDefault(m => m.Id == id);
            if (movie == null) return NotFound();

            var reviews = _context.Reviews.Where(r => r.MovieId == id).ToList();

            var viewModel = new MovieDetailsViewModel
            {
                Movie = movie,
                Reviews = reviews
            };

            return View(viewModel);
        }
    }
}
