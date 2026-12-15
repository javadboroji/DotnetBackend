using DotnetBackend.Api.Common.Authorization;
using DotnetBackend.Application.Carts;
using DotnetBackend.Application.Carts.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotnetBackend.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/cart")]
public class CartController : ControllerBase
{
    private readonly CartService _cartService;

    public CartController(CartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet]
    public async Task<ActionResult<CartResponseDto>> GetCart(CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId))
            return Unauthorized();

        var cart = await _cartService.GetCartAsync(userId, cancellationToken);
        return Ok(cart);
    }

    [HttpPost("items/{productId:guid}")]
    public async Task<IActionResult> AddItem(
        Guid productId, [FromBody] CartQuantityRequest request, CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId))
            return Unauthorized();

        await _cartService.AddItemToCartAsync(userId, productId, request.Quantity, cancellationToken);
        return NoContent();
    }

    [HttpPut("items/{productId:guid}")]
    public async Task<IActionResult> UpdateItemQuantity(
        Guid productId, [FromBody] CartQuantityRequest request, CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId))
            return Unauthorized();

        await _cartService.UpdateItemQuantityAsync(userId, productId, request.Quantity, cancellationToken);
        return NoContent();
    }

    [HttpDelete("items/{productId:guid}")]
    public async Task<IActionResult> RemoveItem(Guid productId, CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId))
            return Unauthorized();

        await _cartService.RemoveItemFromCartAsync(userId, productId, cancellationToken);
        return NoContent();
    }

    public sealed record CartQuantityRequest(int Quantity);
}
