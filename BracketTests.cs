using Xunit;
using TournamentScoreboard.Core;
using System.Collections.Generic;
using System.Linq;
using System;

namespace TournamentScoreboard.Tests;

public class BracketTests
{
    [Fact]
    public void Seed_EvenPairs_AllMatchesHaveTwoCompetitors()
    {
        var comps = new List<Competitor> {
            new Competitor { DisplayName = "A" },
            new Competitor { DisplayName = "B" },
            new Competitor { DisplayName = "C" },
            new Competitor { DisplayName = "D" }
        };
        var svc = new BracketService();
        var matches = svc.SeedSingleElimination(comps, Guid.NewGuid());
        Assert.Equal(2, matches.Count);
        Assert.All(matches, m => Assert.True(m.CompetitorAId != null && m.CompetitorBId != null));
    }

    [Fact]
    public void Seed_OddCount_LastMatchHasBye()
    {
        var comps = new List<Competitor> {
            new Competitor { DisplayName = "A" },
            new Competitor { DisplayName = "B" },
            new Competitor { DisplayName = "C" }
        };
        var svc = new BracketService();
        var matches = svc.SeedSingleElimination(comps, Guid.NewGuid());
        Assert.Equal(2, matches.Count);
        Assert.Contains(matches, m => m.CompetitorBId == null);
    }
}
