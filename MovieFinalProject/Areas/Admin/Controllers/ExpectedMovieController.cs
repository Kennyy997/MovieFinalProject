using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataAccessLayer.Entities;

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

        // GET: ExpectedMovies
        public async Task<IActionResult> Index()
        {
            var movies = await _context.ExpectedMovies
                .Include(x => x.Genres)
                .Include(x => x.Country)
                .ToListAsync();

            return View(movies);
        }

        // GET: Admin/ExpectedMovies/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _context.ExpectedMovies
                .Include(x => x.Genres)
                .Include(x => x.Country)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();
            return View(movie);
        }

        // GET: Admin/ExpectedMovies/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/ExpectedMovies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExpectedMovies movie)
        {
            if (ModelState.IsValid)
            {
                if (movie.ImageFile != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(movie.ImageFile.FileName);
                    string path = Path.Combine(_env.WebRootPath, "uploads", fileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await movie.ImageFile.CopyToAsync(stream);
                    }
                    movie.PosterUrl = "/uploads/" + fileName;
                }

                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(movie);
        }

        // GET: Admin/ExpectedMovies/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _context.ExpectedMovies.FindAsync(id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        // POST: Admin/ExpectedMovies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ExpectedMovies movie)
        {
            if (ModelState.IsValid)
            {
                var dbMovie = await _context.ExpectedMovies.FindAsync(movie.Id);
                if (dbMovie == null) return NotFound();

                dbMovie.Title = movie.Title;
                dbMovie.Description = movie.Description;
                dbMovie.Director = movie.Director;
                dbMovie.Cast = movie.Cast;
                dbMovie.ReleaseDate = movie.ReleaseDate;
                dbMovie.MovieTime = movie.MovieTime;
                dbMovie.Rating = movie.Rating;
                dbMovie.GenreId = movie.GenreId;
                dbMovie.CountryId = movie.CountryId;
                dbMovie.TrailerUrl = movie.TrailerUrl;

                if (movie.ImageFile != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(movie.ImageFile.FileName);
                    string path = Path.Combine(_env.WebRootPath, "uploads", fileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await movie.ImageFile.CopyToAsync(stream);
                    }
                    dbMovie.PosterUrl = "/uploads/" + fileName;
                }

                _context.Update(dbMovie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(movie);
        }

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
    }
}
