using LibrarySystem.Domain.Exceptions;

namespace LibrarySystem.Domain.Entities;

public class Book
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Isbn { get; private set; } = string.Empty;
    public Guid AuthorId { get; private set; }
    public Guid CategoryId { get; private set; }
    public int TotalCopies { get; private set; }
    public int AvailableCopies { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    private Book() { }

    public Book(string title, string isbn, Guid authorId, Guid categoryId, int initialCopies)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Book title cannot be empty.", DomainErrorCodes.InvalidTitle);

        if (initialCopies < 0)
            throw new DomainException("Initial copies cannot be negative.", DomainErrorCodes.InvalidQuantity);

        Id = Guid.NewGuid();
        Title = title.Trim();
        Isbn = isbn.Trim();
        AuthorId = authorId;
        CategoryId = categoryId;
        TotalCopies = initialCopies;
        AvailableCopies = initialCopies;
    }

    public void Rename(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Book title cannot be empty.", DomainErrorCodes.InvalidTitle);

        Title = title.Trim();
    }

    public void Checkout()
    {
        if (AvailableCopies <= 0)
            throw new DomainException($"No copies available for '{Title}'.", DomainErrorCodes.LoanNoCopies);

        AvailableCopies--;
    }

    public void ReturnCopy()
    {
        if (AvailableCopies >= TotalCopies)
            throw new DomainException("Available copies cannot exceed total copies.", DomainErrorCodes.InvalidQuantity);

        AvailableCopies++;
    }

    public void AddCopies(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Added copy count must be positive.", DomainErrorCodes.InvalidQuantity);

        TotalCopies += quantity;
        AvailableCopies += quantity;
    }

    public int OnLoanCopies => TotalCopies - AvailableCopies;

    public void RemoveCopies(int quantity, StockMovementType type, string reason)
    {
        if (quantity <= 0)
            throw new DomainException("Removed copy count must be positive.", DomainErrorCodes.InvalidQuantity);

        if (type == StockMovementType.Added)
            throw new DomainException("Use AddCopies when adding stock.", DomainErrorCodes.DomainError);

        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("A reason is required to remove copies.", DomainErrorCodes.DomainError);

        if (TotalCopies - quantity < OnLoanCopies)
            throw new DomainException(
                $"Cannot remove {quantity} copies. {OnLoanCopies} copy/copies are currently on loan.",
                DomainErrorCodes.InvalidQuantity);

        TotalCopies -= quantity;
        AvailableCopies -= quantity;
    }
}