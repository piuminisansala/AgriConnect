using System.ComponentModel.DataAnnotations;

namespace AdminApi.DTOs;

public class UpdateUserStatusDto
{
    [Required]
    public bool IsActive { get; set; }
}
