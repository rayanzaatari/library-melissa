using LibrarySystem.Application.Abstractions.Repositories;
using LibrarySystem.Application.Common;
using LibrarySystem.Application.DTOs.Books;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Exceptions;

namespace LibrarySystem.Application.Services;

public sealed class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IAuthorRepository _authorRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IStockMovementRepository _stockMovementRepository;

    public BookService(
        IBookRepository bookRepository,
        IAuthorRepository authorRepository,
        ICategoryRepository categoryRepository,
        IStockMovementRepository stockMovementRepository)
    {
        _bookRepository = bookRepository;
        _authorRepository = authorRepository;
        _categoryRepository = categoryRepository;
        _stockMovementRepository = stockMovementRepository;
    }

    public async Task<IReadOnlyList<BookListItemDto>> SearchAsync(
        string? search,
        Guid? categoryId,
        CancellationToken cancellationToken = default)
    {
        var books = await _bookRepository.SearchAsync(search, categoryId, cancellationToken);
        return await MapBookListItemsAsync(books, cancellationToken);
    }

    public async Task<PagedResult<BookListItemDto>> SearchPagedAsync(
        string? search,
        Guid? categoryId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var pagedBooks = await _bookRepository.SearchPagedAsync(
            search,
            categoryId,
            pageNumber,
            pageSize,
            cancellationToken);

        var items = await MapBookListItemsAsync(pagedBooks.Items, cancellationToken);

        return new PagedResult<BookListItemDto>(
            items,
            pagedBooks.PageNumber,
            pagedBooks.PageSize,
            pagedBooks.TotalCount);
    }

    public async Task<BookDetailsDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var book = await _bookRepository.GetByIdAsync(id, cancellationToken);
        if (book is null)
            return null;

        var author = await _authorRepository.GetByIdAsync(book.AuthorId, cancellationToken);
        var category = await _categoryRepository.GetByIdAsync(book.CategoryId, cancellationToken);

        return new BookDetailsDto(
            book.Id,
            book.Title,
            book.Isbn,
            book.AuthorId,
            author?.Name ?? string.Empty,
            book.CategoryId,
            category?.Name ?? string.Empty,
            book.TotalCopies,
            book.AvailableCopies);
    }

    public async Task<Guid> CreateAsync(CreateBookDto dto, CancellationToken cancellationToken = default)
    {
        var normalizedIsbn = dto.Isbn.Trim();
        if (string.IsNullOrWhiteSpace(normalizedIsbn))
            throw new DomainException("ISBN cannot be empty.", DomainErrorCodes.DomainError);

        if (dto.InitialCopies < 0)
            throw new DomainException("Initial copies cannot be negative.", DomainErrorCodes.InvalidQuantity);

        if (await _bookRepository.ExistsByIsbnAsync(normalizedIsbn, cancellationToken: cancellationToken))
            throw new DomainException($"A book with ISBN '{normalizedIsbn}' already exists.", DomainErrorCodes.DomainError);

        if (dto.AuthorId is not Guid authorId)
            throw new DomainException("AuthorRequired", DomainErrorCodes.DomainError);

        if (dto.CategoryId is not Guid categoryId)
            throw new DomainException("CategoryRequired", DomainErrorCodes.DomainError);

        var author = await _authorRepository.GetByIdAsync(authorId, cancellationToken)
            ?? throw new KeyNotFoundException($"Author '{authorId}' was not found.");

        var category = await _categoryRepository.GetByIdAsync(categoryId, cancellationToken)
            ?? throw new KeyNotFoundException($"Category '{categoryId}' was not found.");

        var book = new Book(dto.Title, normalizedIsbn, author.Id, category.Id, dto.InitialCopies);
        await _bookRepository.AddAsync(book, cancellationToken);

        if (dto.InitialCopies > 0)
        {
            var movement = new StockMovement(
                book.Id,
                StockMovementType.Added,
                dto.InitialCopies,
                "Initial stock on book creation");
            await _stockMovementRepository.AddAsync(movement, cancellationToken);
        }

        return book.Id;
    }

    public async Task UpdateAsync(UpdateBookDto dto, CancellationToken cancellationToken = default)
    {
        var book = await _bookRepository.GetByIdAsync(dto.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Book '{dto.Id}' was not found.");

        book.Rename(dto.Title);

        if (dto.AdditionalCopies > 0)
            book.AddCopies(dto.AdditionalCopies);
        else if (dto.AdditionalCopies < 0)
            throw new DomainException("Additional copies cannot be negative.", DomainErrorCodes.InvalidQuantity);

        await _bookRepository.UpdateAsync(book, cancellationToken);
    }

    public async Task AdjustStockAsync(AdjustStockDto dto, CancellationToken cancellationToken = default)
    {
        var book = await _bookRepository.GetByIdAsync(dto.BookId, cancellationToken)
            ?? throw new KeyNotFoundException("BookNotFound");

        var isAdd = string.Equals(dto.ActionType, "Add", StringComparison.OrdinalIgnoreCase);
        StockMovementType movementType;
        string formattedReason;

        if (isAdd)
        {
            book.AddCopies(dto.Quantity);
            movementType = StockMovementType.Added;
            formattedReason = $"Added: {dto.Reason.Trim()}";
        }
        else
        {
            movementType = string.Equals(dto.ActionType, "Lost", StringComparison.OrdinalIgnoreCase)
                ? StockMovementType.Lost
                : StockMovementType.Damaged;

            book.RemoveCopies(dto.Quantity, movementType, dto.Reason);
            formattedReason = $"{movementType}: {dto.Reason.Trim()}";
        }

        var movement = new StockMovement(book.Id, movementType, dto.Quantity, formattedReason);
        await _stockMovementRepository.AddAsync(movement, cancellationToken);
        await _bookRepository.UpdateAsync(book, cancellationToken);
    }

    public async Task<IReadOnlyList<StockMovementDto>> GetStockHistoryAsync(Guid bookId, CancellationToken cancellationToken = default)
    {
        var movements = await _stockMovementRepository.GetByBookIdAsync(bookId, cancellationToken);
        return movements
            .Select(m => new StockMovementDto(m.Id, m.BookId, m.QuantityDelta, m.Reason, m.CreatedAtUtc))
            .ToList();
    }

    private async Task<IReadOnlyList<BookListItemDto>> MapBookListItemsAsync(
        IReadOnlyList<Book> books,
        CancellationToken cancellationToken)
    {
        if (books.Count == 0)
            return [];

        var authors = (await _authorRepository.GetAllAsync(cancellationToken))
            .ToDictionary(a => a.Id, a => a.Name);
        var categories = (await _categoryRepository.GetAllAsync(cancellationToken))
            .ToDictionary(c => c.Id, c => c.Name);

        return books
            .Select(b => new BookListItemDto(
                b.Id,
                b.Title,
                b.Isbn,
                b.AuthorId,
                authors.GetValueOrDefault(b.AuthorId, string.Empty),
                b.CategoryId,
                categories.GetValueOrDefault(b.CategoryId, string.Empty),
                b.TotalCopies,
                b.AvailableCopies))
            .ToList();
    }
}