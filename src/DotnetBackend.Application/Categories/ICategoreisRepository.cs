using DotnetBackend.Application.Categories.Dtos;
using DotnetBackend.Application.Common.Pagination;
using DotnetBackend.Application.Common.Pagnation;
using DotnetBackend.Domain.Entities;

namespace DotnetBackend.Application.Categories;

public interface ICategoriesRepository
{
    Task<PagedResult<Category>> GetAllAsync(PageRequest request ,CategoryFilterRequest filters);

    Task<Category?> GetByIdAsync(Guid id);

    Task AddAsync(Category category);

    Task<bool> ExistsAsync(Guid id);
}