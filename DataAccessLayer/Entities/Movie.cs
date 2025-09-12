using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using MovieFinalProject.DataAccessLayer.Entities;
using MovieFinalProject.DataContext.Entities;

public class Movie : BaseEntity
{
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Director { get; set; }
    public required string Cast { get; set; }
    public required DateTime ReleaseDate { get; set; }
    public required double MovieTime { get; set; }
    public required decimal Rating { get; set; }

    [NotMapped]
    public IFormFile PosterFile { get; set; } = null!;
    public string PosterUrl { get; set; } = null!;
    public string TrailerUrl { get; set; } = null!;
    [NotMapped]

    public IFormFile TrailerPoster { get; set; } = null!;
    public int CountryId { get; set; }
    public Country? Country { get; set; }
    public List<Slider> sliders { get; set; } = new List<Slider>();
    public List<Genre> Genres { get; set; } = new List<Genre>();
    public List<Actor> Actors { get; set; } = new List<Actor>();
    public List<Review>? Reviews { get; set; }
    public bool IsExpected { get; set; }
    [NotMapped]
    public List<int> SelectedGenres { get; set; } = new List<int>();
}
