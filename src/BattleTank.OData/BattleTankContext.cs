using BattleTank.Domain;
using Microsoft.EntityFrameworkCore;

namespace BattleTank.OData;

public class BattleTankContext(DbContextOptions<BattleTankContext> options) : DbContext(options)
{
    public DbSet<Player> Players { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Player>()
            .ToContainer("Players")
            .HasPartitionKey(p => p.Id);
    }
}