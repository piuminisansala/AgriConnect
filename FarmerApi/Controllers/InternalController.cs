using Microsoft.AspNetCore.Mvc;
using FarmerApi.IServices;
using AgriConnect.Shared.DTOs;
using AgriConnect.Shared.IServices;

namespace FarmerApi.Controllers;

// Only for the other services (SupplierApi, OfficerApi, AdminApi), not the website.
// They must send the shared service key in the X-Service-Key header.
[ApiController]
[Route("api/[controller]")]
public class InternalController : ControllerBase
{
    private readonly IFarmerService _farmerService;
    private readonly IAuthService _authService;
    private readonly IConfiguration _config;

    public InternalController(IFarmerService farmerService, IAuthService authService, IConfiguration config)
    {
        _farmerService = farmerService;
        _authService = authService;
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

    // ---------- user accounts (used by AdminApi) ----------

    [HttpGet("users")]
    public async Task<ActionResult<List<UserResponseDto>>> GetAllUsers()
    {
        if (!IsValidServiceKey())
            return Unauthorized(new { message = "Invalid service key." });

        var users = await _authService.GetAllUsersAsync();
        return Ok(users);
    }

    [HttpPost("users")]
    public async Task<ActionResult<UserResponseDto>> CreateUser([FromBody] RegisterDto dto)
    {
        if (!IsValidServiceKey())
            return Unauthorized(new { message = "Invalid service key." });

        var user = await _authService.CreateUserAsync(dto);

        if (user == null)
            return BadRequest(new { message = "Username or email already exists." });

        return Ok(user);
    }

    [HttpPatch("users/{id}/status")]
    public async Task<ActionResult<UserResponseDto>> UpdateUserStatus(int id, [FromBody] UpdateUserStatusDto dto)
    {
        if (!IsValidServiceKey())
            return Unauthorized(new { message = "Invalid service key." });

        var user = await _authService.UpdateUserStatusAsync(id, dto);

        if (user == null)
            return NotFound(new { message = "User not found." });

        return Ok(user);
    }

    // only our own services know this key (ServiceKey in appsettings.json)
    private bool IsValidServiceKey()
    {
        var key = Request.Headers["X-Service-Key"].ToString();
        return key == _config["ServiceKey"];
    }
}
