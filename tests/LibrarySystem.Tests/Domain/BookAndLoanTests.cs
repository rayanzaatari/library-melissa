using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Exceptions;
using Xunit;

namespace LibrarySystem.Tests.Domain;

public class BookAndLoanTests
{
    private static Book CreateBook(string title, string isbn, int totalCopies, int availableCopies)
    {
        var book = new Book(title, isbn, Guid.NewGuid(), Guid.NewGuid(), totalCopies);
        while (book.AvailableCopies > availableCopies)
            book.Checkout();
        return book;
    }

    [Fact]
    public void Checkout_Decrements_AvailableCopies()
    {
        var book = CreateBook("Clean Code", "9780132350884", totalCopies: 2, availableCopies: 2);

        book.Checkout();

        Assert.Equal(1, book.AvailableCopies);
    }

    [Fact]
    public void Checkout_When_No_Copies_Throws_DomainException()
    {
        var book = CreateBook("Clean Code", "9780132350884", totalCopies: 1, availableCopies: 0);

        var ex = Assert.Throws<DomainException>(() => book.Checkout());
        Assert.Equal(DomainErrorCodes.LoanNoCopies, ex.Code);
    }

    [Fact]
    public void ReturnCopy_Increments_AvailableCopies()
    {
        var book = CreateBook("Clean Code", "9780132350884", totalCopies: 2, availableCopies: 1);

        book.ReturnCopy();

        Assert.Equal(2, book.AvailableCopies);
    }

    [Fact]
    public void MarkReturned_Twice_Throws_LoanAlreadyReturned()
    {
        var now = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
        var loan = new Loan(Guid.NewGuid(), "borrower-1", now, now.AddDays(14));

        loan.MarkReturned(now.AddDays(2));
        var ex = Assert.Throws<DomainException>(() => loan.MarkReturned(now.AddDays(3)));

        Assert.Equal(DomainErrorCodes.LoanAlreadyReturned, ex.Code);
    }
}