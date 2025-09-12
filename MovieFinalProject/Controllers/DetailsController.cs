using Mailing;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataAccessLayer.Entities;
using MovieFinalProject.DataContext.Entities;

namespace MovieFinalProject.Controllers;

public class DetailsController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly Mailing.IMailService _mailService;
    private readonly AppDbContext _context;
    public DetailsController(AppDbContext context, IMailService mailService, UserManager<AppUser> userManager)
    {
        _context = context;
        _mailService = mailService;
        _userManager = userManager;

    }

    public IActionResult Index(int id)
    {
        var movie = _context.Movies
            .Include(m => m.Genres)
            .Include(m => m.Country)
            .FirstOrDefault(m => m.Id == id);

        if (movie == null) return NotFound();

        var reviews = _context.Reviews
            .Where(r => r.MovieId == id)
            .OrderByDescending(r => r.CreatedAt)
            .ToList();

        var viewModel = new MovieDetailsViewModel
        {
            Movie = movie,
            Reviews = reviews
        };

        return View(viewModel);
    }
    public IActionResult Review()
    {
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(Review model, int movieId)
    {
        if (!ModelState.IsValid)
            return View("Index", model);

        model.CreatedAt = DateTime.Now;
        model.MovieId = movieId;
        model.UserName = _context.GetType().Name;

        _context.Reviews.Add(model);
        await _context.SaveChangesAsync();

        return RedirectToAction("Details", "Movie", new { id = movieId });
    }

}
