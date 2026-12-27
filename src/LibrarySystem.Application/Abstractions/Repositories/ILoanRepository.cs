using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Abstractions.Repositories;
public interface ILoanRepository
{
    Task<int> CountActiveByBorrowerAsync(string borrowerId, CancellationToken cancellationToken = default);
    Task<bool> HasActiveLoanForBookAsync(string borrowerId, Guid bookId, CancellationToken cancellationToken = default);
    Task AddAsync(Loan loan, CancellationToken cancellationToken = default);
}
