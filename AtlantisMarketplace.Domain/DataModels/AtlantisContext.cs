using AtlantisMarketplace.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace AtlantisMarketplace.Domain.DataModels;

public class AtlantisContext : DbContext
{
    public AtlantisContext(DbContextOptions<AtlantisContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>()
            .Property(p => p.Id)
            .ValueGeneratedNever();
    }

    public DbSet<Item> Items { get; set; }
    public DbSet<Order> Orders { get; set; }
}