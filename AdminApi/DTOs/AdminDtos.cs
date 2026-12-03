using System.ComponentModel.DataAnnotations;

namespace AdminApi.DTOs;

public class CreateUserDto : RegisterDto
{
    [Required, RegularExpression("^(Farmer|Supplier|Officer|Admin)$")]
    public string Role { get; set; } = string.Empty;
}

public class AnalyticsDto
{
    public int TotalUsers { get; set; }
    public int Farmers { get; set; }
    public int Suppliers { get; set; }
    public int Officers { get; set; }
    public int Admins { get; set; }
    public int TotalSupplyRequests { get; set; }
    public int PendingRequests { get; set; }
    public int ApprovedRequests { get; set; }
    public int RejectedRequests { get; set; }
    public int TotalQuotations { get; set; }
    public int TotalOrders { get; set; }
    public int DeliveredOrders { get; set; }
    public decimal TotalOrderValue { get; set; }
    public int AvailableCropListings { get; set; }
}
