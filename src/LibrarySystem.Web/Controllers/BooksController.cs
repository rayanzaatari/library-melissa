using LibrarySystem.Application.Abstractions.Services;
using LibrarySystem.Application.DTOs.Books;
using LibrarySystem.Application.Services;
using LibrarySystem.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace LibrarySystem.Web.Controllers;

public sealed class BooksController : Controller
{
    private readonly IBookService _bookService;
    private readonly IAuthorService _authorService;
    private readonly ICategoryService _categoryService;

    public BooksController(
        IBookService bookService,
        IAuthorService authorService,
        ICategoryService categoryService)
    {
        _bookService = bookService;
        _authorService = authorService;
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search,
        Guid? categoryId,
        CancellationToken cancellationToken)
    {
        var books = await _bookService.SearchAsync(search, categoryId, cancellationToken);
        var categories = await _categoryService.GetAllAsync(cancellationToken);

        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.Categories = new SelectList(categories, "Id", "Name", categoryId);

        return View(books);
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
        return View(new CreateBookDto(string.Empty, string.Empty, Guid.Empty, Guid.Empty, 1));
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
            TempData["StatusMessage"] = "Book created successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateLookupsAsync(cancellationToken);
            return View(model);
        }
        catch (KeyNotFoundException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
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
            TempData["StatusMessage"] = "Book updated successfully.";
            return RedirectToAction(nameof(Details), new { id = model.Id });
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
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
            TempData["ErrorMessage"] = "Quantity must be greater than zero.";
            return RedirectToAction(nameof(Details), new { id = model.BookId });
        }

        if (string.IsNullOrWhiteSpace(model.Reason))
        {
            TempData["ErrorMessage"] = "A reason is required for stock adjustments.";
            return RedirectToAction(nameof(Details), new { id = model.BookId });
        }

        try
        {
            await _bookService.AdjustStockAsync(model, cancellationToken);
            TempData["StatusMessage"] = "Stock updated and movement recorded.";
        }
        catch (DomainException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Details), new { id = model.BookId });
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