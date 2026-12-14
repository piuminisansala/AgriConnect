using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplierApi.DTOs;
using SupplierApi.IServices;
using AgriConnect.Shared.DTOs;

namespace SupplierApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Supplier")]
public class SupplierController : ControllerBase
{
    private readonly ISupplierService _supplierService;

    public SupplierController(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    [HttpGet("inventory")]
    public async Task<ActionResult<List<InventoryItemResponseDto>>> GetInventory()
    {
        var supplierId = GetCurrentUserId();
        var items = await _supplierService.GetInventoryAsync(supplierId);
        return Ok(items);
    }

    [HttpPost("inventory")]
    public async Task<ActionResult<InventoryItemResponseDto>> AddInventoryItem([FromBody] InventoryItemCreateDto dto)
    {
        var supplierId = GetCurrentUserId();
        var item = await _supplierService.AddInventoryItemAsync(dto, supplierId);
        return Ok(item);
    }

    [HttpPut("inventory/{id}")]
    public async Task<ActionResult<InventoryItemResponseDto>> UpdateInventoryItem(int id, [FromBody] InventoryItemCreateDto dto)
    {
        var supplierId = GetCurrentUserId();
        var item = await _supplierService.UpdateInventoryItemAsync(id, dto, supplierId);

        if (item == null)
            return NotFound(new { message = "Inventory item not found or no permission." });

        return Ok(item);
    }

    [HttpDelete("inventory/{id}")]
    public async Task<IActionResult> DeleteInventoryItem(int id)
    {
        var supplierId = GetCurrentUserId();
        var success = await _supplierService.DeleteInventoryItemAsync(id, supplierId);

        if (!success)
            return NotFound(new { message = "Inventory item not found, or it was used in a quotation." });

        return NoContent();
    }

    // requests from my region that I haven't quoted yet
    [HttpGet("requests/open")]
    public async Task<ActionResult<List<SupplyRequestResponseDto>>> GetOpenRequests()
    {
        var supplierId = GetCurrentUserId();
        var requests = await _supplierService.GetOpenRequestsAsync(supplierId);
        return Ok(requests);
    }

    [HttpPost("quotations")]
    public async Task<ActionResult<QuotationResponseDto>> CreateQuotation([FromBody] QuotationCreateDto dto)
    {
        var supplierId = GetCurrentUserId();
        var quotation = await _supplierService.CreateQuotationAsync(dto, supplierId);

        if (quotation == null)
            return BadRequest(new { message = "Failed to submit quotation. The request must be pending and in your region, the selected item must have enough stock, the delivery date cannot be in the past, and you can quote it only once." });

        return Ok(quotation);
    }

    [HttpGet("quotations")]
    public async Task<ActionResult<List<QuotationResponseDto>>> GetMyQuotations()
    {
        var supplierId = GetCurrentUserId();
        var quotations = await _supplierService.GetMyQuotationsAsync(supplierId);
        return Ok(quotations);
    }

    [HttpGet("orders")]
    public async Task<ActionResult<List<OrderResponseDto>>> GetMyOrders()
    {
        var supplierId = GetCurrentUserId();
        var orders = await _supplierService.GetMyOrdersAsync(supplierId);
        return Ok(orders);
    }

    [HttpPatch("orders/{id}/delivery")]
    public async Task<ActionResult<OrderResponseDto>> UpdateDeliveryStatus(int id, [FromBody] UpdateDeliveryStatusDto dto)
    {
        var supplierId = GetCurrentUserId();
        var order = await _supplierService.UpdateDeliveryStatusAsync(id, dto, supplierId);

        if (order == null)
            return NotFound(new { message = "Order not found, invalid status, or no permission." });

        return Ok(order);
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
            throw new UnauthorizedAccessException("User ID not found in token.");

        return int.Parse(userIdClaim.Value);
    }
}