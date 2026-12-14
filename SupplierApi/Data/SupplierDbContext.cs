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

    // Called by EF Core when the model is being built.
    // Use this to customize how tables, columns, and relationships are created.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Always call the base method first.
        base.OnModelCreating(modelBuilder);

        // Configure the User table
        modelBuilder.Entity<User>(entity =>
        {
            // Username must be unique across all suppliers
            entity.HasIndex(e => e.Username).IsUnique();

            // Email must be unique across all suppliers
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Configure the InventoryItem table and its relationship with User (Supplier)
        modelBuilder.Entity<InventoryItem>(entity =>
        {
            // Each InventoryItem has one Supplier (User)
            entity.HasOne(i => i.Supplier)
                  // A Supplier can have many InventoryItems
                  .WithMany()
                  // The foreign key column is SupplierId
                  .HasForeignKey(i => i.SupplierId)
                  // When deleting a Supplier, prevent deletion if they have items
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure the Quotation table
        // SupplyRequestId is not a foreign key because requests are in the farmer database
        modelBuilder.Entity<Quotation>(entity =>
        {
            // Each Quotation is from one Supplier (User)
            entity.HasOne(q => q.Supplier)
                  // A Supplier can have many Quotations
                  .WithMany()
                  // The foreign key column is SupplierId
                  .HasForeignKey(q => q.SupplierId)
                  // When deleting a Supplier, prevent deletion if they have quotations
                  .OnDelete(DeleteBehavior.Restrict);

            // Each Quotation is for one InventoryItem
            entity.HasOne(q => q.InventoryItem)
                  // An InventoryItem can be used in many Quotations
                  .WithMany()
                  // The foreign key column is InventoryItemId
                  .HasForeignKey(q => q.InventoryItemId)
                  // When deleting an InventoryItem, prevent deletion if it was quoted
                  .OnDelete(DeleteBehavior.Restrict);

            // A supplier can quote a specific request only once
            // (SupplyRequestId + SupplierId combination must be unique)
            entity.HasIndex(q => new { q.SupplyRequestId, q.SupplierId }).IsUnique();
        });

        // Configure the DeliveryOrder table
        // OrderId is not a foreign key because orders are in the farmer database
        modelBuilder.Entity<DeliveryOrder>(entity =>
        {
            // Each DeliveryOrder is for one Quotation
            entity.HasOne(d => d.Quotation)
                  // A Quotation has at most one delivery (not navigated)
                  .WithMany()
                  // The foreign key column is QuotationId
                  .HasForeignKey(d => d.QuotationId)
                  // When deleting a Quotation, prevent deletion if it has a delivery
                  .OnDelete(DeleteBehavior.Restrict);

            // Each DeliveryOrder belongs to one Supplier (User)
            entity.HasOne(d => d.Supplier)
                  // A Supplier can have many DeliveryOrders
                  .WithMany()
                  // The foreign key column is SupplierId
                  .HasForeignKey(d => d.SupplierId)
                  // When deleting a Supplier, prevent deletion if they have deliveries
                  .OnDelete(DeleteBehavior.Restrict);

            // Only one delivery per farmer order
            entity.HasIndex(d => d.OrderId).IsUnique();
        });
    }
}