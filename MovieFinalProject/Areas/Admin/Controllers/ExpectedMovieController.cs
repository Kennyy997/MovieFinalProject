using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.Areas.Admin.Controllers;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataAccessLayer.Entities;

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
        if (movie.PosterFile != null && movie.PosterFile.Length > 0)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "assets/img/covers");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = Guid.NewGuid() + Path.GetExtension(movie.PosterFile.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await movie.PosterFile.CopyToAsync(stream);
            }

            movie.PosterUrl = "/assets/img/covers/" + fileName;
        }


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

    // POST: Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Movie movie)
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
        existingMovie.TrailerUrl = movie.TrailerUrl;
        existingMovie.GenreId = movie.GenreId;
        existingMovie.CountryId = movie.CountryId;

        if (movie.PosterFile != null && movie.PosterFile.Length > 0)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "assets/img/covers");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = Guid.NewGuid() + Path.GetExtension(movie.PosterFile.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await movie.PosterFile.CopyToAsync(stream);
            }

            movie.PosterUrl = "/assets/img/assets/" + fileName;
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
}
