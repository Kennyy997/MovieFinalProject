using System.ComponentModel.DataAnnotations.Schema;
using MovieFinalProject.DataAccessLayer.Entities;
using MovieFinalProject.DataContext.Entities;
namespace MovieFinalProject.ViewModel
{
    public class HomeViewModel
    {
    
        public List<Movie> Movies { get; set; } = new List<Movie>();
        public List<Genre> Genres { get; set; } = new List<Genre>();
        public List<Actor> Actors { get; set; } = new List<Actor>();
        public List<Country> Countries { get; set; } = new List<Country>();
        public List<Review> Reviews { get; set; } = new List<Review>();
        public List<ExpectedMovies> ExpectedMovies { get; set; } = new List<ExpectedMovies>();
        public List<Quality> Qualities { get; set; } = new List<Quality>();
        public List<AppUser> appUsers { get; set; } = new List<AppUser>();
        public List<PricingPlan> PricingPlans { get; set; } =new List<PricingPlan>();
        public List<PricingFeature> PricingFeatures { get; set; } = new List<PricingFeature>();
        public List<Slider> sliders { get; set; }= new List<Slider>();
        public List<WishList> wishList { get; set; } = new List<WishList>();
        public List<UserStatsViewModel> UserStatsViewModels = new List<UserStatsViewModel>();

    }
}
