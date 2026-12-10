using System.ComponentModel.DataAnnotations;

namespace OfficerApi.DTOs;

public class VerifyRequestDto
{
    [Required]
    public string Status { get; set; } = string.Empty; //Approved, Rejected
    [Required]
    public string ComplianceStatus { get; set; } = string.Empty; //Compliant, Non-compliant
    [Required(ErrorMessage = "Please enter the reason for your decision.")]
    [MaxLength(1000)]
    public string Remarks { get; set; } = string.Empty;
    // the farmer can only pick from these
    public List<int> ApprovedQuotationIds { get; set; } = new List<int>();
}

public class RecommendationCreateDto
{
    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;
    [Required]
    [MaxLength(1000)]
    public string Content { get; set; } = string.Empty;
}

public class RecommendationResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string OfficerName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
