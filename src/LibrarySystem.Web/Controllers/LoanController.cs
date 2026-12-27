using LibrarySystem.Application.DTOs.Loans;
using LibrarySystem.Application.Services;
using LibrarySystem.Domain.Exceptions;
using LibrarySystem.Infrastructure.Identity;
using LibrarySystem.Web.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LibrarySystem.Web.Controllers;

[Authorize(Roles = "Admin,Librarian")]
public class LoansController : Controller
{
    private readonly LoanService _loanService;
    private readonly IBookService _bookService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IStringLocalizer<SharedResource> _localizer; // adjust if your localizer type differs

    public LoansController(
        LoanService loanService,
        IBookService bookService,
        UserManager<ApplicationUser> userManager,
        IStringLocalizer<SharedResource> localizer)
    {
        _loanService = loanService;
        _bookService = bookService;
        _userManager = userManager;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        await PopulateDropdownsAsync(cancellationToken);
        return View(new IssueLoanDto(Guid.Empty, string.Empty, 14));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(IssueLoanDto model, CancellationToken cancellationToken)
    {
        if (model.BookId == Guid.Empty)
            ModelState.AddModelError(nameof(model.BookId), _localizer["BookRequired"].Value);

        if (string.IsNullOrWhiteSpace(model.BorrowerId))
            ModelState.AddModelError(nameof(model.BorrowerId), _localizer["BorrowerRequired"].Value);

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(cancellationToken);
            return View(model);
        }

        try
        {
            await _loanService.IssueAsync(model, cancellationToken);
            TempData["StatusMessage"] = _localizer["LoanIssuedSuccess"].Value;
            return RedirectToAction(nameof(Create));
        }
        catch (DomainException ex)
        {
            var localized = _localizer[ex.Message];
            var message = localized.ResourceNotFound ? ex.Message : localized.Value;
            ModelState.AddModelError(string.Empty, message);
        }
        catch (KeyNotFoundException)
        {
            ModelState.AddModelError(string.Empty, _localizer["BookNotFound"].Value);
        }

        await PopulateDropdownsAsync(cancellationToken);
        return View(model);
    }

    private async Task PopulateDropdownsAsync(CancellationToken cancellationToken)
    {
        var borrowers = await _userManager.Users
            .Where(u => u.IsActive)
            .OrderBy(u => u.FullName)
            .Select(u => new { u.Id, Label = string.IsNullOrWhiteSpace(u.FullName) ? u.Email! : $"{u.FullName} ({u.Email})" })
            .ToListAsync(cancellationToken);

        var books = await _bookService.SearchAsync(null, null, cancellationToken);

        ViewBag.Borrowers = new SelectList(borrowers, "Id", "Label");
        ViewBag.Books = new SelectList(books, "Id", "Title");
    }
}