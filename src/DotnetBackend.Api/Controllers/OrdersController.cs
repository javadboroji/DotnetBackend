using System.Security.Claims;
using DotnetBackend.Api.Common.Responses;
using DotnetBackend.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotnetBackend.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/orders")]
public class OrdersController(OrderService orderService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var order = await orderService.AddOrderAsync(userId, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, ApiResponse<Order>.Ok(order));
    }

    [HttpGet]
    public async Task<IActionResult> GetMyOrders(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var orders = await orderService.GetOrdersByUserIdAsync(userId, cancellationToken);
        return Ok(ApiResponse<List<Order>>.Ok(orders));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var order = await orderService.GetOrderByIdAsync(id);
        if (order is null || order.UserId != userId)
            return NotFound(ApiResponse<Order>.Fail("Order not found."));

        return Ok(ApiResponse<Order>.Ok(order));
    }

    private bool TryGetUserId(out Guid userId) =>
        Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId)
        && userId != Guid.Empty;
}
