

using DotnetBackend.Application.Categories.Dtos;
using DotnetBackend.Application.Common.Pagination;
using DotnetBackend.Application.Common.Pagnation;
using DotnetBackend.Domain.Entities;

namespace DotnetBackend.Application.Categories;

public class CategoryService
{
    private readonly ICategoriesRepository _categoryRepository;
    public CategoryService(ICategoriesRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<Guid> CreateAsync(CreateCategoryRequestDto request)
    {
        var category = new Category(
            request.Name,
            request.description
        );

        await _categoryRepository.AddAsync(category);

        return category.Id;


    }

    public async Task<Category?> GetByIdAsync(Guid id)
    {
        return await _categoryRepository.GetByIdAsync(id);
    }

    public async Task<PagedResult<CategoryDto>> GetAllAsync(PageRequest request, CategoryFilterRequest filters)
    {
        var categories = await _categoryRepository.GetAllAsync(request ,filters);

        return new PagedResult<CategoryDto>
        {
            Items = categories.Items.Select(category => new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            }).ToList(),
            Page = categories.Page,
            PageSize = categories.PageSize,
            TotalCount = categories.TotalCount
        };
    }


}