using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AutoMapper;
using MovieFinalProject.Data;
using MovieFinalProject.DataAccessLayer.Entities;
using MovieFinalProject.DataContext.Entities;
namespace MovieFinalProject.ViewModel
{
    public class HomeViewModel
    {
        public ExpectedMovies? ExpectedMovie { get; set; }
        public List<Movie> Movies { get; set; } = new List<Movie>(); 
        public Movie? Movie { get; set; }
        public List<Genre> Genres { get; set; } = new List<Genre>();
        public List<Country> Countries { get; set; } = new List<Country>();
        public List<Review> Reviews { get; set; } = new List<Review>();
        public List<ExpectedMovies> ExpectedMovies { get; set; } = new List<ExpectedMovies>();
        public List<Quality> Qualities { get; set; } = new List<Quality>();
        public List<AppUser> appUsers { get; set; } = new List<AppUser>();
        public List<PricingPlan> PricingPlans { get; set; } =new List<PricingPlan>();
        public List<PricingFeature> PricingFeatures { get; set; } = new List<PricingFeature>();
        public List<Slider> sliders { get; set; }= new List<Slider>();
        public List<WishList> wishList { get; set; } = new List<WishList>();
        public int CurrentPage { get; internal set; }
        public int TotalPages { get; internal set; }
        public UpdateUserDto UpdateUser { get; set; } = new();
        public List<WishList> WishLists { get; set; } = new List<WishList> ();

        public List<UserStatsViewModel> UserStatsViewModels = new List<UserStatsViewModel>();
        public List<Movie> Favorites { get; set; } = new List<Movie>();
        public List<UserStatsViewModel> Stats { get; set; } = new List<UserStatsViewModel>();
        public AppUser? User { get; set; }
        public bool IsAuthenticated { get; internal set; }
    }

    public class UpdateUserDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }

        public IFormFile? ProfilPhoto { get; set; }

        public string? OldPassword { get; set; }
        public string? NewPassword { get; set; }
    }
}
