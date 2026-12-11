using System;
using System.Collections.Generic;
using System.Text;

namespace DotnetBackend.Domain.Entities;

public class Cart
{
 //id,userId,creatAt,updateAt,items

    public Guid Id { get; private set; }= Guid.NewGuid();

    public Guid UserId { get; private set; }

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    private readonly List<CartItem> _items = new();

    private Cart() { }

    public Cart(Guid userId)
    {
        UserId = userId;
    }
}