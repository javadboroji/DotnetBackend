namespace DotnetBackend.Domain.Entities;

public class Order
{
    public int Id { get; private set; }
    public Guid UserId { get; private set; }
    public decimal TotalPrice { get; private set; }
    public decimal? Discount { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.PendingPayment;
    public DateTime PaymentDeadline { get; private set; }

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
