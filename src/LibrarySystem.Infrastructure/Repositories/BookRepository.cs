using LibrarySystem.Application.Abstractions.Repositories;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Repositories;

public sealed class BookRepository : IBookRepository
{
    private readonly LibraryDbContext _dbContext;

    public BookRepository(LibraryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Book>> SearchAsync(
        string? search,
        Guid? categoryId,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Books.AsNoTracking().AsQueryable();

        if (categoryId.HasValue)
        {
            query = query.Where(b => b.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim()
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("_", "[_]");
            var pattern = $"%{term}%";

            query = query.Where(b =>
                EF.Functions.Like(b.Title, pattern) ||
                EF.Functions.Like(b.Isbn, pattern) ||
                _dbContext.Authors.Any(a => a.Id == b.AuthorId && EF.Functions.Like(a.Name, pattern)));
        }

        return await query
            .OrderBy(b => b.Title)
            .ToListAsync(cancellationToken);
    }

    public async Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Books
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsByIsbnAsync(
        string isbn,
        Guid? excludeBookId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = isbn.Trim().ToLower();

        return await _dbContext.Books
            .AsNoTracking()
            .AnyAsync(
                b => b.Isbn.ToLower() == normalized &&
                     (!excludeBookId.HasValue || b.Id != excludeBookId.Value),
                cancellationToken);
    }

    public async Task AddAsync(Book book, CancellationToken cancellationToken = default)
    {
        await _dbContext.Books.AddAsync(book, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Book book, CancellationToken cancellationToken = default)
    {
        _dbContext.Books.Update(book);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}