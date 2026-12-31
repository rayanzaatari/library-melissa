using LibrarySystem.Application.Abstractions.Repositories;
using LibrarySystem.Application.Abstractions.Time;
using LibrarySystem.Web.Models;
using LibrarySystem.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace LibrarySystem.Web.Controllers;

public sealed class HomeController : Controller
{
    private readonly IBookRepository _bookRepository;
    private readonly ILoanRepository _loanRepository;
    private readonly ITimeProvider _timeProvider;

    public HomeController(
        IBookRepository bookRepository,
        ILoanRepository loanRepository,
        ITimeProvider timeProvider)
    {
        _bookRepository = bookRepository;
        _loanRepository = loanRepository;
        _timeProvider = timeProvider;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var (totalBooks, availableCopies) =
            await _bookRepository.GetDashboardCountsAsync(cancellationToken);

        var nowUtc = _timeProvider.UtcNow;
        var (activeLoans, overdueLoans) =
            await _loanRepository.GetDashboardCountsAsync(nowUtc, cancellationToken);

        var model = new DashboardViewModel(
            TotalBooks: totalBooks,
            AvailableCopies: availableCopies,
            ActiveLoans: activeLoans,
            OverdueLoans: overdueLoans);

        return View(model);
    }
    public IActionResult Privacy() => View();
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

}