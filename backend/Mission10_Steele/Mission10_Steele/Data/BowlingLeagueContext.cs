using Microsoft.EntityFrameworkCore;
using Mission10_Steele.Models;

namespace Mission10_Steele.Data;

public class BowlingLeagueContext : DbContext
{
    public BowlingLeagueContext(DbContextOptions<BowlingLeagueContext> options) : base(options)
    {
    }

    public DbSet<Bowler> Bowlers { get; set; }

    public DbSet<Team> Teams { get; set; }
}