using MovieFinalProject.DataContext.Entities;

namespace MovieFinalProject.ViewModel
{
    public class ProfileViewModel
    {
        public AppUser User { get; set; } = null!;
        public List<UserStatsViewModel> Stats { get; set; } = new();
        public List<Movie> Favorites { get; set; } = new();
        public List<PricingPlan> PricingPlans { get; set; } = new();
    }
}
