namespace LibrarySystem.Application.DTOs.Loans;

public sealed record IssueLoanDto(
    Guid BookId,
    string BorrowerId,
    int LoanDays = 14);

public sealed record LoanDto(
    Guid Id,
    Guid BookId,
    string BorrowerId,
    DateTime BorrowedAtUtc,
    DateTime DueAtUtc,
    string Status);

public sealed record OverdueLoanDto(
    Guid LoanId,
    Guid BookId,
    string BookTitle,
    string BorrowerId,
    DateTime BorrowedAtUtc,
    DateTime DueAtUtc,
    int DaysOverdue);

public sealed record BorrowerLoanDto(
    Guid LoanId,
    Guid BookId,
    string BookTitle,
    DateTime BorrowedAtUtc,
    DateTime DueAtUtc,
    DateTime? ReturnedAtUtc,
    bool IsReturned,
    bool IsOverdue);