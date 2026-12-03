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

// Id is the Order id from the farmer database
public class OrderResponseDto
{
    public int Id { get; set; }
    public int SupplyRequestId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int FarmerId { get; set; }
    public string FarmerName { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }
    public string DeliveryStatus { get; set; } = string.Empty;
    public DateTime ConfirmedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

// sent by FarmerApi to SupplierApi when the farmer confirms an order
public class DeliveryOrderCreateDto
{
    public int OrderId { get; set; }
    public int SupplyRequestId { get; set; }
    public int QuotationId { get; set; }
    public int SupplierId { get; set; }
    public int FarmerId { get; set; }
    public string FarmerName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime ConfirmedAt { get; set; }
}

// sent by OfficerApi to FarmerApi after the officer verifies a request
public class OfficerDecisionDto
{
    public string Status { get; set; } = string.Empty;
    public int OfficerId { get; set; }
    public string ComplianceStatus { get; set; } = string.Empty;
    public string? Remarks { get; set; }
}

// search filters for the internal endpoints (empty = everything)
public class RequestFilterDto
{
    public string? Status { get; set; }
    public List<int>? Ids { get; set; }
}

public class OrderFilterDto
{
    public List<int>? Ids { get; set; }
}
