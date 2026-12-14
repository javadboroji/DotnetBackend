using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;
using DotnetBackend.Application.Carts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotnetBackend.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/cart")]
public class CartController : ControllerBase
{
    private static readonly JsonSerializerOptions CartJsonOptions = new(JsonSerializerDefaults.Web)
    {
        ReferenceHandler = ReferenceHandler.IgnoreCycles
    };

    private readonly CartService _cartService;

    public CartController(CartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet]
    public async Task<IActionResult> GetCart(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var cart = await _cartService.GetCartAsync(userId, cancellationToken);
        return new JsonResult(cart, CartJsonOptions);
    }

    [HttpPost("items/{productId:guid}")]
    public async Task<IActionResult> AddItem(
        Guid productId, [FromBody] CartQuantityRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        await _cartService.AddItemToCartAsync(userId, productId, request.Quantity, cancellationToken);
        return NoContent();
    }

    [HttpPut("items/{productId:guid}")]
    public async Task<IActionResult> UpdateItemQuantity(
        Guid productId, [FromBody] CartQuantityRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        await _cartService.UpdateItemQuantityAsync(userId, productId, request.Quantity, cancellationToken);
        return NoContent();
    }

    [HttpDelete("items/{productId:guid}")]
    public async Task<IActionResult> RemoveItem(Guid productId, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        await _cartService.RemoveItemFromCartAsync(userId, productId, cancellationToken);
        return NoContent();
    }

    private bool TryGetUserId(out Guid userId)
    {
        return Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId)
            && userId != Guid.Empty;
    }

    public sealed record CartQuantityRequest(int Quantity);
}
