using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AgriConnect.Shared.Entities;

namespace OfficerApi.Entities;

public class Recommendation
{
    [Key]
    public int Id { get; set; }
    [Required]
    public int OfficerId { get; set; }
    [ForeignKey(nameof(OfficerId))]
    public User? Officer { get; set; }
    [Required]
    [MaxLength(100)]
    public string Region { get; set; } = string.Empty;
    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;
    [Required]
    [MaxLength(1000)]
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
