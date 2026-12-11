using DotnetBackend.Application.Inventory.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DotnetBackend.Application.Inventory;

namespace DotnetBackend.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{

    private readonly InventoryService _inventoryService;

    public InventoryController(InventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpPost("{productId:guid}/increase-stock")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> IncreaseStock(
         [FromRoute] Guid productId,
         [FromBody] InventoryIncreaseRequest request
     )
    {
        await _inventoryService.IncreaseStockAsync(productId, request.Quantity);
        return NoContent();

    }


}

