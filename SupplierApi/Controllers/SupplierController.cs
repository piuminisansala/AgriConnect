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
}