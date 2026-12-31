using LibrarySystem.Application.Abstractions.Services;
using LibrarySystem.Application.DTOs.Loans;
using LibrarySystem.Application.Services;
using LibrarySystem.Domain.Exceptions;
using LibrarySystem.Infrastructure.Identity;
using LibrarySystem.Web.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;

namespace LibrarySystem.Web.Controllers;

[Authorize(Roles = "Admin,Librarian")]
public class LoansController : Controller
{
    private const string BorrowerRole = "Borrower";
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 50;

    private readonly LoanService _loanService;
    private readonly IBookService _bookService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IStringLocalizer<SharedResource> _localizer;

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
        return View(new IssueLoanDto
        {
            BookId = null,
            BorrowerId = null,
            LoanDays = 14
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(IssueLoanDto model, CancellationToken cancellationToken)
    {
        if (model.BookId is null || model.BookId == Guid.Empty)
            ModelState.AddModelError(nameof(model.BookId), _localizer["BookRequired"].Value);

        if (model.BorrowerId is null || model.BorrowerId == Guid.Empty)
            ModelState.AddModelError(nameof(model.BorrowerId), _localizer["BorrowerRequired"].Value);

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(cancellationToken);
            return View(model);
        }

        var borrower = await _userManager.FindByIdAsync(model.BorrowerId!.Value.ToString());
        if (borrower is null || !borrower.IsActive || !await _userManager.IsInRoleAsync(borrower, BorrowerRole))
        {
            ModelState.AddModelError(nameof(model.BorrowerId), _localizer["InvalidUserOrRole"].Value);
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
            ModelState.AddModelError(string.Empty, LocalizeError(ex.Message));
        }
        catch (KeyNotFoundException)
        {
            ModelState.AddModelError(string.Empty, _localizer["BookNotFound"].Value);
        }

        await PopulateDropdownsAsync(cancellationToken);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Overdue(
        int page = 1,
        int pageSize = DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var safePage = Math.Max(1, page);
        var safePageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var pagedLoans = await _loanService.GetOverduePagedAsync(safePage, safePageSize, cancellationToken);
        ViewBag.PageSize = safePageSize;
        return View(pagedLoans);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(Guid loanId, CancellationToken cancellationToken)
    {
        if (loanId == Guid.Empty)
            return BadRequest();

        try
        {
            await _loanService.ReturnAsync(loanId, cancellationToken);
            TempData["StatusMessage"] = _localizer["LoanReturnedSuccess"].Value;
        }
        catch (DomainException ex)
        {
            TempData["ErrorMessage"] = LocalizeError(ex.Message);
        }
        catch (KeyNotFoundException)
        {
            TempData["ErrorMessage"] = _localizer["LoanNotFound"].Value;
        }

        return RedirectToAction(nameof(Overdue));
    }

    private string LocalizeError(string key)
    {
        var localized = _localizer[key];
        return localized.ResourceNotFound ? key : localized.Value;
    }

    private async Task PopulateDropdownsAsync(CancellationToken cancellationToken)
    {
        var borrowersInRole = await _userManager.GetUsersInRoleAsync(BorrowerRole);
        var borrowers = borrowersInRole
            .Where(u => u.IsActive)
            .OrderBy(u => u.FullName)
            .ThenBy(u => u.Email)
            .Select(u => new
            {
                u.Id,
                Label = string.IsNullOrWhiteSpace(u.FullName) ? u.Email! : $"{u.FullName} ({u.Email})"
            })
            .ToList();

        var books = await _bookService.SearchAsync(null, null, cancellationToken);

        ViewBag.Borrowers = new SelectList(borrowers, "Id", "Label");
        ViewBag.Books = new SelectList(books, "Id", "Title");
    }

    [Authorize(Roles = "Admin,Librarian,Borrower")]
    [HttpGet]
    public async Task<IActionResult> MyLoans(
        int page = 1,
        int pageSize = DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrWhiteSpace(userId))
            return Challenge();

        var safePage = Math.Max(1, page);
        var safePageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var pagedLoans = await _loanService.GetMyLoansPagedAsync(userId, safePage, safePageSize, cancellationToken);
        ViewBag.PageSize = safePageSize;
        return View(pagedLoans);
    }
}