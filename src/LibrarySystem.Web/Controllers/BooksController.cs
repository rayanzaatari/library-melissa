using LibrarySystem.Application.Abstractions.Services;
using LibrarySystem.Application.Common;
using LibrarySystem.Application.DTOs.Books;
using LibrarySystem.Application.Services;
using LibrarySystem.Domain.Exceptions;
using LibrarySystem.Web.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;

namespace LibrarySystem.Web.Controllers;

public sealed class BooksController : Controller
{
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 50;

    private readonly IBookService _bookService;
    private readonly IAuthorService _authorService;
    private readonly ICategoryService _categoryService;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public BooksController(
        IBookService bookService,
        IAuthorService authorService,
        ICategoryService categoryService,
        IStringLocalizer<SharedResource> localizer)
    {
        _bookService = bookService;
        _authorService = authorService;
        _categoryService = categoryService;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search,
        Guid? categoryId,
        int page = 1,
        int pageSize = DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var safePage = Math.Max(1, page);
        var safePageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var pagedBooks = await _bookService.SearchPagedAsync(
            search,
            categoryId,
            safePage,
            safePageSize,
            cancellationToken);

        var categories = await _categoryService.GetAllAsync(cancellationToken);

        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.PageSize = safePageSize;
        ViewBag.Categories = new SelectList(categories, "Id", "Name", categoryId);

        return View(pagedBooks);
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
    {
        var book = await _bookService.GetByIdAsync(id, cancellationToken);
        if (book is null)
            return NotFound();

        ViewBag.StockHistory = await _bookService.GetStockHistoryAsync(id, cancellationToken);
        return View(book);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        await PopulateLookupsAsync(cancellationToken);
        return View(new CreateBookDto
        {
            Title = string.Empty,
            Isbn = string.Empty,
            AuthorId = null,
            CategoryId = null,
            InitialCopies = 1
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Create(CreateBookDto model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateLookupsAsync(cancellationToken);
            return View(model);
        }

        try
        {
            var id = await _bookService.CreateAsync(model, cancellationToken);
            TempData["StatusMessage"] = _localizer["BookCreated"].Value;
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, LocalizeError(ex.Message));
            await PopulateLookupsAsync(cancellationToken);
            return View(model);
        }
        catch (KeyNotFoundException ex)
        {
            ModelState.AddModelError(string.Empty, LocalizeError(ex.Message));
            await PopulateLookupsAsync(cancellationToken);
            return View(model);
        }
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken)
    {
        var book = await _bookService.GetByIdAsync(id, cancellationToken);
        if (book is null)
            return NotFound();

        await PopulateEditMetadataAsync(id, cancellationToken);
        return View(new UpdateBookDto(book.Id, book.Title, 0));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Edit(Guid id, UpdateBookDto model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            await PopulateEditMetadataAsync(model.Id, cancellationToken);
            return View(model);
        }

        try
        {
            await _bookService.UpdateAsync(model, cancellationToken);
            TempData["StatusMessage"] = _localizer["BookUpdated"].Value;
            return RedirectToAction(nameof(Details), new { id = model.Id });
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, LocalizeError(ex.Message));
            await PopulateEditMetadataAsync(model.Id, cancellationToken);
            return View(model);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> AdjustStock(
        AdjustStockDto model,
        CancellationToken cancellationToken)
    {
        if (model.BookId == Guid.Empty)
            return BadRequest();

        if (model.Quantity <= 0)
        {
            TempData["ErrorMessage"] = _localizer["StockQuantityPositive"].Value;
            return RedirectToAction(nameof(Details), new { id = model.BookId });
        }

        if (string.IsNullOrWhiteSpace(model.Reason))
        {
            TempData["ErrorMessage"] = _localizer["StockReasonRequired"].Value;
            return RedirectToAction(nameof(Details), new { id = model.BookId });
        }

        try
        {
            await _bookService.AdjustStockAsync(model, cancellationToken);
            TempData["StatusMessage"] = _localizer["StockUpdated"].Value;
        }
        catch (DomainException ex)
        {
            TempData["ErrorMessage"] = LocalizeError(ex.Message);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Details), new { id = model.BookId });
    }

    private string LocalizeError(string key)
    {
        var localized = _localizer[key];
        return localized.ResourceNotFound ? key : localized.Value;
    }

    private async Task PopulateLookupsAsync(CancellationToken cancellationToken)
    {
        var authors = await _authorService.GetAllAsync(cancellationToken);
        var categories = await _categoryService.GetAllAsync(cancellationToken);

        ViewBag.Authors = new SelectList(authors, "Id", "Name");
        ViewBag.Categories = new SelectList(categories, "Id", "Name");
    }

    private async Task PopulateEditMetadataAsync(Guid id, CancellationToken cancellationToken)
    {
        var book = await _bookService.GetByIdAsync(id, cancellationToken);
        if (book is null)
            return;

        ViewBag.Isbn = book.Isbn;
        ViewBag.TotalCopies = book.TotalCopies;
        ViewBag.AvailableCopies = book.AvailableCopies;
    }
}