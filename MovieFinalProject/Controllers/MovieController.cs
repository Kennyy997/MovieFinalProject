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
            // This action could be used to display a list of movies
            return View();
        }
        public IActionResult Details(int id)
        {
            var movie = _context.Movies.Include(m => m.Genres)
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
