using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Models;

public class AppDbContext : DbContext
{
   public AppDbContext(DbContextOptions<AppDbContext> options) 
         : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PlayerStats>().HasKey(s => new { s.PlayerID , s.StatsID});
        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Player> Players {get; set;}
    public DbSet<Stats> Stats {get; set;}
    public DbSet<PlayerStats> PlayerStats {get; set;}
}