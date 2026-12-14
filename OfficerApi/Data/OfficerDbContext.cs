using Microsoft.EntityFrameworkCore;
using OfficerApi.Entities;
using AgriConnect.Shared.Entities;

namespace OfficerApi.Data;

public class OfficerDbContext(DbContextOptions<OfficerDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Verification> Verifications { get; set; }
    public DbSet<Recommendation> Recommendations { get; set; }

    // Called by EF Core when the model is being built.
    // Use this to customize how tables, columns, and relationships are created.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Always call the base method first.
        base.OnModelCreating(modelBuilder);

        // Configure the User table
        modelBuilder.Entity<User>(entity =>
        {
            // Username must be unique across all officers
            entity.HasIndex(e => e.Username).IsUnique();

            // Email must be unique across all officers
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Configure the Verification table and its relationship with User (Officer)
        // SupplyRequestId is not a foreign key because requests are in the farmer database
        modelBuilder.Entity<Verification>(entity =>
        {
            // Each Verification is done by one Officer (User)
            entity.HasOne(v => v.Officer)
                  // An Officer can do many Verifications
                  .WithMany()
                  // The foreign key column is OfficerId
                  .HasForeignKey(v => v.OfficerId)
                  // When deleting an Officer, prevent deletion if they have verifications
                  .OnDelete(DeleteBehavior.Restrict);

            // A request can only be verified once
            entity.HasIndex(v => v.SupplyRequestId).IsUnique();
        });

        // Configure the Recommendation table and its relationship with User (Officer)
        modelBuilder.Entity<Recommendation>(entity =>
        {
            // Each Recommendation is posted by one Officer (User)
            entity.HasOne(r => r.Officer)
                  // An Officer can post many Recommendations
                  .WithMany()
                  // The foreign key column is OfficerId
                  .HasForeignKey(r => r.OfficerId)
                  // When deleting an Officer, also delete their Recommendations
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
