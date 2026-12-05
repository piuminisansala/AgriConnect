using Microsoft.EntityFrameworkCore;
using FarmerApi.Entities;
using AgriConnect.Shared.Entities;

namespace FarmerApi.Data;

public class FarmerDbContext(DbContextOptions<FarmerDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<SupplyRequest> SupplyRequests { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<CropListing> CropListings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // username and email must be unique
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
        });
    }
}
