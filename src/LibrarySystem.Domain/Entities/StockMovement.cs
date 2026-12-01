using LibrarySystem.Domain.Exceptions;

namespace LibrarySystem.Domain.Entities;

public class StockMovement
{
    public Guid Id { get; private set; }
    public Guid BookId { get; private set; }
    public int QuantityDelta { get; private set; }
    public string Reason { get; private set; } = string.Empty;
    public DateTime OccurredAtUtc { get; private set; }

    private StockMovement() { }

    public StockMovement(Guid bookId, int quantityDelta, string reason, DateTime occurredAtUtc)
    {
        if (bookId == Guid.Empty)
            throw new DomainException("Book id is required.", DomainErrorCodes.DomainError);

        if (quantityDelta == 0)
            throw new DomainException("Quantity delta cannot be zero.", DomainErrorCodes.InvalidQuantity);

        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("Reason cannot be empty.", DomainErrorCodes.DomainError);

        Id = Guid.NewGuid();
        BookId = bookId;
        QuantityDelta = quantityDelta;
        Reason = reason.Trim();
        OccurredAtUtc = occurredAtUtc;
    }
}