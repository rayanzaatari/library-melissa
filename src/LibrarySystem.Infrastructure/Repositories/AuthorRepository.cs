using LibrarySystem.Application.Abstractions.Repositories;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Repositories;

public sealed class AuthorRepository(LibraryDbContext dbContext) : IAuthorRepository
{
    public async Task<IReadOnlyList<Author>> GetAllAsync(CancellationToken cancellationToken = default)
        => await dbContext.Authors
            .AsNoTracking()
            .OrderBy(a => a.Name)
            .ToListAsync(cancellationToken);

    public async Task<Author?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await dbContext.Authors
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

    public async Task<bool> HasBooksAsync(Guid id, CancellationToken cancellationToken = default)
        => await dbContext.Books
            .AnyAsync(b => b.AuthorId == id, cancellationToken);

    public async Task AddAsync(Author author, CancellationToken cancellationToken = default)
    {
        await dbContext.Authors.AddAsync(author, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Author author, CancellationToken cancellationToken = default)
    {
        dbContext.Authors.Update(author);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Author author, CancellationToken cancellationToken = default)
    {
        dbContext.Authors.Remove(author);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}