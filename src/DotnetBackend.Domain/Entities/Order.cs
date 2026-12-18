namespace DotnetBackend.Domain.Entities;

public class Order
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid UserId { get; private set; }
    public decimal TotalPrice { get; private set; }
    public decimal? Discount { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.PendingPayment;
    public DateTime PaymentDeadline { get; private set; }
    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public void AddItem(Product product, int quantity)
    {
        _items.Add(new OrderItem(Id, product.Id, product.Name, product.Price, quantity));
    }

    private Order() { }

    public Order(Guid userId, decimal totalPrice, DateTime paymentDeadline, decimal? discount = null)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId cannot be empty.", nameof(userId));

        ArgumentOutOfRangeException.ThrowIfNegative(totalPrice);

        if (discount is < 0)
            throw new ArgumentOutOfRangeException(nameof(discount), "Discount cannot be negative.");

        if (paymentDeadline.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Payment deadline must be in UTC.", nameof(paymentDeadline));

        UserId = userId;
        TotalPrice = totalPrice;
        Discount = discount;
        PaymentDeadline = paymentDeadline;
    }
}

public enum OrderStatus
{
    PendingPayment,
    Paid,
    Processing,
    Shipped,
    Delivered,
    Cancelled,
    Expired
}
