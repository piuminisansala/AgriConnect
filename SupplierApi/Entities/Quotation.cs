using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AgriConnect.Shared.Entities;

namespace SupplierApi.Entities;

public class Quotation
{
    public int Id { get; set; }

    public int SupplyRequestId { get; set; }   // request is in the farmer db

    public int InventoryItemId { get; set; }
    public InventoryItem? InventoryItem { get; set; }

    public int SupplierId { get; set; }
    public User? Supplier { get; set; }

    // item name at the time of quoting
    [Required, MaxLength(200)]
    public string ItemName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    public int StockQuantity { get; set; }
    public DateTime EstimatedDeliveryDate { get; set; }

    [Required, MaxLength(20)]
    public string Status { get; set; } = "Submitted"; //Submitted, Approved, Rejected, Selected

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}