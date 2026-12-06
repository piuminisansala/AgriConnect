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
