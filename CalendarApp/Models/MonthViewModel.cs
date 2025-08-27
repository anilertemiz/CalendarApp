using CalendarApp.Data;

namespace CalendarApp.Models
{
    public class MonthViewModel
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public List<DayCellVm> Cells { get; set; } = new List<DayCellVm>();
    }

    public class DayCellVm
    {
        public DateTime Date { get; set; }
        public bool IsCurrentMonth { get; set; }
        public List<CalendarEvent> Events { get; set; } = new List<CalendarEvent>();
    }
}
