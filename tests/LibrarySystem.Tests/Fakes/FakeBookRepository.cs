using LibrarySystem.Application.Abstractions.Repositories;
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
        var query = _books.Values.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(b => b.Title.Contains(search, StringComparison.OrdinalIgnoreCase));

        if (categoryId.HasValue)
            query = query.Where(b => b.CategoryId == categoryId.Value);

        return Task.FromResult<IReadOnlyList<Book>>(query.ToList());
    }

    public Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_books.TryGetValue(id, out var book) ? book : null);

    public Task<bool> ExistsByIsbnAsync(
        string isbn,
        Guid? excludeBookId = null,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(_books.Values.Any(b =>
            b.Isbn == isbn && (!excludeBookId.HasValue || b.Id != excludeBookId.Value)));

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
}