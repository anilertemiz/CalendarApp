namespace CalendarApp.Models.Admin
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalEvents { get; set; }
        public int EventsToday { get; set; }
        public int ActiveRefreshTokens { get; set; }

        public List<AdminEventRow> RecentEvents { get; set; } = new();

        public List<UserStat> TopUsers { get; set; } = new();
    }

    public class AdminEventRow
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public decimal Duration { get; set; }
        public string Title { get; set; } = default!;
        public string? UserEmail { get; set; }
    }

    public class UserStat
    {
        public string UserId { get; set; } = default!;
        public string FullName { get; set; } = "(kullanıcı)";
        public string? Email { get; set; }
        public int TotalEvents { get; set; }
        public int ThisMonthEvents { get; set; }
    }
}