using LibrarySystem.Domain.Exceptions;

namespace LibrarySystem.Domain.Entities;

public class StockMovement
{
    public Guid Id { get; private set; }
    public Guid BookId { get; private set; }
    public StockMovementType Type { get; private set; }
    public int QuantityDelta { get; private set; }
    public string Reason { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }
    public string? PerformedByUserId { get; private set; }

    private StockMovement() { }

    public StockMovement(
        Guid bookId,
        StockMovementType type,
        int quantity,
        string reason,
        string? performedByUserId = null)
    {
        if (bookId == Guid.Empty)
            throw new DomainException("Book ID cannot be empty.", DomainErrorCodes.DomainError);

        if (quantity <= 0)
            throw new DomainException("Stock movement quantity must be positive.", DomainErrorCodes.InvalidQuantity);

        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("A reason is required for every stock movement.", DomainErrorCodes.DomainError);

        Id = Guid.NewGuid();
        BookId = bookId;
        Type = type;
        QuantityDelta = type == StockMovementType.Added ? quantity : -quantity;
        Reason = reason.Trim();
        CreatedAtUtc = DateTime.UtcNow;
        PerformedByUserId = string.IsNullOrWhiteSpace(performedByUserId) ? null : performedByUserId.Trim();
    }
}