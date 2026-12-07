using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AgriConnect.Shared.Entities;

namespace FarmerApi.Entities;

public class Order
{
    [Key]
    public int Id { get; set; }
    [Required]
    public int SupplyRequestId { get; set; }
    [ForeignKey(nameof(SupplyRequestId))]
    public SupplyRequest? SupplyRequest { get; set; }
    [Required]
    public int FarmerId { get; set; }
    [ForeignKey(nameof(FarmerId))]
    public User? Farmer { get; set; }
    // the quotation and supplier are in the SupplierApi database, so only the ids are stored
    [Required]
    public int QuotationId { get; set; }
    [Required]
    public int SupplierId { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPrice { get; set; }
    public DateTime ConfirmedAt { get; set; } = DateTime.UtcNow;
}
