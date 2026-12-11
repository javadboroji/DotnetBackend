using DotnetBackend.Application.Common.Exceptions;

public class InventoryService
{
    private readonly IInventoryRepository _inventoryRepository;

    public InventoryService(IInventoryRepository inventoryRepository)
    {
        _inventoryRepository = inventoryRepository;
    }

    public async Task IncreaseStockAsync(Guid productId, int quantity)
    {
        var inventory = await _inventoryRepository.GetByProductIdAsync(productId);

        if (inventory is null)
            throw new NotFoundException("Inventory not found.");

        inventory.IncreaseStock(quantity);

        await _inventoryRepository.UpdateAsync(inventory);
    }

    public async Task ReserveStockAsync(Guid productId, int quantity)
    {
        var inventory = await _inventoryRepository.GetByProductIdAsync(productId);

        if (inventory is null)
            throw new NotFoundException("Inventory not found.");

        inventory.ReserveStock(quantity);

        await _inventoryRepository.UpdateAsync(inventory);
    }

}
