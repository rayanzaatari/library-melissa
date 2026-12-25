namespace LibrarySystem.Application.Constants;

public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Librarian = "Librarian";
    public const string Borrower = "Borrower";

    public static readonly IReadOnlyList<string> All = [Admin, Librarian, Borrower];
}