using DotnetBackend.Application.Carts;
using DotnetBackend.Application.Common.Exceptions;
using DotnetBackend.Application.Common.Interfaces;
using DotnetBackend.Domain.Entities;

public class OrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICartRepository _cartRepository;

    private readonly IInventoryRepository _inventoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IOrderRepository orderRepository,
     ICartRepository cartRepository, IInventoryRepository inventoryRepository, IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _cartRepository = cartRepository;
        _inventoryRepository = inventoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Order?> GetOrderByIdAsync(Guid id)
    {
        return await _orderRepository.GetOrderByIdAsync(id);
    }

    public async Task<List<Order>> GetOrdersByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _orderRepository.GetByUserIdAsync(userId, cancellationToken);
    }

    public async Task<Order> AddOrderAsync(Guid userId,
        CancellationToken cancellationToken = default)
    {

        var cart = await _cartRepository.GetByUserIdAsync(userId, cancellationToken);
        if (cart is null)
            throw new NotFoundException("Cart not found.");

        if (cart.Items.Count == 0)
            throw new InvalidOperationException("Cannot create an order from an empty cart.");


        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            // 1. بررسی و رزرو موجودی تمام محصولات
            foreach (var item in cart.Items)
            {
                if (!item.Product.IsActive)
                    throw new InvalidOperationException(
                        $"Product {item.Product.Name} is inactive.");

                var inventory = await _inventoryRepository.GetByProductIdAsync(
                    item.ProductId, cancellationToken);

                if (inventory is null)
                    throw new NotFoundException(
                        $"Inventory for product {item.Product.Name} not found.");

                inventory.ReserveStock(item.Quantity);
            }

            // 2. محاسبه مبلغ سفارش
            var totalPrice = cart.Items.Sum(
                item => item.Product.Price * item.Quantity);

            // 3. ساخت سفارش
            var paymentDeadline = DateTime.UtcNow.AddMinutes(15);

            var order = new Order(userId, totalPrice, paymentDeadline);

            foreach (var item in cart.Items)
            {
                order.AddItem(item.Product, item.Quantity);
            }

            // 4. افزودن سفارش به DbContext
            await _orderRepository.AddAsync(order, cancellationToken);

            // 5. خالی کردن سبد خرید
            cart.Clear();

            // 6. ذخیره تمام تغییرات و تأیید تراکنش
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            return order;
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }




    }

}
