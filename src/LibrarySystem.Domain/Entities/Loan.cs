using LibrarySystem.Domain.Exceptions;

namespace LibrarySystem.Domain.Entities;

public class Loan
{
    public Guid Id { get; private set; }
    public Guid BookId { get; private set; }
    public string BorrowerName { get; private set; } = string.Empty;
    public DateTime BorrowedAtUtc { get; private set; }
    public DateTime DueAtUtc { get; private set; }
    public DateTime? ReturnedAtUtc { get; private set; }

    public bool IsReturned => ReturnedAtUtc.HasValue;

    private Loan() { }

    public Loan(Guid bookId, string borrowerName, DateTime borrowedAtUtc, DateTime dueAtUtc)
    {
        if (bookId == Guid.Empty)
            throw new DomainException("Book id is required.", DomainErrorCodes.DomainError);

        if (string.IsNullOrWhiteSpace(borrowerName))
            throw new DomainException("Borrower name cannot be empty.", DomainErrorCodes.InvalidName);

        if (dueAtUtc <= borrowedAtUtc)
            throw new DomainException("Due date must be after borrow date.", DomainErrorCodes.DomainError);

        Id = Guid.NewGuid();
        BookId = bookId;
        BorrowerName = borrowerName.Trim();
        BorrowedAtUtc = borrowedAtUtc;
        DueAtUtc = dueAtUtc;
    }

    public void MarkReturned(DateTime returnedAtUtc)
    {
        if (IsReturned)
            throw new DomainException("This loan has already been returned.", DomainErrorCodes.LoanAlreadyReturned);

        ReturnedAtUtc = returnedAtUtc;
    }
}