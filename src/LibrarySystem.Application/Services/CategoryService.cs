using LibrarySystem.Application.Abstractions.Repositories;
using LibrarySystem.Application.Abstractions.Services;
using LibrarySystem.Application.Common;
using LibrarySystem.Application.Contracts.Categories;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Services;

public sealed class CategoryService(ICategoryRepository repository) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var categories = await repository.GetAllAsync(cancellationToken);
        return categories.Select(a => new CategoryDto(a.Id, a.Name)).ToList();
    }

    public async Task<ServiceResult<CategoryDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await repository.GetByIdAsync(id, cancellationToken);
        return category is null
            ? ServiceResult<CategoryDto>.NotFound("CategoryNotFound")
            : ServiceResult<CategoryDto>.Success(new CategoryDto(category.Id, category.Name));
    }

    public async Task<ServiceResult<Guid>> CreateAsync(CreateCategoryDto dto, CancellationToken cancellationToken = default)
    {
        var category = new Category(dto.Name);
        await repository.AddAsync(category, cancellationToken);
        return ServiceResult<Guid>.Success(category.Id);
    }

    public async Task<ServiceResult> UpdateAsync(UpdateCategoryDto dto, CancellationToken cancellationToken = default)
    {
        var category = await repository.GetByIdAsync(dto.Id, cancellationToken);
        if (category is null)
            return ServiceResult.NotFound("CategoryNotFound");

        category.Rename(dto.Name);
        await repository.UpdateAsync(category, cancellationToken);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await repository.GetByIdAsync(id, cancellationToken);
        if (category is null)
            return ServiceResult.NotFound("CategoryNotFound");

        if (await repository.HasBooksAsync(id, cancellationToken))
            return ServiceResult.Conflict("CategoryHasBooks");

        await repository.DeleteAsync(category, cancellationToken);
        return ServiceResult.Success();
    }
}