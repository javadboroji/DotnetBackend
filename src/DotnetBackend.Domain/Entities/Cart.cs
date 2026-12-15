using System;
using System.Collections.Generic;
using System.Text;
namespace DotnetBackend.Domain.Entities;

public class Cart
{
    //id,userId,creatAt,updateAt,items

    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    private readonly List<CartItem> _items = new();

    public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();
    private Cart() { }

    public Cart(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId cannot be empty.");

        UserId = userId;
    }



    public CartItem? AddItem(Guid productId, int quantity)
    {
        var existingItem = _items.FirstOrDefault(i => i.ProductId == productId);
        if (existingItem is not null && existingItem.Product.IsActive)
        {
            existingItem.IncreaseQuantity(quantity);
            UpdatedAt = DateTime.UtcNow;
            return null;
        }

        var cartItem = new CartItem(Id, productId, quantity);
        _items.Add(cartItem);
        UpdatedAt = DateTime.UtcNow;
        return cartItem;
    }
    public bool RemoveItem(Guid productId)
    {
        var item = _items.FirstOrDefault(item => item.ProductId == productId);

        if (item is null)
            return false;

        _items.Remove(item);
        UpdatedAt = DateTime.UtcNow;
        return true;
    }

    public void Clear()
    {
        _items.Clear();
        UpdatedAt = DateTime.UtcNow;
    }

    public bool TryUpdateItemQuantity(Guid productId, int quantity)
    {
        var existingItem = _items.FirstOrDefault(i => i.ProductId == productId);

        if (existingItem is null)
            return false;

        existingItem.ChangeQuantity(quantity);
        UpdatedAt = DateTime.UtcNow;
        return true;
    }

}
