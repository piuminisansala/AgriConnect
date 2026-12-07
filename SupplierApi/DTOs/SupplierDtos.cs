using System.ComponentModel.DataAnnotations;
namespace SupplierApi.DTOs;

public class InventoryItemCreateDto
{
    [Required]
    [MaxLength(200)]
    public string ItemName { get; set; } = string.Empty;
    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }
    [Range(0.01, double.MaxValue)]
    public decimal UnitPrice { get; set; }
}

public class InventoryItemResponseDto
{
    public int Id { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public DateTime UpdatedAt {get; set;}
}

public class QuotationCreateDto
{
    [Range(1, int.MaxValue)]
    public int SupplyRequestId { get; set; }
    [Range(0.01, double.MaxValue)]
    public decimal UnitPrice { get; set; }
    [Range(1, int.MaxValue)]
    public int InventoryItemId { get; set; }
    [Required]
    public DateTime EstimatedDeliveryDate { get; set; }
}

public class UpdateDeliveryStatusDto
{
    [Required]
    [RegularExpression("^(Dispatched|Delivered)$")]
    public string Status { get; set; } = string.Empty;
}
