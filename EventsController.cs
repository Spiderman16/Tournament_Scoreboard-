using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TournamentScoreboard.Infra;
using TournamentScoreboard.Core;

namespace Web.Controllers;

public class EventsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
        => View(await db.Events.ToListAsync());

    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(Event model)
    {
        if (!ModelState.IsValid) return View(model);
        db.Events.Add(model);
        await db.SaveChangesAsync();
        return RedirectToAction("Details", new { id = model.Id });
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var ev = await db.Events
            .Include(e => e.Divisions)
            .FirstOrDefaultAsync(e => e.Id == id);
        if (ev == null) return NotFound();
        return View(ev);
    }
}
