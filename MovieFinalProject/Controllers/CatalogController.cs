using Microsoft.AspNetCore.Mvc;
using MovieFinalProject.Controllers;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.ViewModel;

public class CatalogController : Controller
{
    private readonly AppDbContext _context;

    public CatalogController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var viewModel = new HomeViewModel
        {
            Movies = _context.Movies.ToList(),
            Genres = _context.Genres.ToList(),
            Qualities = _context.Qualitys.ToList(),
            ExpectedMovies = _context.ExpectedMovies.ToList(),
            sliders = _context.Sliders.ToList(),
            
        };
        return View(viewModel);
    }
}
