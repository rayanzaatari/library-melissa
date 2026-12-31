using LibrarySystem.Application.Common;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Abstractions.Repositories;

public interface ILoanRepository
{
    Task<int> CountActiveByBorrowerAsync(string borrowerId, CancellationToken cancellationToken = default);
    Task<bool> HasActiveLoanForBookAsync(string borrowerId, Guid bookId, CancellationToken cancellationToken = default);
    Task AddAsync(Loan loan, CancellationToken cancellationToken = default);
    Task<Loan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Loan>> GetOverdueAsync(DateTime asOfUtc, CancellationToken cancellationToken = default);
    Task<PagedResult<Loan>> GetOverduePagedAsync(DateTime asOfUtc, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task UpdateAsync(Loan loan, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Loan>> GetByBorrowerAsync(string borrowerId, CancellationToken cancellationToken = default);
    Task<PagedResult<Loan>> GetByBorrowerPagedAsync(string borrowerId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<(int ActiveLoans, int OverdueLoans)> GetDashboardCountsAsync(DateTime asOfUtc, CancellationToken cancellationToken = default);
}