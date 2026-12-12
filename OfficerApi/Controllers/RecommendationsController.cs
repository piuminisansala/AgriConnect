using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficerApi.DTOs;
using OfficerApi.IServices;

namespace OfficerApi.Controllers;

// district advice
[ApiController]
[Route("api/[controller]")]
public class RecommendationsController : ControllerBase
{
    private readonly IOfficerService _officerService;

    public RecommendationsController(IOfficerService officerService)
    {
        _officerService = officerService;
    }

    // farmers can read the advice for their own region too
    [HttpGet]
    [Authorize(Roles = "Officer,Farmer")]
    public async Task<ActionResult<List<RecommendationResponseDto>>> GetForMyRegion()
    {
        var region = GetCurrentRegion();
        var recommendations = await _officerService.GetRecommendationsAsync(region);
        return Ok(recommendations);
    }

    [HttpPost]
    [Authorize(Roles = "Officer")]
    public async Task<ActionResult<RecommendationResponseDto>> CreateRecommendation([FromBody] RecommendationCreateDto dto)
    {
        var officerId = GetCurrentUserId();
        var recommendation = await _officerService.CreateRecommendationAsync(dto, officerId);

        if (recommendation == null)
            return BadRequest(new { message = "Your account has no region." });

        return Ok(recommendation);
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
            throw new UnauthorizedAccessException("User ID not found in token.");

        return int.Parse(userIdClaim.Value);
    }

    // the region is saved in the token when the user logs in
    private string GetCurrentRegion()
    {
        var regionClaim = User.FindFirst("region");
        if (regionClaim == null)
            return string.Empty;

        return regionClaim.Value;
    }
}
