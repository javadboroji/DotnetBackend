using DotnetBackend.Application.Carts.Dtos;
using DotnetBackend.Application.Common.Exceptions;
using DotnetBackend.Application.Common.Interfaces;
using DotnetBackend.Application.Products;
using DotnetBackend.Domain.Entities;

namespace DotnetBackend.Application.Carts;

public class CartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductsRepository _productsRepository;

    private readonly IUnitOfWork _unitOfWork;

    public CartService(ICartRepository cartRepository, IProductsRepository productsRepository, IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _cartRepository = cartRepository;
        _productsRepository = productsRepository;
    }

    public async Task AddItemToCartAsync(
        Guid userId,
        Guid productId,
        int quantity,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        cancellationToken.ThrowIfCancellationRequested();

        if (await _productsRepository.GetByIdAsync(productId) is null)
            throw new NotFoundException("Product not found.");

        var cart = await _cartRepository.GetByUserIdAsync(userId, cancellationToken);
        if (cart is null)
        {
            cart = new Cart(userId);
            cart.AddItem(productId, quantity);
            _cartRepository.Add(cart);
        }
        else
        {
            var newItem = cart.AddItem(productId, quantity);
            if (newItem is not null)
                _cartRepository.AddItem(newItem);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
    public async Task RemoveItemFromCartAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var cart = await _cartRepository.GetByUserIdAsync(userId, cancellationToken);
        if (cart is null)
            throw new NotFoundException("Cart not found.");
        if (!cart.RemoveItem(productId))
            throw new NotFoundException("Item not found in cart.");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

    }
    public async Task UpdateItemQuantityAsync(Guid userId, Guid productId, int quantity, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var cart = await _cartRepository.GetByUserIdAsync(userId, cancellationToken);
        if (cart is null)
            throw new NotFoundException("Cart not found.");

        if (!cart.TryUpdateItemQuantity(productId, quantity))
            throw new NotFoundException("Item not found in cart.");

        await _unitOfWork.SaveChangesAsync(cancellationToken);

    }

    public async Task<CartResponseDto> GetCartAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var cart = await _cartRepository.GetByUserIdAsync(userId, cancellationToken);
        if (cart is null)
            throw new NotFoundException("Cart not found.");

        var items = cart.Items.Select(item => new CartItemResponseDto(
            item.Id,
            item.ProductId,
            item.Product.Name,
            item.Quantity,
            item.Product.Price,
            item.Product.IsActive)).ToArray();

        return new CartResponseDto(cart.Id, cart.UserId, cart.CreatedAt, cart.UpdatedAt, items);
    }
}
