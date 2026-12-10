using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FarmerApi.DTOs;
using FarmerApi.IServices;
using AgriConnect.Shared.DTOs;

namespace FarmerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Farmer")]
public class FarmerController : ControllerBase
{
    private readonly IFarmerService _farmerService;

    public FarmerController(IFarmerService farmerService)
    {
        _farmerService = farmerService;
    }

    [HttpPost("requests")]
    public async Task<ActionResult<SupplyRequestResponseDto>> CreateSupplyRequest([FromBody] SupplyRequestCreateDto dto)
    {
        var farmerId = GetCurrentUserId();
        var request = await _farmerService.CreateSupplyRequestAsync(dto, farmerId);

        if (request == null)
            return BadRequest(new { message = "The preferred date cannot be in the past." });

        return CreatedAtAction(nameof(GetSupplyRequestById), new { id = request.Id }, request);
    }

    [HttpGet("requests")]
    public async Task<ActionResult<List<SupplyRequestResponseDto>>> GetMySupplyRequests()
    {
        var farmerId = GetCurrentUserId();
        var requests = await _farmerService.GetMySupplyRequestsAsync(farmerId);
        return Ok(requests);
    }

    [HttpGet("requests/{id}")]
    public async Task<ActionResult<SupplyRequestResponseDto>> GetSupplyRequestById(int id)
    {
        var farmerId = GetCurrentUserId();
        var request = await _farmerService.GetSupplyRequestByIdAsync(id, farmerId);

        if (request == null)
            return NotFound(new { message = "Supply request not found." });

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
