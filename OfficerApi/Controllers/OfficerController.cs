using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficerApi.DTOs;
using OfficerApi.IServices;
using AgriConnect.Shared.DTOs;

namespace OfficerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Officer")]
public class OfficerController : ControllerBase
{
    private readonly IOfficerService _officerService;

    public OfficerController(IOfficerService officerService)
    {
        _officerService = officerService;
    }

    [HttpGet("requests")]
    public async Task<ActionResult<List<SupplyRequestResponseDto>>> GetAllRequests()
    {
        var officerId = GetCurrentUserId();
        var requests = await _officerService.GetAllRequestsAsync(officerId);
        return Ok(requests);
    }

    [HttpGet("requests/pending")]
    public async Task<ActionResult<List<SupplyRequestResponseDto>>> GetPendingRequests()
    {
        var officerId = GetCurrentUserId();
        var requests = await _officerService.GetPendingRequestsAsync(officerId);
        return Ok(requests);
    }

    [HttpGet("requests/reviewed")]
    public async Task<ActionResult<List<SupplyRequestResponseDto>>> GetReviewedRequests()
    {
        var officerId = GetCurrentUserId();
        var requests = await _officerService.GetReviewedRequestsAsync(officerId);
        return Ok(requests);
    }

    [HttpPost("requests/{id}/verify")]
    public async Task<ActionResult<SupplyRequestResponseDto>> VerifyRequest(int id, [FromBody] VerifyRequestDto dto)
    {
        var officerId = GetCurrentUserId();
        var request = await _officerService.VerifyRequestAsync(id, dto, officerId);

        if (request == null)
            return BadRequest(new { message = "Failed to verify request. It must be pending and in your region, the status must be Approved or Rejected, and an approval needs a compliant request and at least one chosen quotation." });

        return Ok(request);
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
            throw new UnauthorizedAccessException("User ID not found in token.");

        return int.Parse(userIdClaim.Value);
    }
}
