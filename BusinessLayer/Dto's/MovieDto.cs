using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieFinalProject.DataContext.Entities;

namespace MovieFinalProjectBusinessLogicLayer.Dto_s
{
    public class MovieDto
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required DateTime ReleaseDate { get; set; } = DateTime.Now;
        public required double MovieTime { get; set; }
        [Range(0, 10)]
        public required decimal Rating { get; set; }
        public required string PosterUrl { get; set; }
        public string TrailerUrl { get; set; } = null!;
        public CountryDto? Country { get; set; }
        public List<GenreDto> Genres { get; set; } = new();
        public List<ActorDto> Actors { get; set; } = new();
        public List<ReviewDto>? Reviews { get; set; }
    }

    public class MovieCreateDto
    {
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required DateTime ReleaseDate { get; set; }= DateTime.Now;
        public required double MovieTime { get; set; }
        [Range(0, 10)]

        public required decimal Rating { get; set; }
        public required string PosterUrl { get; set; }
        public string TrailerUrl { get; set; } = null!;
        public CountryDto? Country { get; set; }
        public List<GenreDto> Genres { get; set; } = new();
        public List<ActorDto> Actors { get; set; } = new();
        public List<ReviewDto>? Reviews { get; set; }
    }

    public class MovieUpdateDto
    {        public required string Title { get; set; }
        public required string Description { get; set; }
        public required DateTime ReleaseDate { get; set; } = DateTime.Now;
        public required double MovieTime { get; set; }
        [Range(0, 10)]
        public required decimal Rating { get; set; }
        public required string PosterUrl { get; set; }
        public string TrailerUrl { get; set; } = null!;
        public CountryDto? Country { get; set; }
        public List<GenreDto> Genres { get; set; } = new();
        public List<ActorDto> Actors { get; set; } = new();
        public List<ReviewDto>? Reviews { get; set; }
    }
}
