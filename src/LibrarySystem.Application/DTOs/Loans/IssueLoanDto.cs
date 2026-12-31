using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Application.DTOs.Loans;

public sealed class IssueLoanDto
{
    [Required(ErrorMessage = "BorrowerRequired")]
    public Guid? BorrowerId { get; init; }

    [Required(ErrorMessage = "BookRequired")]
    public Guid? BookId { get; init; }

    [Range(1, 90, ErrorMessage = "LoanDaysRange")]
    public int LoanDays { get; init; } = 14;
}