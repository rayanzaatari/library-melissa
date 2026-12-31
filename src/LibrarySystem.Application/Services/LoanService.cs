using LibrarySystem.Application.Abstractions.Repositories;
using LibrarySystem.Application.Common;
using LibrarySystem.Application.DTOs.Loans;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Exceptions;

namespace LibrarySystem.Application.Services;

public sealed class LoanService
{
    private const int MaxActiveLoans = 3;

    private readonly IBookRepository _bookRepository;
    private readonly ILoanRepository _loanRepository;
    private readonly TimeProvider _timeProvider;
    private readonly IStockMovementRepository? _stockMovementRepository;

    public LoanService(
        IBookRepository bookRepository,
        ILoanRepository loanRepository,
        TimeProvider timeProvider,
        IStockMovementRepository? stockMovementRepository = null)
    {
        _bookRepository = bookRepository;
        _loanRepository = loanRepository;
        _timeProvider = timeProvider;
        _stockMovementRepository = stockMovementRepository;
    }

    public async Task<LoanDto> IssueAsync(IssueLoanDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.BookId is not Guid bookId)
            throw new DomainException("BookRequired", DomainErrorCodes.DomainError);

        if (dto.BorrowerId is not Guid borrowerId)
            throw new DomainException("BorrowerRequired", DomainErrorCodes.DomainError);

        var book = await _bookRepository.GetByIdAsync(bookId, cancellationToken)
            ?? throw new KeyNotFoundException("BookNotFound");

        if (book.AvailableCopies <= 0)
            throw new DomainException("LoanNoCopies", DomainErrorCodes.LoanNoCopies);

        var borrowerKey = borrowerId.ToString();
        var activeCount = await _loanRepository.CountActiveByBorrowerAsync(borrowerKey, cancellationToken);
        if (activeCount >= MaxActiveLoans)
            throw new DomainException("LoanMaxActiveReached", DomainErrorCodes.DomainError);

        var alreadyBorrowed = await _loanRepository.HasActiveLoanForBookAsync(borrowerKey, bookId, cancellationToken);
        if (alreadyBorrowed)
            throw new DomainException("LoanDuplicateBook", DomainErrorCodes.DomainError);

        book.Checkout();

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var loan = new Loan(book.Id, borrowerKey, now, now.AddDays(dto.LoanDays));

        await _loanRepository.AddAsync(loan, cancellationToken);

        if (_stockMovementRepository is not null)
        {
            var movement = new StockMovement(
                book.Id,
                StockMovementType.Lost,
                1,
                $"Loan issued ({loan.Id}) to borrower {borrowerKey}",
                borrowerKey);
            await _stockMovementRepository.AddAsync(movement, cancellationToken);
        }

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
            ?? throw new KeyNotFoundException("LoanNotFound");

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        loan.MarkReturned(now);

        var book = await _bookRepository.GetByIdAsync(loan.BookId, cancellationToken)
            ?? throw new KeyNotFoundException("BookNotFound");

        book.ReturnCopy();

        await _loanRepository.UpdateAsync(loan, cancellationToken);

        if (_stockMovementRepository is not null)
        {
            var movement = new StockMovement(
                book.Id,
                StockMovementType.Added,
                1,
                $"Loan returned ({loan.Id})",
                loan.BorrowerId);
            await _stockMovementRepository.AddAsync(movement, cancellationToken);
        }

        await _bookRepository.UpdateAsync(book, cancellationToken);
    }

    public async Task<IReadOnlyList<OverdueLoanDto>> GetOverdueAsync(CancellationToken cancellationToken = default)
    {
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var overdueLoans = await _loanRepository.GetOverdueAsync(now, cancellationToken);
        return await MapOverdueLoansAsync(overdueLoans, now, cancellationToken);
    }

    public async Task<PagedResult<OverdueLoanDto>> GetOverduePagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var paged = await _loanRepository.GetOverduePagedAsync(now, pageNumber, pageSize, cancellationToken);
        var items = await MapOverdueLoansAsync(paged.Items, now, cancellationToken);

        return new PagedResult<OverdueLoanDto>(
            items,
            paged.PageNumber,
            paged.PageSize,
            paged.TotalCount);
    }

    public async Task<IReadOnlyList<BorrowerLoanDto>> GetMyLoansAsync(
        string borrowerId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(borrowerId))
            return Array.Empty<BorrowerLoanDto>();

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var loans = await _loanRepository.GetByBorrowerAsync(borrowerId, cancellationToken);
        return await MapBorrowerLoansAsync(loans, now, cancellationToken);
    }

    public async Task<PagedResult<BorrowerLoanDto>> GetMyLoansPagedAsync(
        string borrowerId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var safePageNumber = Math.Max(1, pageNumber);
        var safePageSize = Math.Clamp(pageSize, 1, 100);

        if (string.IsNullOrWhiteSpace(borrowerId))
            return new PagedResult<BorrowerLoanDto>(Array.Empty<BorrowerLoanDto>(), safePageNumber, safePageSize, 0);

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var paged = await _loanRepository.GetByBorrowerPagedAsync(
            borrowerId,
            safePageNumber,
            safePageSize,
            cancellationToken);

        var items = await MapBorrowerLoansAsync(paged.Items, now, cancellationToken);

        return new PagedResult<BorrowerLoanDto>(
            items,
            paged.PageNumber,
            paged.PageSize,
            paged.TotalCount);
    }

    private async Task<IReadOnlyList<OverdueLoanDto>> MapOverdueLoansAsync(
        IReadOnlyList<Loan> loans,
        DateTime nowUtc,
        CancellationToken cancellationToken)
    {
        var results = new List<OverdueLoanDto>(loans.Count);
        foreach (var loan in loans)
        {
            var book = await _bookRepository.GetByIdAsync(loan.BookId, cancellationToken);
            var title = book?.Title ?? loan.BookId.ToString();
            var daysOverdue = Math.Max(1, (int)(nowUtc.Date - loan.DueAtUtc.Date).TotalDays);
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

    private async Task<IReadOnlyList<BorrowerLoanDto>> MapBorrowerLoansAsync(
        IReadOnlyList<Loan> loans,
        DateTime nowUtc,
        CancellationToken cancellationToken)
    {
        var results = new List<BorrowerLoanDto>(loans.Count);
        foreach (var loan in loans)
        {
            var book = await _bookRepository.GetByIdAsync(loan.BookId, cancellationToken);
            var title = book?.Title ?? loan.BookId.ToString();
            var isReturned = loan.IsReturned;
            var isOverdue = !isReturned && loan.DueAtUtc < nowUtc;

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