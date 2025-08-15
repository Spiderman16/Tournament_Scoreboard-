using Microsoft.AspNetCore.Mvc;
using TournamentScoreboard.Infra;
using Microsoft.EntityFrameworkCore;

namespace Web.Controllers;

public class HomeController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var events = await db.Events.Include(e => e.Divisions).ToListAsync();
        return View(events);
    }
}
