using LibrarySystem.Application.Common;
using LibrarySystem.Application.Contracts.Categories;

namespace LibrarySystem.Application.Abstractions.Services;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<CategoryDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ServiceResult<Guid>> CreateAsync(CreateCategoryDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult> UpdateAsync(UpdateCategoryDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}