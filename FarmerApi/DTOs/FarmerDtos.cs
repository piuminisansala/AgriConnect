using System.ComponentModel.DataAnnotations;

namespace FarmerApi.DTOs;

public class SupplyRequestCreateDto
{
    [Required]
    [MaxLength(200)]
    public string ItemName { get; set; } = string.Empty;
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
    [Required]
    [MaxLength(300)]
    public string DeliveryLocation { get; set; } = string.Empty;
    [Required]
    public DateTime PreferredDate { get; set; }
}

public class ConfirmOrderDto
{
    public int QuotationId { get; set; }
}

public class CropListingCreateDto
{
    [Required]
    [MaxLength(200)]
    public string CropName { get; set; } = string.Empty;
    [Range(1, int.MaxValue)]
    public int QuantityKg { get; set; }
    [Range(0.01, double.MaxValue)]
    public decimal PricePerKg { get; set; }
    [Required]
    [MaxLength(300)]
    public string Location { get; set; } = string.Empty;
    [Required]
    [Phone]
    [MaxLength(20)]
    public string ContactPhone { get; set; } = string.Empty;
    [MaxLength(1000)]
    public string? Description { get; set; }
}

public class CropListingResponseDto
{
    public int Id { get; set; }
    public int FarmerId { get; set; }
    public string FarmerName { get; set; } = string.Empty;
    public string? FarmerRegion { get; set; }
    public string CropName { get; set; } = string.Empty;
    public int QuantityKg { get; set; }
    public decimal PricePerKg { get; set; }
    public string Location { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
