using System.Linq;
using AutoMapper;
using MovieFinalProject.BusinessLogicLayer.Dto_s;
using MovieFinalProject.DataAccessLayer.Entities;
using MovieFinalProject.DataContext.Entities;
using MovieFinalProjectBusinessLogicLayer.Dto_s;

namespace MovieFinalProject.BusinessLogicLayer.AutoMapping
{
    public class AutoMapping : Profile
    {
        public AutoMapping()
        {
            CreateMap<Movie, MovieDto>()
                .ForMember(dest => dest.Country, opt => opt.MapFrom(src => src.Country)) // single Country
                .ForMember(dest => dest.Genres, opt => opt.MapFrom(src => src.Genres))
                .ForMember(dest => dest.Actors, opt => opt.MapFrom(src => src.Actors))
                .ForMember(dest => dest.Reviews, opt => opt.MapFrom(src => src.Reviews))
                .ReverseMap();

            CreateMap<MovieCreateDto, Movie>().ReverseMap();
            CreateMap<MovieUpdateDto, Movie>().ReverseMap();

            // Country -> CountryDto
            CreateMap<Country, CountryDto>()
                .ReverseMap();
            CreateMap<CountryCreateDto, Country>().ReverseMap();
            CreateMap<CountryUpdateDto, Country>().ReverseMap();

            // Genre -> GenreDto
            CreateMap<Genre, GenreDto>()
                .ReverseMap();
            CreateMap<GenreCreateDto, Genre>().ReverseMap();
            CreateMap<GenreUpdateDto, Genre>().ReverseMap();

            // Actor -> ActorDto
            CreateMap<Actor, ActorDto>()
                .ForMember(dest => dest.Movies, opt => opt.MapFrom(src => src.Movie)) // nested mapping
                .ReverseMap();
            CreateMap<ActorCreateDto, Actor>().ReverseMap();
            CreateMap<ActorUpdateDto, Actor>().ReverseMap();

            // Review -> ReviewDto
            CreateMap<Review, ReviewDto>()
                .ForMember(dest => dest.Movie, opt => opt.MapFrom(src => src.Movie))
                .ReverseMap();
            CreateMap<ReviewCreateDto, Review>().ReverseMap();
            CreateMap<ReviewUpdateDto, Review>().ReverseMap();

            // Quality -> QualityDto
            CreateMap<Quality, QualityDto>().ReverseMap();
            CreateMap<QualityCreateDto, Quality>().ReverseMap();
            CreateMap<QualityUpdateDto, Quality>().ReverseMap();

            // ExpectedMovies -> ExpectedMovieDto
            CreateMap<ExpectedMovies, ExpectedMovieDto>()
                .ForMember(dest => dest.Genres, opt => opt.MapFrom(src => src.Genres))
                .ForMember(dest => dest.Actors, opt => opt.MapFrom(src => src.Actors))
                .ReverseMap();
            CreateMap<ExpectedMovieCreateDto, ExpectedMovies>().ReverseMap();
            CreateMap<ExpectedMovieUpdateDto, ExpectedMovies>().ReverseMap();

            // Contact -> ContactDto
            CreateMap<Contact, ContactDto>().ReverseMap();
            CreateMap<ContactCreateDto, Contact>().ReverseMap();
            CreateMap<ContactUpdateDto, Contact>().ReverseMap();

            // Slider -> SliderDto
            CreateMap<Slider, SliderDto>().ReverseMap();
            CreateMap<SliderCreateDto, Slider>().ReverseMap();
            CreateMap<SliderUpdateDto, Slider>().ReverseMap();

           
        }
    }
}
