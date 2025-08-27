using CalendarApp.Data;
using CalendarApp.Models;

namespace CalendarApp.Services
{
    public static class CalendarBuilder
    {
        public static MonthViewModel Build(int year, int month, IEnumerable<CalendarEvent> events)
        {
            var first = new DateTime(year, month, 1);
            var start = first.AddDays(-(int)(first.DayOfWeek == 0 ? 6 : (int)first.DayOfWeek - 1));

            var model = new MonthViewModel
            {
                Year = year,
                Month = month,
                MonthName = first.ToString("MMMM").ToUpper(new System.Globalization.CultureInfo("tr-TR"))
            };

            for (int i = 0; i < 42; i++)
            {
                var d = start.AddDays(i).Date;
                model.Cells.Add(new DayCellVm
                {
                    Date = d,
                    IsCurrentMonth = d.Month == month,
                    Events = events.Where(e => e.Date.Date == d).ToList()
                });
            }
            return model;
        }
    }
}
