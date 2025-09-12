using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataAccessLayer.Entities;
using MovieFinalProject.ViewModel;

namespace MovieFinalProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new HomeViewModel
            {
                // Slider-l?r art?q Movie il? ba?l? deyil
                sliders = await _context.Sliders.ToListAsync(),

                // Movies
                Movies = await _context.Movies
                    .Include(m => m.Genres)
                    .Include(m => m.Country)
                    .ToListAsync(),

                // Expected Movies
                ExpectedMovies = await _context.ExpectedMovies
                    .Include(em => em.Genres)
                    .ToListAsync(),

                // Filters & other static data
                Genres = await _context.Genres.ToListAsync(),
                Qualities = await _context.Qualitys.ToListAsync(),
                Countries = await _context.Countries.ToListAsync(),
                Actors = await _context.Actors.ToListAsync(),

                // Wishlist
                wishList = await _context.WishLists.ToListAsync(),

                // Pricing Plans
                PricingPlans = await _context.PricingPlans
                    .Include(p => p.Features)
                    .ToListAsync()
            };

            // Filters ???n ViewBag
            ViewBag.Genres = viewModel.Genres;
            ViewBag.Qualities = viewModel.Qualities;

            return View(viewModel);
        }

        // Privacy page
        public IActionResult Privacy() => View();

        // WishList page
        public IActionResult WishList() => View();

        // User settings
        public IActionResult Settings() => View();

        // Load movies for pagination / infinite scroll
        public async Task<IActionResult> LoadMovies(int page = 1, int pageSize = 6)
        {
            var movies = await _context.Movies
                .Include(m => m.Genres)
                .OrderBy(m => m.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return PartialView("_MovieListPartial", movies);
        }

        // Search for movies (autocomplete)
        [HttpGet]
        public async Task<IActionResult> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return Json(new List<object>());

            var movies = await _context.Movies
                .Where(m => m.Title.Contains(query))
                .Select(m => new
                {
                    id = m.Id,
                    title = m.Title,
                    posterUrl = Url.Content("~/assets/img/covers/" + m.PosterUrl)
                })
                .Take(10)
                .ToListAsync();

            return Json(movies);
        }
    }
}


    public class RequestModel
    {
        public int Id { get; set; }
        public int StartFrom { get; set; }
        public string? ImageName { get; set; }
    }
