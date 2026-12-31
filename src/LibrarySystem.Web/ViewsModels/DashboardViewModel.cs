namespace LibrarySystem.Web.ViewModels;

public sealed record DashboardViewModel(
    int TotalBooks,
    int AvailableCopies,
    int ActiveLoans,
    int OverdueLoans);