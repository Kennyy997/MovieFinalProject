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
    public int GenreId { get; set; }
    public Genre? Genre { get; set; }

    [NotMapped]
    public IFormFile ?PosterFile { get; set; } 
    public string? PosterUrl { get; set; } 
    public string? TrailerUrl { get; set; }
    [NotMapped]

    public IFormFile? TrailerPoster { get; set; } 
    public int CountryId { get; set; }
    public Country? Country { get; set; }
    public List<Slider> sliders { get; set; } = new List<Slider>();
    public List<Review>? Reviews { get; set; }
    public List<WishList>? WishList { get; set; }
    
}
