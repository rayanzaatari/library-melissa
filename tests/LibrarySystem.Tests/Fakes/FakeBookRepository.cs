using LibrarySystem.Application.Abstractions.Repositories;
using LibrarySystem.Application.Common;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Tests.Fakes;

public sealed class FakeBookRepository : IBookRepository
{
    private readonly Dictionary<Guid, Book> _books = new();

    public void Seed(Book book) => _books[book.Id] = book;

    public Task<IReadOnlyList<Book>> SearchAsync(
        string? search,
        Guid? categoryId,
        CancellationToken cancellationToken = default)
    {
        var query = FilterBooks(search, categoryId).OrderBy(b => b.Title).ToList();
        return Task.FromResult<IReadOnlyList<Book>>(query);
    }

    public Task<PagedResult<Book>> SearchPagedAsync(
        string? search,
        Guid? categoryId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var safePage = Math.Max(1, pageNumber);
        var safeSize = Math.Clamp(pageSize, 1, 100);
        var filtered = FilterBooks(search, categoryId).OrderBy(b => b.Title).ToList();
        var items = filtered.Skip((safePage - 1) * safeSize).Take(safeSize).ToList();
        return Task.FromResult(new PagedResult<Book>(items, safePage, safeSize, filtered.Count));
    }

    public Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_books.TryGetValue(id, out var book) ? book : null);

    public Task<bool> ExistsByIsbnAsync(
        string isbn,
        Guid? excludeBookId = null,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(_books.Values.Any(b =>
            b.Isbn == isbn && (!excludeBookId.HasValue || b.Id != excludeBookId.Value)));

    public Task<(int TotalBooks, int AvailableCopies)> GetDashboardCountsAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult((_books.Count, _books.Values.Sum(b => b.AvailableCopies)));

    public Task AddAsync(Book book, CancellationToken cancellationToken = default)
    {
        _books[book.Id] = book;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Book book, CancellationToken cancellationToken = default)
    {
        _books[book.Id] = book;
        return Task.CompletedTask;
    }

    private IEnumerable<Book> FilterBooks(string? search, Guid? categoryId)
    {
        var query = _books.Values.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(b => b.Title.Contains(search, StringComparison.OrdinalIgnoreCase));

        if (categoryId.HasValue)
            query = query.Where(b => b.CategoryId == categoryId.Value);

        return query;
    }
}