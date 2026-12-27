using LibrarySystem.Application.Abstractions.Repositories;
using LibrarySystem.Application.DTOs.Loans;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Exceptions;

namespace LibrarySystem.Application.Services;

public sealed class LoanService
{
    private const int MaxActiveLoans = 3;

    private readonly IBookRepository _bookRepository;
    private readonly ILoanRepository _loanRepository;

    public LoanService(IBookRepository bookRepository, ILoanRepository loanRepository)
    {
        _bookRepository = bookRepository;
        _loanRepository = loanRepository;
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

        var now = DateTime.UtcNow;
        var loan = new Loan(book.Id, dto.BorrowerId, now, now.AddDays(dto.LoanDays));

        await _loanRepository.AddAsync(loan, cancellationToken);
        await _bookRepository.UpdateAsync(book, cancellationToken);

        return new LoanDto(loan.Id,loan.BookId,loan.BorrowerId,loan.BorrowedAtUtc,loan.DueAtUtc,loan.IsReturned ? "Returned" : "Active");

    }
}