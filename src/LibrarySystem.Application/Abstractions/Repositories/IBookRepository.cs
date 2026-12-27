using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Abstractions.Repositories;

public interface IBookRepository
{
    Task<IReadOnlyList<Book>> SearchAsync(
        string? search,
        Guid? categoryId,
        CancellationToken cancellationToken = default);

    Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByIsbnAsync(
        string isbn,
        Guid? excludeBookId = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(Book book, CancellationToken cancellationToken = default);

    Task UpdateAsync(Book book, CancellationToken cancellationToken = default);
}