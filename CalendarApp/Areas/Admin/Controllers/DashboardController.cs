using CalendarApp.Data;
using CalendarApp.Models.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CalendarApp.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<AppUser> _um;

    public DashboardController(AppDbContext db, UserManager<AppUser> um)
    {
        _db = db; _um = um;
    }

    public async Task<IActionResult> Index()
    {
        var today = DateTime.UtcNow.Date;
        var firstOfMonth = new DateTime(today.Year, today.Month, 1);

        var totalUsers = await _um.Users.CountAsync();
        var totalEvents = await _db.CalendarEvents.CountAsync();
        var eventsToday = await _db.CalendarEvents.CountAsync(e => e.Date.Date == today);
        var activeRefresh = await _db.RefreshTokens
            .CountAsync(t => t.Revoked == null && t.Expires >= DateTime.UtcNow);

        var recent = await _db.CalendarEvents
            .OrderByDescending(e => e.Date)
            .Take(10)
            .Select(e => new AdminEventRow
            {
                Id = e.Id,
                Date = e.Date,
                Duration = e.Duration,
                Title = e.Title,
                UserEmail = _db.Users.Where(u => u.Id == e.UserId).Select(u => u.Email).FirstOrDefault()
            })
            .ToListAsync();

        var topUsersRaw = await _db.CalendarEvents
            .GroupBy(e => e.UserId)
            .Select(g => new {
                UserId = g.Key,
                Total = g.Count(),
                ThisMonth = g.Count(x => x.Date >= firstOfMonth)
            })
            .OrderByDescending(x => x.Total)
            .Take(8)
            .ToListAsync();

        var userIds = topUsersRaw.Select(x => x.UserId).ToList();
        var userMap = await _um.Users
            .Where(u => userIds.Contains(u.Id))
            .Select(u => new { u.Id, u.FirstName, u.LastName, u.Email })
            .ToDictionaryAsync(x => x.Id);

        var vm = new AdminDashboardViewModel
        {
            TotalUsers = totalUsers,
            TotalEvents = totalEvents,
            EventsToday = eventsToday,
            ActiveRefreshTokens = activeRefresh,
            RecentEvents = recent,
            TopUsers = topUsersRaw.Select(t =>
            {
                userMap.TryGetValue(t.UserId, out var u);
                return new UserStat
                {
                    UserId = t.UserId,
                    FullName = u != null ? $"{u.FirstName} {u.LastName}" : "(silinmiş kullanıcı)",
                    Email = u?.Email,
                    TotalEvents = t.Total,
                    ThisMonthEvents = t.ThisMonth
                };
            }).ToList()
        };

        return View(vm);
    }
}
