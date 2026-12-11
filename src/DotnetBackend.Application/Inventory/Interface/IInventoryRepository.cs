using DotnetBackend.Domain.Entities;

public interface IInventoryRepository
{
    Task<Inventory?> GetByProductIdAsync(Guid productId);
    Task UpdateAsync(Inventory inventory);
}