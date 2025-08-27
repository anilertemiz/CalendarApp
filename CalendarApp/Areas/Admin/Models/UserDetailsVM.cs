using System.Collections.Generic;

namespace CalendarApp.Areas.Admin.Models
{
    public class UserDetailsVM
    {
        public string Id { get; set; } = "";
        public string UserName { get; set; } = "";
        public string Email { get; set; } = "";
        public string FullName { get; set; }

        public List<ChartPoint> Weekly { get; set; } = new();
        public List<ChartPoint> Monthly { get; set; } = new();
        public List<ChartPoint> Yearly { get; set; } = new();
    }
}
