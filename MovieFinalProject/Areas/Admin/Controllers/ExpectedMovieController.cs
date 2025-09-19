using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataAccessLayer.Entities;
using MovieFinalProject.DataContext.Entities;

namespace MovieFinalProject.Areas.Admin.Controllers
{
    public class ExpectedMovieController : AdminController
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ExpectedMovieController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Index
        public async Task<IActionResult> Index()
        {
            var movies = await _context.ExpectedMovies
                .Include(m => m.Country)
                .Include(m => m.Genre)
                .ToListAsync();
            return View(movies);
        }

        // GET: Create
        public IActionResult Create()
        {
            ViewBag.Countries = _context.Countries.ToList();
            ViewBag.Genres = _context.Genres.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExpectedMovies movie)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Countries = _context.Countries.ToList();
                ViewBag.Genres = _context.Genres.ToList();
                return View(movie);
            }

            // Poster upload
            if (movie.PosterFile != null && movie.PosterFile.Length > 0)
            {
                var posterFolder = Path.Combine(_env.WebRootPath, "assets/img/covers");
                if (!Directory.Exists(posterFolder)) Directory.CreateDirectory(posterFolder);

                var posterFileName = Guid.NewGuid() + Path.GetExtension(movie.PosterFile.FileName);
                var posterFilePath = Path.Combine(posterFolder, posterFileName);

                using var stream = new FileStream(posterFilePath, FileMode.Create);
                await movie.PosterFile.CopyToAsync(stream);

                movie.PosterUrl = "/assets/img/covers/" + posterFileName;
            }

            // Trailer upload (video file)
            if (movie.TrailerPoster != null && movie.TrailerPoster.Length > 0)
            {
                var trailerFolder = Path.Combine(_env.WebRootPath, "assets/img/covers");
                if (!Directory.Exists(trailerFolder)) Directory.CreateDirectory(trailerFolder);

                var trailerFileName = Guid.NewGuid() + Path.GetExtension(movie.TrailerPoster.FileName);
                var trailerFilePath = Path.Combine(trailerFolder, trailerFileName);

                using var stream = new FileStream(trailerFilePath, FileMode.Create);
                await movie.TrailerPoster.CopyToAsync(stream);

                movie.TrailerUrl = "/assets/img/covers/" + trailerFileName;
            }

            // TrailerUrl sahəsi varsa və video yüklənməyibsə, URL saxlanacaq
            // TrailerFile varsa, URL override ediləcək

            _context.ExpectedMovies.Add(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _context.ExpectedMovies.FindAsync(id);
            if (movie == null) return NotFound();

            ViewBag.Countries = _context.Countries.ToList();
            ViewBag.Genres = _context.Genres.ToList();
            return View(movie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ExpectedMovies movie)
        {
            if (id != movie.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.Countries = _context.Countries.ToList();
                ViewBag.Genres = _context.Genres.ToList();
                return View(movie);
            }

            var existingMovie = await _context.ExpectedMovies.FindAsync(id);
            if (existingMovie == null) return NotFound();

            existingMovie.Title = movie.Title;
            existingMovie.Description = movie.Description;
            existingMovie.Director = movie.Director;
            existingMovie.Cast = movie.Cast;
            existingMovie.ReleaseDate = movie.ReleaseDate;
            existingMovie.MovieTime = movie.MovieTime;
            existingMovie.Rating = movie.Rating;
            existingMovie.GenreId = movie.GenreId;
            existingMovie.CountryId = movie.CountryId;

            // Poster update
            if (movie.PosterFile != null && movie.PosterFile.Length > 0)
            {
                var posterFolder = Path.Combine(_env.WebRootPath, "assets/img/covers");
                if (!Directory.Exists(posterFolder)) Directory.CreateDirectory(posterFolder);

                var posterFileName = Guid.NewGuid() + Path.GetExtension(movie.PosterFile.FileName);
                var posterFilePath = Path.Combine(posterFolder, posterFileName);

                using var stream = new FileStream(posterFilePath, FileMode.Create);
                await movie.PosterFile.CopyToAsync(stream);

                existingMovie.PosterUrl = "/assets/img/covers/" + posterFileName;
            }

            // Trailer update
            if (movie.TrailerPoster != null && movie.TrailerPoster.Length > 0)
            {
                var trailerFolder = Path.Combine(_env.WebRootPath, "assets/videos");
                if (!Directory.Exists(trailerFolder)) Directory.CreateDirectory(trailerFolder);

                var trailerFileName = Guid.NewGuid() + Path.GetExtension(movie.TrailerPoster.FileName);
                var trailerFilePath = Path.Combine(trailerFolder, trailerFileName);

                using var stream = new FileStream(trailerFilePath, FileMode.Create);
                await movie.TrailerPoster.CopyToAsync(stream);

                existingMovie.TrailerUrl = "/assets/videos/" + trailerFileName;
            }
            else if (!string.IsNullOrEmpty(movie.TrailerUrl))
            {
                // Əgər URL daxil edilibsə və video yüklənməyibsə, URL saxlanacaq
                existingMovie.TrailerUrl = movie.TrailerUrl;
            }

            _context.Update(existingMovie);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // POST: Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _context.ExpectedMovies.FindAsync(id);
            if (movie == null) return NotFound();

            _context.ExpectedMovies.Remove(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Details
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _context.ExpectedMovies
                .Include(m => m.Country)
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();

            return View(movie);
        }
    }
}
