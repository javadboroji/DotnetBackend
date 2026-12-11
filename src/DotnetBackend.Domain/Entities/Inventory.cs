namespace DotnetBackend.Domain.Entities;

public class Inventory
{

    //private Inventory() { }

 
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid ProductId { get; private set; }

    public int TotalQuantity { get; private set; }
    public int ReservedQuantity { get; private set; }

    public Product Product { get; private set; } = null!;

    public int AvailableQuantity => TotalQuantity - ReservedQuantity;


    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    public Inventory()
    {
        TotalQuantity = 0;
        ReservedQuantity = 0;
        UpdatedAt = DateTime.UtcNow;
    }

    private static void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity must be greater than zero."
            );
    }
    public void IncreaseStock(int quantity)
    {
        ValidateQuantity(quantity);

        TotalQuantity += quantity;

        UpdatedAt = DateTime.UtcNow;
    }
    public void ReserveStock(int quantity)
    {
        ValidateQuantity(quantity);

        if (AvailableQuantity < quantity)
            throw new InvalidOperationException(
                "Insufficient available stock."
            );

        ReservedQuantity += quantity;

        UpdatedAt = DateTime.UtcNow;
    }
    public void ReleaseReservedStock(int quantity)
    {
        ValidateQuantity(quantity);

        if (ReservedQuantity < quantity)
            throw new InvalidOperationException(
                "Insufficient reserved stock."
            );

        ReservedQuantity -= quantity;

        UpdatedAt = DateTime.UtcNow;
    }


}

