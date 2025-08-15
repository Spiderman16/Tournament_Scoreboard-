using TournamentScoreboard.Core;

namespace TournamentScoreboard.Infra;

public class FakeDb {
    // Placeholder 'persistence' for early development / testing without EF Core
    public List<Event> Events { get; } = new();
    public List<Division> Divisions { get; } = new();
    public List<Competitor> Competitors { get; } = new();
    public List<Match> Matches { get; } = new();
}
