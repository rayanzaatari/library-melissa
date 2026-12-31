using LibrarySystem.Application.Common;
using LibrarySystem.Application.DTOs.Books;

namespace LibrarySystem.Application.Services;

public interface IBookService
{
    Task<IReadOnlyList<BookListItemDto>> SearchAsync(
        string? search,
        Guid? categoryId,
        CancellationToken cancellationToken = default);

    Task<PagedResult<BookListItemDto>> SearchPagedAsync(
        string? search,
        Guid? categoryId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<BookDetailsDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Guid> CreateAsync(CreateBookDto dto, CancellationToken cancellationToken = default);

    Task UpdateAsync(UpdateBookDto dto, CancellationToken cancellationToken = default);

    Task AdjustStockAsync(AdjustStockDto dto, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<StockMovementDto>> GetStockHistoryAsync(Guid bookId, CancellationToken cancellationToken = default);
}