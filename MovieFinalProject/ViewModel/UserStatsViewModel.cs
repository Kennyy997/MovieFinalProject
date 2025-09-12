namespace MovieFinalProject.ViewModel
{
    public class UserStatsViewModel
    {
        public string PlanName { get; set; } = string.Empty;
        public string PlanPrice { get; set; } = string.Empty;
        public int WatchedFilms { get; set; }
        public int Comments { get; set; }
        public int Reviews { get; set; }
        public string Title { get; set; } = string.Empty; // məsələn: "Films watched"
        public string Value { get; set; } = string.Empty; // məsələn: "1678"
        public string Icon { get; set; } = string.Empty;  // məsələn: "ti ti-movie"
    }
}
