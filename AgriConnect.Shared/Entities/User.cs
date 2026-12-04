using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Shared.Entities;

// Every API has its own Users table in its own database, but the columns are the same,
// so the class is written once here.
public class User
{
    [Key]
    public int Id { get; set; }
    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;
    [Required]
    [EmailAddress]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    [Required]
    [MaxLength(20)]
    public string Role { get; set; } = string.Empty; //Farmer, Supplier, Officer, Admin
    [MaxLength(100)]
    public string? Region { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
