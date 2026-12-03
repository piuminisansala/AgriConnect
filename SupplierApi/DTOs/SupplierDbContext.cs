using Microsoft.EntityFrameworkCore;
using SupplierApi.Entities;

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