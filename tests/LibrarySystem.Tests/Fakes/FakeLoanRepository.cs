using LibrarySystem.Application.Abstractions.Repositories;
using LibrarySystem.Application.Common;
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

    public Task<PagedResult<Loan>> GetOverduePagedAsync(
        DateTime asOfUtc,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var safePage = Math.Max(1, pageNumber);
        var safeSize = Math.Clamp(pageSize, 1, 100);
        var filtered = Loans
            .Where(l => l.ReturnedAtUtc == null && l.DueAtUtc < asOfUtc)
            .OrderBy(l => l.DueAtUtc)
            .ToList();
        var items = filtered.Skip((safePage - 1) * safeSize).Take(safeSize).ToList();
        return Task.FromResult(new PagedResult<Loan>(items, safePage, safeSize, filtered.Count));
    }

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

    public Task<PagedResult<Loan>> GetByBorrowerPagedAsync(
        string borrowerId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var safePage = Math.Max(1, pageNumber);
        var safeSize = Math.Clamp(pageSize, 1, 100);
        var filtered = Loans
            .Where(l => l.BorrowerId == borrowerId)
            .OrderByDescending(l => l.BorrowedAtUtc)
            .ToList();
        var items = filtered.Skip((safePage - 1) * safeSize).Take(safeSize).ToList();
        return Task.FromResult(new PagedResult<Loan>(items, safePage, safeSize, filtered.Count));
    }

    public Task<(int ActiveLoans, int OverdueLoans)> GetDashboardCountsAsync(
        DateTime asOfUtc,
        CancellationToken cancellationToken = default)
    {
        var active = Loans.Count(l => l.ReturnedAtUtc == null);
        var overdue = Loans.Count(l => l.ReturnedAtUtc == null && l.DueAtUtc < asOfUtc);
        return Task.FromResult((active, overdue));
    }
}