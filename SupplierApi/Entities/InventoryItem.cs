using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AgriConnect.Shared.Entities;

namespace SupplierApi.Entities;

public class InventoryItem
{
    public int Id { get; set; }

    public int SupplierId { get; set; }
    public User? Supplier { get; set; }

    [Required, MaxLength(200)]
    public string ItemName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
