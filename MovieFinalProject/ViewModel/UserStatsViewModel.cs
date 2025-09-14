namespace MovieFinalProject.ViewModel
{
    public class UserStatsViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool EmailConfirmed { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
        public IFormFile? Avatar { get; set; }
        public string? AvatarUrl { get; set; }
        public string AvatarPreviewUrl => AvatarUrl ?? "/assets/img/user.svg";
        public string PlanName { get; set; } = string.Empty;
        public string PlanPrice { get; set; } = string.Empty;
        public DateTime? SubscriptionEndDate { get; set; }
        public int WatchedFilms { get; set; }
        public int Comments { get; set; }
        public int Reviews { get; set; }
        public int FavoritesCount { get; set; }
        public string? Title { get; set; }        
        public string? Value { get; set; }        
        public string? Icon { get; set; }
    }
}
