using DotnetBackend.Domain.Entities;

namespace DotnetBackend.Application.Carts;

public interface ICartRepository
{
    Task<Cart?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    void Add(Cart cart);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
