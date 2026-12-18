using DotnetBackend.Application.Common.Exceptions;
using DotnetBackend.Application.Common.Interfaces;

public class InventoryService
{
    private readonly IInventoryRepository _inventoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public InventoryService(IInventoryRepository inventoryRepository, IUnitOfWork unitOfWork)
    {
        _inventoryRepository = inventoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task IncreaseStockAsync(Guid productId, int quantity)
    {
        var inventory = await _inventoryRepository.GetByProductIdAsync(productId);

        if (inventory is null)
            throw new NotFoundException("Inventory not found.");

        inventory.IncreaseStock(quantity);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ReserveStockAsync(Guid productId, int quantity)
    {
        var inventory = await _inventoryRepository.GetByProductIdAsync(productId);

        if (inventory is null)
            throw new NotFoundException("Inventory not found.");

        inventory.ReserveStock(quantity);

        await _unitOfWork.SaveChangesAsync();
    }

}
