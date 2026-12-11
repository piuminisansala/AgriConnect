using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplierApi.DTOs;
using SupplierApi.IServices;

namespace SupplierApi.Controllers;

[Route("api/supplier")]
[Authorize(Roles = "Supplier")]
public class SupplierController : BaseApiController
{
    private readonly ISupplierService _service;
    public SupplierController(ISupplierService service)
    {
        _service = service;
    }
    [HttpGet("inventory")]
    public async Task<ActionResult<List<InventoryItemResponseDto>>> GetInventory()
    {
        return Ok(await _service.GetInventoryAsync(GetCurrentUserId()));
    }
    [HttpPost("inventory")]
    public async Task<ActionResult<InventoryItemResponseDto>> AddInventoryItem([FromBody] InventoryItemCreateDto dto)
    {
        return Ok(await _service.AddInventoryItemAsync(dto, GetCurrentUserId()));
    }
    [HttpPut("inventory/{id}")]
    public async Task<ActionResult<InventoryItemResponseDto>> UpdateInventoryItem(int id, [FromBody] InventoryItemCreateDto dto)
    {
        var item = await _service.UpdateInventoryItemAsync(id, dto, GetCurrentUserId());
        if (item == null) return NotFound(new { message = "Inventory item not found or no permission." });
        return Ok(item);
    }
    [HttpDelete("inventory/{id}")]
    public async Task<IActionResult> DeleteInventoryItem(int id)
    {
        bool deleted = await _service.DeleteInventoryItemAsync(id, GetCurrentUserId());
        if (!deleted) return NotFound(new { message = "Inventory item not found, or it was used in a quotation." });
        return NoContent();
    }
 // requests from my region that I haven't quoted yet
    [HttpGet("requests/open")]
    public async Task<ActionResult<List<SupplyRequestResponseDto>>> GetOpenRequests()
    {
        return Ok(await _service.GetOpenRequestsAsync(GetCurrentUserId()));
    }
    [HttpPost("quotations")]
    public async Task<ActionResult<QuotationResponseDto>> CreateQuotation([FromBody] QuotationCreateDto dto)
    {
        var quote = await _service.CreateQuotationAsync(dto, GetCurrentUserId());
        if (quote == null)
        {
            return BadRequest(new { message = "Failed to submit quotation. The request must be pending and in your region, the selected item must have enough stock, the delivery date cannot be in the past, and you can quote it only once." });
        }
        return Ok(quote);
    }
    [HttpGet("quotations")]
    public async Task<ActionResult<List<QuotationResponseDto>>> GetMyQuotations()
    {
        return Ok(await _service.GetMyQuotationsAsync(GetCurrentUserId()));
    }
    [HttpGet("orders")]
    public async Task<ActionResult<List<OrderResponseDto>>> GetMyOrders()
    {
        return Ok(await _service.GetMyOrdersAsync(GetCurrentUserId()));
    }
    [HttpPatch("orders/{id}/delivery")]
    public async Task<ActionResult<OrderResponseDto>> UpdateDeliveryStatus(int id, [FromBody] UpdateDeliveryStatusDto dto)
    {
        var order = await _service.UpdateDeliveryStatusAsync(id, dto, GetCurrentUserId());
        if (order == null) return NotFound(new { message = "Order not found, invalid status, or no permission." });
        return Ok(order);
    }
}
