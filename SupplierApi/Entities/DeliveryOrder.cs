using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AgriConnect.Shared.Entities;

namespace SupplierApi.Entities;

// OrderId = Order.Id in the farmer db
public class DeliveryOrder
{
    [Key]
    public int Id { get; set; }
    [Required]
    public int OrderId { get; set; }
    [Required]
    public int SupplyRequestId { get; set; }
    [Required]
    public int FarmerId { get; set; }
    // copied here so we don't have to call FarmerApi
    [Required]
    [MaxLength(50)]
    public string FarmerName { get; set; } = string.Empty;
    [Required]
    [MaxLength(200)]
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPrice { get; set; }
    [Required]
    public int QuotationId { get; set; }
    [ForeignKey(nameof(QuotationId))]
    public Quotation? Quotation { get; set; }
    [Required]
    public int SupplierId { get; set; }
    [ForeignKey(nameof(SupplierId))]
    public User? Supplier { get; set; }
    [Required]
    [MaxLength(20)]
    public string DeliveryStatus {get; set;} = "Confirmed"; //Confirmed, Dispatched, Delivered
    public DateTime ConfirmedAt {get; set;} = DateTime.UtcNow;
    public DateTime UpdatedAt {get; set;} = DateTime.UtcNow;
}