using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieFinalProject.DataAccessLayer.Entities;
using MovieFinalProject.DataContext.Entities;

namespace MovieFinalProject.BusinessLogicLayer.Dto_s
{
    public class ExpectedMovieDto
    {
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required string Director { get; set; }
        public required string Cast { get; set; }
        public required DateTime ReleaseDate { get; set; }
        public required double MovieTime { get; set; }
        public required decimal Rating { get; set; }
        public required string PosterUrl { get; set; }
        public string TrailerUrl { get; set; } = null!;
        public required int GenreId { get; set; }
        public int CountryId { get; set; }
        public List<Country> Country { get; set; } = new List<Country>();
        public List<SliderDto> sliders { get; set; } = new List<SliderDto>();
        public List<Genre> Genres { get; set; } = new List<Genre>();
        public List<Actor> Actors { get; set; } = new List<Actor>();
        public List<Review>? Reviews { get; set; }
    }
    public class ExpectedMovieCreateDto
    {
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required string Director { get; set; }
        public required string Cast { get; set; }
        public required DateTime ReleaseDate { get; set; }
        public required double MovieTime { get; set; }
        public required decimal Rating { get; set; }
        public required string PosterUrl { get; set; }
        public string TrailerUrl { get; set; } = null!;
        public required int GenreId { get; set; }
        public int CountryId { get; set; }
        public List<Country> Country { get; set; } = new List<Country>();
        public List<SliderDto> sliders { get; set; } = new List<SliderDto>();
        public List<Genre> Genres { get; set; } = new List<Genre>();
        public List<Actor> Actors { get; set; } = new List<Actor>();
        public List<Review>? Reviews { get; set; }
    }
    public class ExpectedMovieUpdateDto
    {
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required string Director { get; set; }
        public required string Cast { get; set; }
        public required DateTime ReleaseDate { get; set; }
        public required double MovieTime { get; set; }
        public required decimal Rating { get; set; }
        public required string PosterUrl { get; set; }
        public string TrailerUrl { get; set; } = null!;
        public required int GenreId { get; set; }
        public int CountryId { get; set; }
        public List<Country> Country { get; set; } = new List<Country>();
        public List<SliderDto> sliders { get; set; } = new List<SliderDto>();
        public List<Genre> Genres { get; set; } = new List<Genre>();
        public List<Actor> Actors { get; set; } = new List<Actor>();
        public List<Review>? Reviews { get; set; }
    }
}
