using Microsoft.EntityFrameworkCore;
using SupplierApi.Entities;
using AgriConnect.Shared.Entities;

namespace SupplierApi.Data;

public class SupplierDbContext(DbContextOptions<SupplierDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<InventoryItem> InventoryItems { get; set; }
    public DbSet<Quotation> Quotations { get; set; }
    public DbSet<DeliveryOrder> DeliveryOrders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ConfigureUsers();

        modelBuilder.Entity<InventoryItem>(entity =>
        {
            entity.HasOne(i => i.Supplier)
                  .WithMany()
                  .HasForeignKey(i => i.SupplierId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Quotation>(entity =>
        {
            entity.HasOne(q => q.Supplier)
                  .WithMany()
                  .HasForeignKey(q => q.SupplierId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(q => q.InventoryItem)
                  .WithMany()
                  .HasForeignKey(q => q.InventoryItemId)
                  .OnDelete(DeleteBehavior.Restrict);

            // one quote per supplier per request
            entity.HasIndex(q => new { q.SupplyRequestId, q.SupplierId }).IsUnique();
        });

        modelBuilder.Entity<DeliveryOrder>(entity =>
        {
            entity.HasOne(d => d.Quotation)
                  .WithMany()
                  .HasForeignKey(d => d.QuotationId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Supplier)
                  .WithMany()
                  .HasForeignKey(d => d.SupplierId)
                  .OnDelete(DeleteBehavior.Restrict);

            // one delivery per order
            entity.HasIndex(d => d.OrderId).IsUnique();
        });
    }
}
