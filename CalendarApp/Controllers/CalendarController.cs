using CalendarApp.Data;
using CalendarApp.Models;
using CalendarApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CalendarApp.Controllers
{
    [Authorize]
    public class CalendarController : Controller
    {
        private readonly AppDbContext _db;
        private readonly UserManager<AppUser> _um;

        public CalendarController(AppDbContext db, UserManager<AppUser> um)
        {
            _db = db;
            _um = um;
        }

        public async Task<IActionResult> Index(int? year, int? month)
        {
            var today = DateTime.Today;
            int y = year ?? today.Year;
            int m = month ?? today.Month;

            var uid = _um.GetUserId(User)!;
            var first = new DateTime(y, m, 1);
            var last = first.AddMonths(1).AddDays(-1);

            var events = await _db.CalendarEvents
                                  .Where(e => e.UserId == uid && e.Date >= first && e.Date <= last)
                                  .OrderBy(e => e.Date)
                                  .ToListAsync();

            var vm = CalendarBuilder.Build(y, m, events);

            ViewBag.SelectedYear = y;
            ViewBag.SelectedMonth = m;

            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm] CalendarEvent dto)
        {
            ModelState.Remove(nameof(CalendarEvent.UserId));

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            dto.Id = 0;
            dto.UserId = _um.GetUserId(User)!;
            dto.Date = dto.Date.Date;

            _db.CalendarEvents.Add(dto);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { year = dto.Date.Year, month = dto.Date.Month });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Update([FromForm] CalendarEvent dto)
        {
            ModelState.Remove(nameof(CalendarEvent.UserId));
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var uid = _um.GetUserId(User)!;
            var ev = await _db.CalendarEvents.FirstOrDefaultAsync(x => x.Id == dto.Id && x.UserId == uid);
            if (ev == null) return NotFound();

            ev.Title = dto.Title;
            ev.Description = dto.Description;
            ev.Date = dto.Date.Date;
            ev.Duration = dto.Duration;
            ev.Link = dto.Link;

            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { year = ev.Date.Year, month = ev.Date.Month });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, DateTime date)
        {
            var uid = _um.GetUserId(User)!;
            var ev = await _db.CalendarEvents.FirstOrDefaultAsync(x => x.Id == id && x.UserId == uid);
            if (ev == null) return NotFound();

            _db.CalendarEvents.Remove(ev);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { year = date.Year, month = date.Month });
        }
    }
}
