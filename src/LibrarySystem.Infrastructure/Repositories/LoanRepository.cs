using LibrarySystem.Application.Abstractions.Repositories;
using LibrarySystem.Application.Common;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Exceptions;
using LibrarySystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LibrarySystem.Infrastructure.Repositories;

public sealed class LoanRepository : ILoanRepository
{
    private readonly LibraryDbContext _dbContext;
    private readonly ILogger<LoanRepository> _logger;

    public LoanRepository(LibraryDbContext dbContext, ILogger<LoanRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public Task<int> CountActiveByBorrowerAsync(string borrowerId, CancellationToken cancellationToken = default) =>
        _dbContext.Loans.CountAsync(l => l.BorrowerId == borrowerId && l.ReturnedAtUtc == null, cancellationToken);

    public Task<bool> HasActiveLoanForBookAsync(string borrowerId, Guid bookId, CancellationToken cancellationToken = default) =>
        _dbContext.Loans.AnyAsync(l => l.BorrowerId == borrowerId && l.BookId == bookId && l.ReturnedAtUtc == null, cancellationToken);

    public async Task AddAsync(Loan loan, CancellationToken cancellationToken = default)
    {
        try
        {
            await _dbContext.Loans.AddAsync(loan, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(
                ex,
                "Concurrency conflict while saving Loan {LoanId} for Book {BookId} and Borrower {BorrowerId}.",
                loan.Id,
                loan.BookId,
                loan.BorrowerId);

            throw new DomainException("LoanConcurrencyConflict", DomainErrorCodes.LoanNoCopies);
        }
    }

    public Task<Loan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _dbContext.Loans.FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Loan>> GetOverdueAsync(DateTime asOfUtc, CancellationToken cancellationToken = default) =>
        await _dbContext.Loans
            .AsNoTracking()
            .Where(l => l.ReturnedAtUtc == null && l.DueAtUtc < asOfUtc)
            .OrderBy(l => l.DueAtUtc)
            .ToListAsync(cancellationToken);

    public async Task<PagedResult<Loan>> GetOverduePagedAsync(
        DateTime asOfUtc,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var safePageNumber = Math.Max(1, pageNumber);
        var safePageSize = Math.Clamp(pageSize, 1, 100);

        var query = _dbContext.Loans
            .AsNoTracking()
            .Where(l => l.ReturnedAtUtc == null && l.DueAtUtc < asOfUtc);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(l => l.DueAtUtc)
            .Skip((safePageNumber - 1) * safePageSize)
            .Take(safePageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Loan>(items, safePageNumber, safePageSize, totalCount);
    }

    public async Task UpdateAsync(Loan loan, CancellationToken cancellationToken = default)
    {
        _dbContext.Loans.Update(loan);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Loan>> GetByBorrowerAsync(string borrowerId, CancellationToken cancellationToken = default) =>
        await _dbContext.Loans
            .AsNoTracking()
            .Where(l => l.BorrowerId == borrowerId)
            .OrderByDescending(l => l.BorrowedAtUtc)
            .ToListAsync(cancellationToken);

    public async Task<PagedResult<Loan>> GetByBorrowerPagedAsync(
        string borrowerId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var safePageNumber = Math.Max(1, pageNumber);
        var safePageSize = Math.Clamp(pageSize, 1, 100);

        var query = _dbContext.Loans
            .AsNoTracking()
            .Where(l => l.BorrowerId == borrowerId);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(l => l.BorrowedAtUtc)
            .Skip((safePageNumber - 1) * safePageSize)
            .Take(safePageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Loan>(items, safePageNumber, safePageSize, totalCount);
    }

    public async Task<(int ActiveLoans, int OverdueLoans)> GetDashboardCountsAsync(
        DateTime asOfUtc,
        CancellationToken cancellationToken = default)
    {
        var activeLoans = await _dbContext.Loans
            .AsNoTracking()
            .CountAsync(l => l.ReturnedAtUtc == null, cancellationToken);

        var overdueLoans = await _dbContext.Loans
            .AsNoTracking()
            .CountAsync(l => l.ReturnedAtUtc == null && l.DueAtUtc < asOfUtc, cancellationToken);

        return (activeLoans, overdueLoans);
    }
}