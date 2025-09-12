using MovieFinalProject.DataContext.Entities;

public class MovieDetailsViewModel
{
    public Movie Movie { get; set; } = null!;
    public List<Review> Reviews { get; set; } = new List<Review>();
}
