using DotnetBackend.Application.Categories;
using DotnetBackend.Application.Categories.Dtos;
using DotnetBackend.Application.Common.Pagination;
using DotnetBackend.Application.Common.Pagnation;
using DotnetBackend.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DotnetBackend.Infrastructure.Persistence.Repositories;

public class CategoryRepository : ICategoriesRepository
{
    private readonly AppDbContext _context;
    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<PagedResult<Category>> GetAllAsync(PageRequest request ,CategoryFilterRequest filters)
    {
        var query = _context.Categories.AsQueryable();

        if (!string.IsNullOrEmpty(filters.name))
        {
            query = query.Where(c => c.Name.Contains(filters.name));
        }

        if (filters.isActive.HasValue)
        {
            query = query.Where(c => c.IsActive == filters.isActive);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        return new PagedResult<Category>
        {
            Items = items,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<Category?> GetByIdAsync(Guid id)
    {
        return await _context.Categories.FindAsync(id);
    }

    public async Task AddAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Categories
            .AnyAsync(category => category.Id == id);
    }

}