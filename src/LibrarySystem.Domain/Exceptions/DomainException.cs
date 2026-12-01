namespace LibrarySystem.Domain.Exceptions;

public sealed class DomainException : Exception
{
    public string Code { get; }

    public DomainException(string message, string code = DomainErrorCodes.DomainError)
        : base(message)
    {
        Code = code;
    }

    public DomainException(string message, string code, Exception innerException)
        : base(message, innerException)
    {
        Code = code;
    }
}

public static class DomainErrorCodes
{
    public const string DomainError = "Domain_Error";
    public const string LoanNoCopies = "Loan_NoCopies";
    public const string LoanAlreadyReturned = "Loan_AlreadyReturned";
    public const string InvalidTitle = "Invalid_Title";
    public const string InvalidName = "Invalid_Name";
    public const string InvalidQuantity = "Invalid_Quantity";
}