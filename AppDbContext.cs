using Microsoft.EntityFrameworkCore;
using TournamentScoreboard.Core;

namespace TournamentScoreboard.Infra;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Division> Divisions => Set<Division>();
    public DbSet<Competitor> Competitors => Set<Competitor>();
    public DbSet<Match> Matches => Set<Match>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Event>()
            .HasMany(e => e.Divisions)
            .WithOne(d => d.Event!)
            .HasForeignKey(d => d.EventId);

        b.Entity<Division>()
            .HasMany(d => d.Competitors)
            .WithOne(c => c.Division!)
            .HasForeignKey(c => c.DivisionId);

        b.Entity<Division>()
            .HasMany(d => d.Matches)
            .WithOne(m => m.Division!)
            .HasForeignKey(m => m.DivisionId);

        b.Entity<Match>()
            .HasOne(m => m.CompetitorA)
            .WithMany()
            .HasForeignKey(m => m.CompetitorAId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<Match>()
            .HasOne(m => m.CompetitorB)
            .WithMany()
            .HasForeignKey(m => m.CompetitorBId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
