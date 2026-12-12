using Microsoft.AspNetCore.Mvc;
using AgriConnect.Shared.DTOs;
using AgriConnect.Shared.IServices;

namespace OfficerApi.Controllers;

// Only for AdminApi (user account management), not the website.
// It must send the shared service key in the X-Service-Key header.
[ApiController]
[Route("api/[controller]")]
public class InternalController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IConfiguration _config;

    public InternalController(IAuthService authService, IConfiguration config)
    {
        _authService = authService;
        _config = config;
    }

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
