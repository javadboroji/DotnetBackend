using DotnetBackend.Domain.Entities;


public interface IInventoryRepository
{
    Task<Inventory?> GetByProductIdAsync(
        Guid productId,
        CancellationToken cancellationToken = default);
}