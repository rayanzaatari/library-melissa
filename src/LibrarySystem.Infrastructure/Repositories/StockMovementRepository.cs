using LibrarySystem.Application.Abstractions.Repositories;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Repositories;

public sealed class StockMovementRepository : IStockMovementRepository
{
    private readonly LibraryDbContext _dbContext;

    public StockMovementRepository(LibraryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(StockMovement movement, CancellationToken cancellationToken = default)
    {
        await _dbContext.StockMovements.AddAsync(movement, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<StockMovement>> GetByBookIdAsync(Guid bookId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.StockMovements
            .Where(m => m.BookId == bookId)
            .OrderByDescending(m => m.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }
}