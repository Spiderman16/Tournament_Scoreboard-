using TournamentScoreboard.Core;

namespace TournamentScoreboard.Infra;

public static class Seed
{
    public static void EnsureSeed(AppDbContext db)
    {
        if (db.Events.Any()) return;
        var ev = new Event { Name = "Sample Open", StartDate = DateTime.Today };
        db.Events.Add(ev);
        var div = new Division { Name = "Division A", Event = ev };
        db.Divisions.Add(div);
        var names = new[] { "Team Alpha", "Team Beta", "Team Gamma", "Team Delta", "Team Epsilon" };
        var comp = names.Select(n => new Competitor { Division = div, DisplayName = n }).ToList();
        db.Competitors.AddRange(comp);
        db.SaveChanges();
    }
}
