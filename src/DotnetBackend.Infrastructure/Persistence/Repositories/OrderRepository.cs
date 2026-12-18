using DotnetBackend.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DotnetBackend.Infrastructure.Persistence.Repositories;

public class OrderRepository(AppDbContext context) : IOrderRepository
{
    public Task AddAsync(Order order,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(order);
        cancellationToken.ThrowIfCancellationRequested();

        context.Orders.Add(order);

        return Task.CompletedTask;
    }

    public Task<Order?> GetOrderByIdAsync(Guid id) =>
        context.Orders.Include(order => order.Items)
            .SingleOrDefaultAsync(order => order.Id == id);

    public Task UpdateOrderAsync(Order order, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        context.Orders.Update(order);

        return Task.CompletedTask;
    }


    public Task<List<Order>> GetByUserIdAsync(
    Guid userId,
    CancellationToken cancellationToken = default) =>
    context.Orders
        .AsNoTracking()
        .Include(order => order.Items)
        .Where(order => order.UserId == userId)
        .ToListAsync(cancellationToken);
}
