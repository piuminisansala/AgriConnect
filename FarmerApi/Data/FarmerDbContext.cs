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

        // OfficerId is only an id, the officer is in another database
        modelBuilder.Entity<SupplyRequest>(entity =>
        {
            // each request has one farmer; a farmer with requests can't be deleted
            entity.HasOne(r => r.Farmer)
                  .WithMany()
                  .HasForeignKey(r => r.FarmerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // QuotationId and SupplierId are only ids, they are in the supplier database
        modelBuilder.Entity<Order>(entity =>
        {
            // each request has at most one order
            entity.HasOne(o => o.SupplyRequest)
                  .WithOne(r => r.Order)
                  .HasForeignKey<Order>(o => o.SupplyRequestId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(o => o.Farmer)
                  .WithMany()
                  .HasForeignKey(o => o.FarmerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CropListing>(entity =>
        {
            entity.HasOne(c => c.Farmer)
                  .WithMany()
                  .HasForeignKey(c => c.FarmerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
