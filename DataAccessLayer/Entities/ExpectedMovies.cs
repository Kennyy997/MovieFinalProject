using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using MovieFinalProject.DataContext.Entities;

namespace MovieFinalProject.DataAccessLayer.Entities
{    public class ExpectedMovies : BaseEntity
    {
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required string Director { get; set; }
        public required string Cast { get; set; }
        public required DateTime ReleaseDate { get; set; }
        public required int MovieTime { get; set; }
        public required decimal Rating { get; set; }
        public required string PosterUrl { get; set; }
        public string TrailerUrl { get; set; } = null!;
        public  int GenreId { get; set; }
        public int CountryId { get; set; }
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
        [NotMapped]
        public IFormFile TrailerPoster { get; set; } = null!;
        public List<Country> Country { get; set; } = new List<Country>();
        public List<Genre> Genres { get; set; } = new List<Genre>();
        public List<Actor>? Actors { get; set; } 
        public List<Review>? Reviews { get; set; }
    }
}
