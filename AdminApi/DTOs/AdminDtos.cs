using System.ComponentModel.DataAnnotations;

namespace AdminApi.DTOs;

public class CreateUserDto
{
    [Required]
    [MinLength(3)]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;
    [Required]
    [EmailAddress]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;
    [Required]
    [MinLength(8)]
    [MaxLength(100)]
    public string Password { get; set; } = string.Empty;
    [MaxLength(100)]
    public string? Region { get; set; }
    [Required]
    public string Role { get; set; } = string.Empty; //Farmer, Supplier, Officer, Admin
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

// crop listings come from FarmerApi's public marketplace (only the fields the admin needs)
public class CropListingResponseDto
{
    public int Id { get; set; }
    public string CropName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
