using Microsoft.AspNetCore.Mvc;
using MovieFinalProject.DataContext.Entities;
using MovieFinalProject.DataAccessLayer;

namespace MovieFinalProject.Controllers
{
    public class ReviewController : Controller
    {
        private readonly AppDbContext _context;

        public ReviewController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Add(Review review)
        {
            review.Comment = review.Comment?.Trim();
            if (string.IsNullOrWhiteSpace(review.Comment) || review.Rating < 1 || review.Rating > 5)
            {
                // Handle invalid input (e.g., return to the movie details page with an error message)
                return RedirectToAction("Details", "Movie", new { id = review.MovieId });
            }
            review.Name = User.Identity.Name ?? "Anonymous";
            review.CreatedAt = DateTime.Now;
            _context.Reviews.Add(review);
            _context.SaveChanges();

            return RedirectToAction("Details", "Movie", new { id = review.MovieId });
        }
    }
}
