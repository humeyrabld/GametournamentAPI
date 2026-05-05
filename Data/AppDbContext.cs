using Microsoft.EntityFrameworkCore;
using GameTournamentApi.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<Tournament> Tournaments { get; set; }
    public DbSet<Game> Games { get; set; }
}