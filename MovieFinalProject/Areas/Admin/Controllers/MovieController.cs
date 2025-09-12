using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.Areas.Admin.Controllers;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProjectBusinessLogicLayer.Dto_s;
using MovieFinalProjectBusinessLogicLayer.Services.Contracts;

public class MovieController : AdminController
{

    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public MovieController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    // GET: Movies
    public async Task<IActionResult> Index()
    {
        var movies = await _context.Movies
            .Include(m => m.Country)
            .Include(g => g.Genres)
            .ToListAsync();
        return View(movies);
    }

    // GET: Movie/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var movie = await _context.Movies
            .Include(m => m.Country)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null) return NotFound();

        return View(movie);
    }

    // GET: Movie/Create
    public IActionResult Create()
    {
        ViewBag.Countries = _context.Countries.ToList();
        ViewBag.Genres = _context.Genres.ToList();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Movie movie)
    {


        if (movie.PosterFile != null)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");

            // Əgər qovluq yoxdursa, yarat
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var fileName = Path.GetFileName(movie.PosterFile.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await movie.PosterFile.CopyToAsync(stream);
            }

            movie.PosterUrl = "/uploads/" + fileName;
        }

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }
    // GET: Movie/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null) return NotFound();

        ViewBag.Countries = _context.Countries.ToList();
        ViewBag.Genres = _context.Genres.ToList();

        return View(movie);
    }

    // POST: Movie/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Movie movie, IFormFile? PosterFile)
    {
        if (id != movie.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.Countries = _context.Countries.ToList();
            return View(movie);
        }

        var existingMovie = await _context.Movies.FindAsync(id);
        if (existingMovie == null) return NotFound();

        existingMovie.Title = movie.Title;
        existingMovie.Description = movie.Description;
        existingMovie.Director = movie.Director;
        existingMovie.Cast = movie.Cast;
        existingMovie.ReleaseDate = movie.ReleaseDate;
        existingMovie.MovieTime = movie.MovieTime;
        existingMovie.Rating = movie.Rating;
        existingMovie.TrailerUrl = movie.TrailerUrl;

        if (PosterFile != null)
        {
            string fileName = Guid.NewGuid() + Path.GetExtension(PosterFile.FileName);
            string path = Path.Combine(_env.WebRootPath, "admin/images/movies", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await PosterFile.CopyToAsync(stream);
            }

            existingMovie.PosterUrl = fileName;
        }

        _context.Update(existingMovie);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // POST: Movie/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null) return NotFound();

        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
