using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CalendarApp.Data;
using CalendarApp.Areas.Admin.Models;
using System.Collections.Generic;

namespace CalendarApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UsersController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public UsersController(AppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string q)
        {
            var query = _userManager.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(u => u.UserName.Contains(q) || u.Email.Contains(q));

            var items = await query
                .OrderBy(u => u.UserName)
                .Select(u => new UserListItemVM
                {
                    Id = u.Id,
                    UserName = u.FirstName + " " + u.LastName,
                    Email = u.Email
                })
                .ToListAsync();

            foreach (var it in items)
            {
                var user = await _userManager.FindByIdAsync(it.Id);
                var roles = await _userManager.GetRolesAsync(user);
                it.Roles = string.Join(", ", roles);
            }

            ViewBag.Search = q;
            return View(items);
        }

        public async Task<IActionResult> Details(string id, int? month, int? year)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var selectedYear = year ?? DateTime.Now.Year;
            var selectedMonth = month ?? DateTime.Now.Month;

            var vm = new UserDetailsVM
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                FullName = (user.FirstName ?? "") + " " + (user.LastName ?? ""),
                Weekly = new List<ChartPoint>(),
                Monthly = new List<ChartPoint>(),
                Yearly = new List<ChartPoint>()
            };

            DateTime startOfWeek;
            if (!month.HasValue && !year.HasValue)
                startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + 1);
            else
            {
                var startOfMonth = new DateTime(selectedYear, selectedMonth, 1);
                startOfWeek = startOfMonth.AddDays(-(int)startOfMonth.DayOfWeek + 1);
            }
            var endOfWeek = startOfWeek.AddDays(7);

            var weekEvents = await _context.CalendarEvents
                .Where(e => e.UserId == id && e.Date >= startOfWeek && e.Date < endOfWeek)
                .ToListAsync();

            var groupedWeek = weekEvents
                .GroupBy(e => e.Date.DayOfWeek)
                .Select(g => new { Day = g.Key, Hours = g.Sum(x => x.Duration) })
                .ToList();

            var weekDays = new[] { "Paz", "Pzt", "Salı", "Çar", "Per", "Cum", "Cts" };
            for (int i = 0; i < 7; i++)
            {
                var log = groupedWeek.FirstOrDefault(l => (int)l.Day == i);
                vm.Weekly.Add(new ChartPoint
                {
                    Label = weekDays[i],
                    Hours = (int)(log?.Hours ?? 0)
                });
            }

            var startOfMonthSel = new DateTime(selectedYear, selectedMonth, 1);
            var endOfMonth = startOfMonthSel.AddMonths(1);

            var monthEvents = await _context.CalendarEvents
                .Where(e => e.UserId == id && e.Date >= startOfMonthSel && e.Date < endOfMonth)
                .ToListAsync();

            int daysInMonth = DateTime.DaysInMonth(selectedYear, selectedMonth);
            var groupedMonth = monthEvents
                .GroupBy(e => e.Date.Day)
                .Select(g => new { Day = g.Key, Hours = g.Sum(x => x.Duration) })
                .ToList();

            for (int d = 1; d <= daysInMonth; d++)
            {
                var log = groupedMonth.FirstOrDefault(l => l.Day == d);
                vm.Monthly.Add(new ChartPoint
                {
                    Label = d.ToString(),
                    Hours = (int)(log?.Hours ?? 0)
                });
            }

            var startOfYear = new DateTime(selectedYear, 1, 1);
            var endOfYear = startOfYear.AddYears(1);

            var yearEvents = await _context.CalendarEvents
                .Where(e => e.UserId == id && e.Date >= startOfYear && e.Date < endOfYear)
                .ToListAsync();

            var groupedYear = yearEvents
                .GroupBy(e => e.Date.Month)
                .Select(g => new { Month = g.Key, Hours = g.Sum(x => x.Duration) })
                .ToList();

            for (int m = 1; m <= 12; m++)
            {
                var log = groupedYear.FirstOrDefault(l => l.Month == m);
                vm.Yearly.Add(new ChartPoint
                {
                    Label = $"{m}. Ay",
                    Hours = (int)(log?.Hours ?? 0)
                });
            }

            ViewBag.SelectedMonth = selectedMonth;
            ViewBag.SelectedYear = selectedYear;

            return View(vm);
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction(nameof(Index));

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return RedirectToAction(nameof(Index));

            var result = await _userManager.DeleteAsync(user);

            TempData[result.Succeeded ? "Ok" : "Err"] =
                result.Succeeded ? "Kullanıcı silindi." :
                string.Join(" | ", result.Errors.Select(e => e.Description));

            return RedirectToAction(nameof(Index));
        }
    }

    public class UserListItemVM
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Roles { get; set; }
    }
}
