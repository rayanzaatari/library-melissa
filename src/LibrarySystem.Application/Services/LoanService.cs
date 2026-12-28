using LibrarySystem.Application.Abstractions.Repositories;
using LibrarySystem.Application.DTOs.Loans;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Exceptions;

public sealed class LoanService
{
    private const int MaxActiveLoans = 3;

    private readonly IBookRepository _bookRepository;
    private readonly ILoanRepository _loanRepository;
    private readonly TimeProvider _timeProvider;

    public LoanService(
        IBookRepository bookRepository,
        ILoanRepository loanRepository,
        TimeProvider timeProvider)
    {
        _bookRepository = bookRepository;
        _loanRepository = loanRepository;
        _timeProvider = timeProvider;
    }

    public async Task<LoanDto> IssueAsync(IssueLoanDto dto, CancellationToken cancellationToken = default)
    {
        var book = await _bookRepository.GetByIdAsync(dto.BookId, cancellationToken)
            ?? throw new KeyNotFoundException("Book not found.");

        if (book.AvailableCopies <= 0)
            throw new DomainException("LoanNoCopies", DomainErrorCodes.LoanNoCopies);

        var activeCount = await _loanRepository.CountActiveByBorrowerAsync(dto.BorrowerId, cancellationToken);
        if (activeCount >= MaxActiveLoans)
            throw new DomainException("LoanMaxActiveReached", DomainErrorCodes.DomainError);

        var alreadyBorrowed = await _loanRepository.HasActiveLoanForBookAsync(dto.BorrowerId, dto.BookId, cancellationToken);
        if (alreadyBorrowed)
            throw new DomainException("LoanDuplicateBook", DomainErrorCodes.DomainError);

        book.Checkout();

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var loan = new Loan(book.Id, dto.BorrowerId, now, now.AddDays(dto.LoanDays));

        await _loanRepository.AddAsync(loan, cancellationToken);
        await _bookRepository.UpdateAsync(book, cancellationToken);

        return new LoanDto(
            loan.Id,
            loan.BookId,
            loan.BorrowerId,
            loan.BorrowedAtUtc,
            loan.DueAtUtc,
            loan.IsReturned ? "Returned" : "Active");
    }

    public async Task ReturnAsync(Guid loanId, CancellationToken cancellationToken = default)
    {
        var loan = await _loanRepository.GetByIdAsync(loanId, cancellationToken)
            ?? throw new KeyNotFoundException("Loan not found.");

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        loan.MarkReturned(now); // throws LoanAlreadyReturned if already returned

        var book = await _bookRepository.GetByIdAsync(loan.BookId, cancellationToken)
            ?? throw new KeyNotFoundException("Book not found.");

        book.ReturnCopy();

        await _loanRepository.UpdateAsync(loan, cancellationToken);
        await _bookRepository.UpdateAsync(book, cancellationToken);
    }

    public async Task<IReadOnlyList<OverdueLoanDto>> GetOverdueAsync(CancellationToken cancellationToken = default)
    {
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var overdueLoans = await _loanRepository.GetOverdueAsync(now, cancellationToken);

        var results = new List<OverdueLoanDto>(overdueLoans.Count);
        foreach (var loan in overdueLoans)
        {
            var book = await _bookRepository.GetByIdAsync(loan.BookId, cancellationToken);
            var title = book?.Title ?? loan.BookId.ToString();
            var daysOverdue = Math.Max(1, (int)(now.Date - loan.DueAtUtc.Date).TotalDays);
            results.Add(new OverdueLoanDto(
                loan.Id,
                loan.BookId,
                title,
                loan.BorrowerId,
                loan.BorrowedAtUtc,
                loan.DueAtUtc,
                daysOverdue));
        }

        return results;
    }

    public async Task<IReadOnlyList<BorrowerLoanDto>> GetMyLoansAsync(
    string borrowerId,
    CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(borrowerId))
            return Array.Empty<BorrowerLoanDto>();

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var loans = await _loanRepository.GetByBorrowerAsync(borrowerId, cancellationToken);

        var results = new List<BorrowerLoanDto>(loans.Count);
        foreach (var loan in loans)
        {
            var book = await _bookRepository.GetByIdAsync(loan.BookId, cancellationToken);
            var title = book?.Title ?? loan.BookId.ToString();
            var isReturned = loan.IsReturned;
            var isOverdue = !isReturned && loan.DueAtUtc < now;

            results.Add(new BorrowerLoanDto(
                loan.Id,
                loan.BookId,
                title,
                loan.BorrowedAtUtc,
                loan.DueAtUtc,
                loan.ReturnedAtUtc,
                isReturned,
                isOverdue));
        }

        return results;
    }
}