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
                sliders = await _context.Sliders.ToListAsync(),
                Movies = await _context.Movies
                    .Include(m => m.Genre)
                    .Include(m => m.Country)
                    .ToListAsync(),
                ExpectedMovies = await _context.ExpectedMovies
                    .Include(em => em.Genre)
                    .ToListAsync(),
                Genres = await _context.Genres.ToListAsync(),
                Qualities = await _context.Qualitys.ToListAsync(),
                Countries = await _context.Countries.ToListAsync(),
                wishList = await _context.WishLists.ToListAsync(),
                PricingPlans = await _context.PricingPlans
                    .Include(p => p.Features)
                    .ToListAsync()
            };
            ViewBag.Genres = viewModel.Genres;
            ViewBag.Qualities = viewModel.Qualities;

            return View(viewModel);
        }
        public IActionResult Privacy() => View();
        public IActionResult WishList() => View();
        public IActionResult Settings() => View();
        public async Task<IActionResult> LoadMovies(int page = 1, int pageSize = 6)
        {
            var movies = await _context.Movies
                .Include(m => m.Genre)
                .OrderBy(m => m.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return PartialView("_MovieListPartial", movies);
        }

        [HttpGet]
        public IActionResult Search(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return Json(new List<object>());
            }

            var movies = _context.Movies
                .Where(m => m.Title.ToLower().Contains(term.ToLower()))
                .Select(m => new
                {
                    m.Id,
                    m.Title,
                    imageUrl = m.PosterUrl
                })
                .Take(10)
                .ToList();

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
