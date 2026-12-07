using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AgriConnect.Shared.Entities;

namespace FarmerApi.Entities;

public class SupplyRequest
{
    [Key]
    public int Id { get; set; }
    [Required]
    public int FarmerId { get; set; }
    [ForeignKey(nameof(FarmerId))]
    public User? Farmer { get; set; }
    [Required]
    [MaxLength(200)]
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    [Required]
    [MaxLength(300)]
    public string DeliveryLocation { get; set; } = string.Empty;
    public DateTime PreferredDate { get; set; }
    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "Pending"; //Pending, Approved, Rejected, Confirmed
    // the officer is in the OfficerApi database, so only the id is stored
    public int? OfficerId { get; set; }
    [MaxLength(20)]
    public string? ComplianceStatus { get; set; } //Compliant, Non-compliant
    [MaxLength(1000)]
    public string? OfficerRemarks { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Order? Order { get; set; }
}
