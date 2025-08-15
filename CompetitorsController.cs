using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TournamentScoreboard.Infra;
using TournamentScoreboard.Core;

namespace Web.Controllers;

public class CompetitorsController(AppDbContext db) : Controller
{
    public IActionResult Create(Guid divisionId) => View(new Competitor { DivisionId = divisionId });

    [HttpPost]
    public async Task<IActionResult> Create(Competitor model)
    {
        if (!ModelState.IsValid) return View(model);
        db.Competitors.Add(model);
        await db.SaveChangesAsync();
        return RedirectToAction("Details", "Divisions", new { id = model.DivisionId });
    }
}
