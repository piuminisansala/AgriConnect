using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AgriConnect.Shared.Entities;

namespace FarmerApi.Entities;

public class CropListing
{
    [Key]
    public int Id { get; set; }
    [Required]
    public int FarmerId { get; set; }
    [ForeignKey(nameof(FarmerId))]
    public User? Farmer { get; set; }
    [Required]
    [MaxLength(200)]
    public string CropName { get; set; } = string.Empty;
    public int QuantityKg { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal PricePerKg { get; set; }
    [Required]
    [MaxLength(300)]
    public string Location { get; set; } = string.Empty;
    [Required]
    [MaxLength(20)]
    public string ContactPhone { get; set; } = string.Empty;
    [MaxLength(1000)]
    public string? Description { get; set; }
    // e.g. /images/crops/red-rice.jpg (the file is in wwwroot)
    [MaxLength(300)]
    public string? ImageUrl { get; set; }
    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "Available"; //Available, Sold
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
