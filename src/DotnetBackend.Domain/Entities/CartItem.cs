using System;
using System.Collections.Generic;
using System.Text;

namespace DotnetBackend.Domain.Entities;

public class CartItem
{
    //id,orderId,productId,quantity
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid CartId { get; private set; }
    public Cart Cart { get; private set; } = null!;

    public Guid ProductId { get; private set; }
    public Product Product { get; private set; } = null!;
    public int Quantity { get; private set; }
    
    private CartItem() { }

    public CartItem(Guid cartId, Guid productId, int quantity)
    {
        if (cartId == Guid.Empty)
            throw new ArgumentException("CartId cannot be empty.");

        if (productId == Guid.Empty)
            throw new ArgumentException("ProductId cannot be empty.");

        ValidateItemQuantity(quantity);

        CartId = cartId;
        ProductId = productId;
        Quantity = quantity;
    }

    private void ValidateItemQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.");
        }
    }
    public void IncreaseQuantity(int quantity)
    {
        ValidateItemQuantity(quantity);
        Quantity += quantity;
    }

    public void ChangeQuantity(int quantity)
    {
        ValidateItemQuantity(quantity);
        Quantity = quantity;
    }

}
