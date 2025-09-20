using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataAccessLayer.Entities;
using MovieFinalProject.DataContext.Entities;
using MovieFinalProject.ViewModel;

namespace MovieFinalProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly AppDbContext _context;

        public HomeController(UserManager<AppUser> userManager, AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1, int pageSize = 10, int genre = 0, string search = "")
        {
            var moviesQuery = _context.Movies
                .Include(m => m.Genre)
                .Include(m => m.Country)
                .AsQueryable();

            // ?? Search
            if (!string.IsNullOrWhiteSpace(search))
            {
                moviesQuery = moviesQuery.Where(m => m.Title.Contains(search));
            }

            // ?? Genre filter
            if (genre != 0)
            {
                moviesQuery = moviesQuery.Where(m => m.GenreId == genre);
            }

            var totalMovies = await moviesQuery.CountAsync();

            var viewModel = new HomeViewModel
            {
                sliders = await _context.Sliders.ToListAsync(),

                Movies = await moviesQuery
                    .OrderBy(m => m.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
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
                    .ToListAsync(),
                IsAuthenticated = User.Identity.IsAuthenticated,

                CurrentPage = page,
                TotalPages = (int)Math.Ceiling(totalMovies / (double)pageSize)
            };

            ViewBag.Genres = viewModel.Genres;
            ViewBag.Qualities = viewModel.Qualities;
            ViewBag.Search = search;
            ViewBag.SelectedGenre = genre;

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
        public async Task<IActionResult> GetMovies(int page = 1, int pageSize = 10)
        {
            var totalMovies = await _context.Movies.CountAsync();
            var movies = await _context.Movies
                .Include(m => m.Genre)
                .Include(m => m.Country)
                .OrderBy(m => m.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(m => new
                {
                    m.Id,
                    m.Title,
                    Genre = m.Genre.Name,
                    Country = m.Country.Name
                })
                .ToListAsync();

            return Json(new
            {
                Movies = movies,
                TotalMovies = totalMovies,
                CurrentPage = page,
                PageSize = pageSize
            });
        }
        [HttpGet]
        public IActionResult Search(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return Json(new List<object>());

            var movies = _context.Movies
                .Select(m => new
                {
                    m.Id,
                    m.Title,
                    imageUrl = m.PosterUrl,
                    isExpected = false // normal movie
                })
                .Where(m => m.Title.ToLower().Contains(term.ToLower()));

            var expected = _context.ExpectedMovies
                .Select(em => new
                {
                    em.Id,
                    em.Title,
                    imageUrl = em.PosterUrl,
                    isExpected = true // expected movie
                })
                .Where(em => em.Title.ToLower().Contains(term.ToLower()));

            var combined = movies.Concat(expected).Take(10).ToList();

            return Json(combined);
        }

        [HttpPost]
        [IgnoreAntiforgeryToken] 
        public IActionResult ToggleFavorite([FromBody] ToggleFavoriteDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Json(new { success = false, error = "Giriş etməlisiniz." });

            var existing = _context.WishLists
                .FirstOrDefault(x => x.MovieId == dto.MovieId && x.AppUserId == userId);

            if (existing != null)
            {
                // artıq varsa → sil
                _context.WishLists.Remove(existing);
                _context.SaveChanges();

                return Json(new { success = true, isFavorite = false });
            }
            else
            {
                // yoxdursa → əlavə et
                var newWish = new WishList
                {
                    AppUserId = userId,
                    MovieId = dto.MovieId
                };

                _context.WishLists.Add(newWish);
                _context.SaveChanges();

                return Json(new { success = true, isFavorite = true });
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveFavorite([FromBody] ToggleFavoriteDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Json(new { success = false, error = "Giriş etməlisiniz." });

            var existing = _context.WishLists
                .FirstOrDefault(x => x.MovieId == dto.MovieId && x.AppUserId == userId);

            if (existing == null)
                return Json(new { success = false, error = "Tapılmadı." });

            _context.WishLists.Remove(existing);
            _context.SaveChanges();

            return Json(new { success = true });
        }

        [HttpGet]
        public IActionResult LoadMoreMovies(int skip, int take = 6, int? genre = null)
        {
            var query = _context.Movies
                .Include(m => m.Genre)
                .OrderBy(m => m.Id)
                .AsQueryable();

            if (genre != null && genre != 0)
                query = query.Where(m => m.GenreId == genre);

            var movies = query.Skip(skip).Take(take).ToList();

            return PartialView("_MovieCardsPartial", movies);
        }

        public class ToggleFavoriteDto
        {
            public int MovieId { get; set; }
        }

    }
}


    public class RequestModel
    {
        public int Id { get; set; }
        public int StartFrom { get; set; }
        public string? ImageName { get; set; }
    }
