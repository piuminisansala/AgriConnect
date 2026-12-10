using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AgriConnect.Shared.Entities;

namespace OfficerApi.Entities;

public class Verification
{
    [Key]
    public int Id { get; set; }
    // the request is in the FarmerApi database, so only the id is stored
    [Required]
    public int SupplyRequestId { get; set; }
    [Required]
    public int OfficerId { get; set; }
    [ForeignKey(nameof(OfficerId))]
    public User? Officer { get; set; }
    [Required]
    [MaxLength(20)]
    public string Decision { get; set; } = string.Empty; //Approved, Rejected
    [Required]
    [MaxLength(20)]
    public string ComplianceStatus { get; set; } = string.Empty; //Compliant, Non-compliant
    [MaxLength(1000)]
    public string? Remarks { get; set; }
    public DateTime ReviewedAt { get; set; } = DateTime.UtcNow;
}
