using Microsoft.AspNetCore.Mvc;
using SupplierApi.IServices;
using AgriConnect.Shared.DTOs;
using AgriConnect.Shared.IServices;

namespace SupplierApi.Controllers;

// Only for the other services (FarmerApi, OfficerApi, AdminApi), not the website.
// They must send the shared service key in the X-Service-Key header.
[ApiController]
[Route("api/[controller]")]
public class InternalController : ControllerBase
{
    private readonly ISupplierService _supplierService;
    private readonly IAuthService _authService;
    private readonly IConfiguration _config;

    public InternalController(ISupplierService supplierService, IAuthService authService, IConfiguration config)
    {
        _supplierService = supplierService;
        _authService = authService;
        _config = config;
    }

    [HttpPost("quotations/search")]
    public async Task<ActionResult<List<QuotationResponseDto>>> SearchQuotations([FromBody] List<int> requestIds)
    {
        if (!IsValidServiceKey())
            return Unauthorized(new { message = "Invalid service key." });

        var quotations = await _supplierService.GetQuotationsForRequestsAsync(requestIds);
        return Ok(quotations);
    }

    [HttpPost("requests/{id}/review-quotations")]
    public async Task<IActionResult> ReviewQuotations(int id, [FromBody] List<int> approvedIds)
    {
        if (!IsValidServiceKey())
            return Unauthorized(new { message = "Invalid service key." });

        var success = await _supplierService.ReviewQuotationsAsync(id, approvedIds);
        return Ok(success);
    }

    [HttpPost("orders")]
    public async Task<ActionResult<OrderResponseDto>> RegisterConfirmedOrder([FromBody] DeliveryOrderCreateDto dto)
    {
        if (!IsValidServiceKey())
            return Unauthorized(new { message = "Invalid service key." });

        var order = await _supplierService.RegisterConfirmedOrderAsync(dto);

        if (order == null)
            return BadRequest(new { message = "Not enough stock, or the order is already being delivered." });

        return Ok(order);
    }

    [HttpPost("orders/search")]
    public async Task<ActionResult<List<OrderResponseDto>>> SearchDeliveryOrders([FromBody] OrderFilterDto filter)
    {
        if (!IsValidServiceKey())
            return Unauthorized(new { message = "Invalid service key." });

        var orders = await _supplierService.SearchDeliveryOrdersAsync(filter);
        return Ok(orders);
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