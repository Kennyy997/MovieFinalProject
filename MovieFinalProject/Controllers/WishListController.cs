using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.DataAccessLayer;
using System.Security.Claims;

[Authorize]
public class WishListController : Controller
{
    private readonly AppDbContext _context;

    public WishListController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult AddToFavorites([FromBody] AddFavoriteModel model)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
            return Unauthorized(new { success = false, error = "User not logged in." });

        var movie = _context.Movies.FirstOrDefault(m => m.Id == model.MovieId);
        if (movie == null)
            return NotFound(new { success = false, error = "Movie not found." });

        // eyni film 2 dəfə əlavə olunmasın
        var alreadyExists = _context.WishLists
            .Any(w => w.AppUserId == userId && w.MovieId == model.MovieId);

        if (!alreadyExists)
        {
            var wish = new WishList
            {
                AppUserId = userId,
                MovieId = model.MovieId
            };
            _context.WishLists.Add(wish);
            _context.SaveChanges();
        }

        return Ok(new { success = true });
    }

    // Profil üçün Favoritləri göstərmək
    public IActionResult UserFavorites()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var favorites = _context.WishLists
            .Where(w => w.AppUserId == userId)
            .Include(w => w.Movie)
            .ToList();

        return View(favorites); 
    }
}

public class AddFavoriteModel
{
    public int MovieId { get; set; }
}
