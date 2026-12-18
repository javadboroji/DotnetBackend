using DotnetBackend.Domain.Entities;

public interface IOrderRepository
{
    Task<Order?> GetOrderByIdAsync(Guid id);

    Task<List<Order>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    Task AddAsync(
       Order order,
       CancellationToken cancellationToken = default);

    Task UpdateOrderAsync(Order order,
        CancellationToken cancellationToken = default
    );

}
