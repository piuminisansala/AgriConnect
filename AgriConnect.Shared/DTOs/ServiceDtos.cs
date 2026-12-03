namespace AgriConnect.Shared.DTOs;

// DTOs that travel between the services, so every API uses the same classes.

public class SupplyRequestResponseDto
{
    public int Id { get; set; }
    public int FarmerId { get; set; }
    public string FarmerName { get; set; } = string.Empty;
    public string? FarmerRegion { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string DeliveryLocation { get; set; } = string.Empty;
    public DateTime PreferredDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ComplianceStatus { get; set; }
    public string? OfficerRemarks { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<QuotationResponseDto>? Quotations { get; set; }
}

public class QuotationResponseDto
{
    public int Id { get; set; }
    public int SupplyRequestId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int StockQuantity { get; set; }
    public DateTime EstimatedDeliveryDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
