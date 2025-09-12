using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace MovieFinalProject.DataContext.Entities
{
    public class Actor : BaseEntity
    {
        public required string Name { get; set; }
        public required string Career { get; set; }
        public required string Heigh   { get; set; } 
        public required DateTime DateOfBirth { get; set; }
        public required string BornPlace { get; set; }
        [NotMapped]
        public IFormFile ProfilePictures { get; set; } = null!;
        public required string ProfilePicture { get; set; }
         public required int Age { get; set; }
        public required string Zodiac { get; set; }
        public required List<Genre>Genres { get; set; } 
        public required int TotalMovies { get; set; }
        public required string FirstMovie { get; set; }
        public required string LastMovie { get; set; }
        public required string BestMovie { get; set; }
        public List<Movie> Movie { get; set; } = new List<Movie>();

    }
}
