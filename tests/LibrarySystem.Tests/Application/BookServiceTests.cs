using LibrarySystem.Application.Abstractions.Repositories;
using LibrarySystem.Application.Common;
using LibrarySystem.Application.DTOs.Books;
using LibrarySystem.Application.Services;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Exceptions;
using Xunit;

namespace LibrarySystem.Tests.Application;

public sealed class BookServiceTests
{
    private static (
        BookService Service,
        InMemoryBookRepository Books,
        InMemoryAuthorRepository Authors,
        InMemoryCategoryRepository Categories,
        InMemoryStockMovementRepository Movements,
        Guid AuthorId,
        Guid CategoryId) CreateSut()
    {
        var books = new InMemoryBookRepository();
        var authors = new InMemoryAuthorRepository();
        var categories = new InMemoryCategoryRepository();
        var movements = new InMemoryStockMovementRepository();

        var author = new Author("Test Author");
        var category = new Category("Fiction");
        authors.Seed(author);
        categories.Seed(category);

        var service = new BookService(books, authors, categories, movements);
        return (service, books, authors, categories, movements, author.Id, category.Id);
    }

    [Fact]
    public async Task CreateAsync_WithInitialCopies_CreatesBookAndLogsStockMovement()
    {
        var (service, books, _, _, movements, authorId, categoryId) = CreateSut();
        var dto = new CreateBookDto
        {
            Title = "Clean Architecture",
            Isbn = "9780134494166",
            AuthorId = authorId,
            CategoryId = categoryId,
            InitialCopies = 3
        };

        var bookId = await service.CreateAsync(dto);

        var saved = await books.GetByIdAsync(bookId);
        Assert.NotNull(saved);
        Assert.Equal(3, saved!.TotalCopies);
        Assert.Equal(3, saved.AvailableCopies);

        var history = await movements.GetByBookIdAsync(bookId);
        var movement = Assert.Single(history);
        Assert.Equal(StockMovementType.Added, movement.Type);
        Assert.Equal(3, movement.QuantityDelta);
    }

    [Fact]
    public async Task CreateAsync_WithZeroInitialCopies_DoesNotLogStockMovement()
    {
        var (service, _, _, _, movements, authorId, categoryId) = CreateSut();
        var dto = new CreateBookDto
        {
            Title = "Draft Book",
            Isbn = "9780132350884",
            AuthorId = authorId,
            CategoryId = categoryId,
            InitialCopies = 0
        };

        var bookId = await service.CreateAsync(dto);

        var history = await movements.GetByBookIdAsync(bookId);
        Assert.Empty(history);
    }

    [Fact]
    public async Task CreateAsync_DuplicateIsbn_ThrowsDomainException()
    {
        var (service, _, _, _, _, authorId, categoryId) = CreateSut();
        var dto = new CreateBookDto
        {
            Title = "Book One",
            Isbn = "1112223334",
            AuthorId = authorId,
            CategoryId = categoryId,
            InitialCopies = 1
        };

        await service.CreateAsync(dto);

        await Assert.ThrowsAsync<DomainException>(() => service.CreateAsync(dto));
    }

    [Fact]
    public async Task AdjustStockAsync_Add_IncrementsCopiesAndLogsPositiveMovement()
    {
        var (service, books, _, _, movements, authorId, categoryId) = CreateSut();
        var bookId = await service.CreateAsync(new CreateBookDto
        {
            Title = "Domain-Driven Design",
            Isbn = "9780321125217",
            AuthorId = authorId,
            CategoryId = categoryId,
            InitialCopies = 2
        });

        await service.AdjustStockAsync(new AdjustStockDto(bookId, "Add", 4, "Restock"));

        var book = await books.GetByIdAsync(bookId);
        Assert.NotNull(book);
        Assert.Equal(6, book!.TotalCopies);
        Assert.Equal(6, book.AvailableCopies);

        var history = await movements.GetByBookIdAsync(bookId);
        Assert.Equal(2, history.Count);
        Assert.Equal(4, history.Last().QuantityDelta);
    }

    [Fact]
    public async Task AdjustStockAsync_DamagedExceedingAvailable_ThrowsDomainException()
    {
        var (service, _, _, _, _, authorId, categoryId) = CreateSut();
        var bookId = await service.CreateAsync(new CreateBookDto
        {
            Title = "Refactoring",
            Isbn = "9780134757599",
            AuthorId = authorId,
            CategoryId = categoryId,
            InitialCopies = 1
        });

        await Assert.ThrowsAsync<DomainException>(() =>
            service.AdjustStockAsync(new AdjustStockDto(bookId, "Damaged", 2, "Water spill")));
    }

    [Fact]
    public async Task AdjustStockAsync_MissingBook_ThrowsKeyNotFoundException()
    {
        var (service, _, _, _, _, _, _) = CreateSut();

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            service.AdjustStockAsync(new AdjustStockDto(Guid.NewGuid(), "Add", 1, "Restock")));
    }

    [Fact]
    public async Task UpdateAsync_NegativeAdditionalCopies_ThrowsDomainException()
    {
        var (service, _, _, _, _, authorId, categoryId) = CreateSut();
        var bookId = await service.CreateAsync(new CreateBookDto
        {
            Title = "Working Effectively",
            Isbn = "9780131177055",
            AuthorId = authorId,
            CategoryId = categoryId,
            InitialCopies = 2
        });

        await Assert.ThrowsAsync<DomainException>(() =>
            service.UpdateAsync(new UpdateBookDto(bookId, "New Title", -1)));
    }

    private sealed class InMemoryBookRepository : IBookRepository
    {
        private readonly Dictionary<Guid, Book> _items = new();

        public Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_items.GetValueOrDefault(id));

        public Task<bool> ExistsByIsbnAsync(string isbn, Guid? excludeBookId = null, CancellationToken cancellationToken = default) =>
            Task.FromResult(_items.Values.Any(b => b.Isbn == isbn && b.Id != excludeBookId));

        public Task<IReadOnlyList<Book>> SearchAsync(string? search, Guid? categoryId, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Book>>(FilterBooks(search, categoryId).ToList());

        public Task<PagedResult<Book>> SearchPagedAsync(
            string? search,
            Guid? categoryId,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            var safePage = Math.Max(1, pageNumber);
            var safeSize = Math.Clamp(pageSize, 1, 100);
            var filtered = FilterBooks(search, categoryId).OrderBy(b => b.Title).ToList();
            var items = filtered.Skip((safePage - 1) * safeSize).Take(safeSize).ToList();
            return Task.FromResult(new PagedResult<Book>(items, safePage, safeSize, filtered.Count));
        }

        public Task<(int TotalBooks, int AvailableCopies)> GetDashboardCountsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult((_items.Count, _items.Values.Sum(b => b.AvailableCopies)));

        public Task AddAsync(Book book, CancellationToken cancellationToken = default)
        {
            _items[book.Id] = book;
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Book book, CancellationToken cancellationToken = default)
        {
            _items[book.Id] = book;
            return Task.CompletedTask;
        }

        private IEnumerable<Book> FilterBooks(string? search, Guid? categoryId)
        {
            var query = _items.Values.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(b =>
                    b.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    b.Isbn.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(b => b.CategoryId == categoryId.Value);
            }

            return query;
        }
    }

    private sealed class InMemoryAuthorRepository : IAuthorRepository
    {
        private readonly Dictionary<Guid, Author> _items = new();

        public void Seed(Author author) => _items[author.Id] = author;

        public Task<Author?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_items.GetValueOrDefault(id));

        public Task<IReadOnlyList<Author>> GetAllAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Author>>(_items.Values.ToList());

        public Task<bool> HasBooksAsync(Guid authorId, CancellationToken cancellationToken = default) =>
            Task.FromResult(false);

        public Task AddAsync(Author author, CancellationToken cancellationToken = default)
        {
            _items[author.Id] = author;
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Author author, CancellationToken cancellationToken = default)
        {
            _items[author.Id] = author;
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Author author, CancellationToken cancellationToken = default)
        {
            _items.Remove(author.Id);
            return Task.CompletedTask;
        }
    }

    private sealed class InMemoryCategoryRepository : ICategoryRepository
    {
        private readonly Dictionary<Guid, Category> _items = new();

        public void Seed(Category category) => _items[category.Id] = category;

        public Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_items.GetValueOrDefault(id));

        public Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Category>>(_items.Values.ToList());

        public Task<bool> HasBooksAsync(Guid categoryId, CancellationToken cancellationToken = default) =>
            Task.FromResult(false);

        public Task AddAsync(Category category, CancellationToken cancellationToken = default)
        {
            _items[category.Id] = category;
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Category category, CancellationToken cancellationToken = default)
        {
            _items[category.Id] = category;
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Category category, CancellationToken cancellationToken = default)
        {
            _items.Remove(category.Id);
            return Task.CompletedTask;
        }
    }

    private sealed class InMemoryStockMovementRepository : IStockMovementRepository
    {
        private readonly List<StockMovement> _items = new();

        public Task AddAsync(StockMovement movement, CancellationToken cancellationToken = default)
        {
            _items.Add(movement);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<StockMovement>> GetByBookIdAsync(Guid bookId, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<StockMovement>>(_items.Where(m => m.BookId == bookId).ToList());
    }
}