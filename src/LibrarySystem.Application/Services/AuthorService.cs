using LibrarySystem.Application.Abstractions.Repositories;
using LibrarySystem.Application.Abstractions.Services;
using LibrarySystem.Application.Common;
using LibrarySystem.Application.Contracts.Authors;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Services;

public sealed class AuthorService(IAuthorRepository repository) : IAuthorService
{
    public async Task<IReadOnlyList<AuthorDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var authors = await repository.GetAllAsync(cancellationToken);
        return authors.Select(a => new AuthorDto(a.Id, a.Name)).ToList();
    }

    public async Task<ServiceResult<AuthorDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var author = await repository.GetByIdAsync(id, cancellationToken);
        return author is null
            ? ServiceResult<AuthorDto>.NotFound("AuthorNotFound")
            : ServiceResult<AuthorDto>.Success(new AuthorDto(author.Id, author.Name));
    }

    public async Task<ServiceResult<Guid>> CreateAsync(CreateAuthorDto dto, CancellationToken cancellationToken = default)
    {
        var author = new Author(dto.Name);
        await repository.AddAsync(author, cancellationToken);
        return ServiceResult<Guid>.Success(author.Id);
    }

    public async Task<ServiceResult> UpdateAsync(UpdateAuthorDto dto, CancellationToken cancellationToken = default)
    {
        var author = await repository.GetByIdAsync(dto.Id, cancellationToken);
        if (author is null)
            return ServiceResult.NotFound("AuthorNotFound");

        author.Rename(dto.Name);
        await repository.UpdateAsync(author, cancellationToken);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var author = await repository.GetByIdAsync(id, cancellationToken);
        if (author is null)
            return ServiceResult.NotFound("AuthorNotFound");

        if (await repository.HasBooksAsync(id, cancellationToken))
            return ServiceResult.Conflict("AuthorHasBooks");

        await repository.DeleteAsync(author, cancellationToken);
        return ServiceResult.Success();
    }
}