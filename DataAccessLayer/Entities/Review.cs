using System.ComponentModel.DataAnnotations;

namespace MovieFinalProject.DataContext.Entities;

public class Review : BaseEntity
{
    public required string Name { get; set; }
    public required string Comment { get; set; }
    [Range(1, 10)]
    public int Rating { get; set; }
    public required string UserName { get; set; }
    public string? ImgUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int MovieId { get; set; }
    public Movie? Movie { get; set; }
    public string? AppUserId { get; set; }
    public AppUser? AppUser { get; set; }

}

