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
        public required double MovieTime { get; set; }
        public required decimal Rating { get; set; }
        public int GenreId { get; set; }
        public Genre? Genre { get; set; }

        [NotMapped]
        public IFormFile? PosterFile { get; set; }
        public string? PosterUrl { get; set; }
        public string? TrailerUrl { get; set; }
        [NotMapped]

        public IFormFile? TrailerPoster { get; set; }
        public int CountryId { get; set; }
        public Country? Country { get; set; }
        public List<Slider> sliders { get; set; } = new List<Slider>();
        public List<Review>? Reviews { get; set; }

    }
}
