using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TournamentScoreboard.Infra;
using TournamentScoreboard.Core;

namespace Web.Controllers;

public class MatchesController(AppDbContext db, IMatchService ms) : Controller
{
    public async Task<IActionResult> Control(Guid id)
    {
        var m = await db.Matches
            .Include(m => m.CompetitorA)
            .Include(m => m.CompetitorB)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (m == null) return NotFound();
        return View(m);
    }

    [HttpPost]
    public async Task<IActionResult> Add(Guid id, int side, int points = 1)
    {
        var m = await db.Matches.FindAsync(id);
        if (m == null) return NotFound();
        ms.AddScore(m, side, points);
        await db.SaveChangesAsync();
        return RedirectToAction("Control", new { id });
    }

    [HttpPost] public async Task<IActionResult> Start(Guid id) { var m = await db.Matches.FindAsync(id); if (m==null) return NotFound(); ms.Start(m); await db.SaveChangesAsync(); return RedirectToAction("Control", new { id }); }
    [HttpPost] public async Task<IActionResult> Pause(Guid id) { var m = await db.Matches.FindAsync(id); if (m==null) return NotFound(); ms.Pause(m); await db.SaveChangesAsync(); return RedirectToAction("Control", new { id }); }
    [HttpPost] public async Task<IActionResult> End(Guid id)   { var m = await db.Matches.FindAsync(id); if (m==null) return NotFound(); ms.End(m);   await db.SaveChangesAsync(); return RedirectToAction("Display", new { id }); }

    public async Task<IActionResult> Display(Guid id)
    {
        var m = await db.Matches
            .Include(m => m.CompetitorA)
            .Include(m => m.CompetitorB)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (m == null) return NotFound();
        return View(m);
    }
}
