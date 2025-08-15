using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TournamentScoreboard.Infra;
using TournamentScoreboard.Core;

namespace Web.Controllers;

public class DivisionsController(AppDbContext db, IBracketService bracket) : Controller
{
    public async Task<IActionResult> Details(Guid id)
    {
        var div = await db.Divisions
            .Include(d => d.Event)
            .Include(d => d.Competitors)
            .Include(d => d.Matches).ThenInclude(m => m.CompetitorA)
            .Include(d => d.Matches).ThenInclude(m => m.CompetitorB)
            .FirstOrDefaultAsync(d => d.Id == id);
        if (div == null) return NotFound();
        return View(div);
    }

    public IActionResult Create(Guid eventId) => View(new Division { EventId = eventId });

    [HttpPost]
    public async Task<IActionResult> Create(Division model)
    {
        if (!ModelState.IsValid) return View(model);
        db.Divisions.Add(model);
        await db.SaveChangesAsync();
        return RedirectToAction("Details", new { id = model.Id });
    }

    [HttpPost]
    public async Task<IActionResult> Seed(Guid id)
    {
        var div = await db.Divisions.Include(d => d.Competitors).FirstOrDefaultAsync(d => d.Id == id);
        if (div == null) return NotFound();
        if (div.Competitors.Count == 0) return BadRequest("No competitors to seed.");
        var matches = bracket.SeedSingleElimination(div.Competitors, div.Id);
        db.Matches.AddRange(matches);
        await db.SaveChangesAsync();
        return RedirectToAction("Details", new { id = id });
    }
}
