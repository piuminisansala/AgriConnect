using Microsoft.AspNetCore.Mvc;
using FarmerApi.IServices;
using AgriConnect.Shared.DTOs;

namespace FarmerApi.Controllers;

// Only for the other services (SupplierApi, OfficerApi, AdminApi), not the website.
// They must send the shared service key in the X-Service-Key header.
[ApiController]
[Route("api/[controller]")]
public class InternalController : ControllerBase
{
    private readonly IFarmerService _farmerService;
    private readonly IConfiguration _config;

    public InternalController(IFarmerService farmerService, IConfiguration config)
    {
        _farmerService = farmerService;
        _config = config;
    }

    [HttpGet("requests/{id}")]
    public async Task<ActionResult<SupplyRequestResponseDto>> GetSupplyRequest(int id)
    {
        if (!IsValidServiceKey())
            return Unauthorized(new { message = "Invalid service key." });

        var request = await _farmerService.GetSupplyRequestAsync(id);

        if (request == null)
            return NotFound(new { message = "Supply request not found." });

        return Ok(request);
    }

    [HttpPost("requests/search")]
    public async Task<ActionResult<List<SupplyRequestResponseDto>>> SearchSupplyRequests([FromBody] RequestFilterDto filter)
    {
        if (!IsValidServiceKey())
            return Unauthorized(new { message = "Invalid service key." });

        var requests = await _farmerService.SearchSupplyRequestsAsync(filter);
        return Ok(requests);
    }

    [HttpPost("requests/{id}/decision")]
    public async Task<IActionResult> ApplyOfficerDecision(int id, [FromBody] OfficerDecisionDto dto)
    {
        if (!IsValidServiceKey())
            return Unauthorized(new { message = "Invalid service key." });

        var success = await _farmerService.ApplyOfficerDecisionAsync(id, dto);

        if (!success)
            return BadRequest(new { message = "Request not found or already reviewed." });

        return Ok(success);
    }

    // only our own services know this key (ServiceKey in appsettings.json)
    private bool IsValidServiceKey()
    {
        var key = Request.Headers["X-Service-Key"].ToString();
        return key == _config["ServiceKey"];
    }
}
