namespace LibrarySystem.Application.DTOs.Books;

public sealed record StockMovementDto(
    Guid Id,
    Guid BookId,
    int QuantityDelta,
    string Reason,
    DateTime OccurredAtUtc);

public sealed record AdjustStockDto(
    Guid BookId,
    string ActionType, // "Add", "Damaged", or "Lost"
    int Quantity,
    string Reason);