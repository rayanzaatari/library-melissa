using LibrarySystem.Application.Abstractions.Repositories;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Tests.Fakes;

public sealed class FakeLoanRepository : ILoanRepository
{
    public List<Loan> Loans { get; } = new();

    public Task<int> CountActiveByBorrowerAsync(string borrowerId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Loans.Count(l => l.BorrowerId == borrowerId && l.ReturnedAtUtc == null));

    public Task<bool> HasActiveLoanForBookAsync(string borrowerId, Guid bookId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Loans.Any(l => l.BorrowerId == borrowerId && l.BookId == bookId && l.ReturnedAtUtc == null));

    public Task AddAsync(Loan loan, CancellationToken cancellationToken = default)
    {
        Loans.Add(loan);
        return Task.CompletedTask;
    }

    public Task<Loan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Loans.FirstOrDefault(l => l.Id == id));

    public Task<IReadOnlyList<Loan>> GetOverdueAsync(DateTime asOfUtc, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Loan>>(
            Loans.Where(l => l.ReturnedAtUtc == null && l.DueAtUtc < asOfUtc)
                 .OrderBy(l => l.DueAtUtc)
                 .ToList());

    public Task UpdateAsync(Loan loan, CancellationToken cancellationToken = default)
    {
        var idx = Loans.FindIndex(l => l.Id == loan.Id);
        if (idx >= 0) Loans[idx] = loan;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<Loan>> GetByBorrowerAsync(string borrowerId, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Loan>>(
            Loans.Where(l => l.BorrowerId == borrowerId)
                 .OrderByDescending(l => l.BorrowedAtUtc)
                 .ToList());
}