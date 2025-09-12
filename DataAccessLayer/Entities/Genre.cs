using System.ComponentModel.DataAnnotations.Schema;

namespace MovieFinalProject.DataContext.Entities;

public class Genre : BaseEntity
{
    public required string Name { get; set; }

    public List<Movie> Movies { get; set; } = new List<Movie>();



}