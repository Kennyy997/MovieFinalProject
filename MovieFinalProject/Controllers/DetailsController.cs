using Mailing;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataContext.Entities;
using MovieFinalProject.ViewModel;

public class DetailsController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IMailService _mailService;
    private readonly AppDbContext _context;

    public DetailsController(AppDbContext context, IMailService mailService, UserManager<AppUser> userManager)
    {
        _context = context;
        _mailService = mailService;
        _userManager = userManager;
    }

    // GET: Details
    public async Task<IActionResult> Index(int id)
    {
        var movie = await _context.Movies
            .Include(m => m.Genre)
            .Include(m => m.Country)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null) return NotFound();

        var reviews = await _context.Reviews
            .Where(r => r.MovieId == id)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var currentUser = await _userManager.GetUserAsync(User);

        var viewModel = new HomeViewModel
        {
            Movie = movie,
            Reviews = reviews,
            User = currentUser
        };

        return View(viewModel);
    }
    public async Task<IActionResult> Index2(int id)
    {
        var movie = await _context.ExpectedMovies
            .Include(m => m.Genre)
            .Include(m => m.Country)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null) return NotFound();

        var reviews = await _context.Reviews
            .Where(r => r.MovieId == id)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var currentUser = await _userManager.GetUserAsync(User);

        var viewModel = new HomeViewModel
        {
            ExpectedMovie = movie,
            Reviews = reviews,
            User = currentUser
        };

        return View(viewModel);
    }

    // POST: Add Comment
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(Review model, int movieId)
    {
        if (!ModelState.IsValid)
        {
            // Əgər model valid deyilsə səhifəni yenidən doldur
            var movie = await _context.Movies
                .Include(m => m.Genre)
                .Include(m => m.Country)
                .FirstOrDefaultAsync(m => m.Id == movieId);

            var reviews = await _context.Reviews
                .Where(r => r.MovieId == movieId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var currentUser = await _userManager.GetUserAsync(User);

            var viewModel = new HomeViewModel
            {
                Movie = movie,
                Reviews = reviews,
                User = currentUser
            };

            return View("Index", viewModel);
        }

        var user = await _userManager.GetUserAsync(User);

        model.CreatedAt = DateTime.Now;
        model.MovieId = movieId;
        model.UserName = user?.UserName ?? "Anonymous";

        _context.Reviews.Add(model);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index", new { id = movieId });
    }
}
