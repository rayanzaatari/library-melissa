using LibrarySystem.Application.Common;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Abstractions.Repositories;

public interface IBookRepository
{
    Task<IReadOnlyList<Book>> SearchAsync(
        string? search,
        Guid? categoryId,
        CancellationToken cancellationToken = default);

    Task<PagedResult<Book>> SearchPagedAsync(
        string? search,
        Guid? categoryId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByIsbnAsync(
        string isbn,
        Guid? excludeBookId = null,
        CancellationToken cancellationToken = default);

    Task<(int TotalBooks, int AvailableCopies)> GetDashboardCountsAsync(
        CancellationToken cancellationToken = default);

    Task AddAsync(Book book, CancellationToken cancellationToken = default);

    Task UpdateAsync(Book book, CancellationToken cancellationToken = default);
}