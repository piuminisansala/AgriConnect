using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AdminApi.DTOs;
using AdminApi.IServices;
using AgriConnect.Shared.DTOs;

namespace AdminApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("users")]
    public async Task<ActionResult<List<UserResponseDto>>> GetAllUsers()
    {
        var users = await _adminService.GetAllUsersAsync();
        return Ok(users);
    }

    [HttpPost("users")]
    public async Task<ActionResult<UserResponseDto>> CreateUser([FromBody] CreateUserDto dto)
    {
        var user = await _adminService.CreateUserAsync(dto);

        if (user == null)
            return BadRequest(new { message = "Failed to create user. Check the role, and the username or email may already exist." });

        return Ok(user);
    }

    // need the role because ids repeat in each database
    [HttpPatch("users/{role}/{id}/status")]
    public async Task<ActionResult<UserResponseDto>> UpdateUserStatus(string role, int id, [FromBody] UpdateUserStatusDto dto)
    {
        var adminId = GetCurrentUserId();
        var user = await _adminService.UpdateUserStatusAsync(role, id, dto, adminId);

        if (user == null)
            return BadRequest(new { message = "Failed to update user. The user was not found or it is your own account." });

        return Ok(user);
    }

    [HttpGet("orders")]
    public async Task<ActionResult<List<OrderResponseDto>>> GetAllOrders()
    {
        var orders = await _adminService.GetAllOrdersAsync();
        return Ok(orders);
    }

    [HttpGet("requests")]
    public async Task<ActionResult<List<SupplyRequestResponseDto>>> GetAllRequests()
    {
        var requests = await _adminService.GetAllRequestsAsync();
        return Ok(requests);
    }

    [HttpGet("analytics")]
    public async Task<ActionResult<AnalyticsDto>> GetAnalytics()
    {
        var analytics = await _adminService.GetAnalyticsAsync();
        return Ok(analytics);
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
            throw new UnauthorizedAccessException("User ID not found in token.");

        return int.Parse(userIdClaim.Value);
    }
}
