using DotnetBackend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DotnetBackend.Infrastructure.Persistence.Repositories;

    public class InventoryRepository:IInventoryRepository
    {
    private readonly AppDbContext _context;
    
    public InventoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Inventory?> GetByProductIdAsync(Guid productId)
    {
        return await _context.Inventories.FirstOrDefaultAsync(i => i.ProductId == productId);
    }

    public async Task UpdateAsync(Inventory inventory)
    {
        await _context.SaveChangesAsync();
    }
}

