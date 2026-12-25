using LibrarySystem.Application.Common;
using LibrarySystem.Application.Contracts.Authors;

namespace LibrarySystem.Application.Abstractions.Services;

public interface IAuthorService
{
    Task<IReadOnlyList<AuthorDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<AuthorDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ServiceResult<Guid>> CreateAsync(CreateAuthorDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult> UpdateAsync(UpdateAuthorDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}