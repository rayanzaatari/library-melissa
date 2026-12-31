using LibrarySystem.Application.DTOs.Loans;
using LibrarySystem.Application.Services;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Exceptions;
using LibrarySystem.Tests.Fakes;
using Xunit;

namespace LibrarySystem.Tests.Application;

public class LoanServiceTests
{
    private static Book CreateBook(string title, string isbn, int totalCopies, int availableCopies)
    {
        var book = new Book(title, isbn, Guid.NewGuid(), Guid.NewGuid(), totalCopies);
        while (book.AvailableCopies > availableCopies)
            book.Checkout();
        return book;
    }

    private static (LoanService Service, FakeBookRepository Books, FakeLoanRepository Loans, FakeTimeProvider Clock) CreateSut()
    {
        var books = new FakeBookRepository();
        var loans = new FakeLoanRepository();
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 10, 12, 0, 0, TimeSpan.Zero));
        var service = new LoanService(books, loans, clock);
        return (service, books, loans, clock);
    }

    [Fact]
    public async Task IssueAsync_Succeeds_And_Sets_DueDate_From_TimeProvider()
    {
        var (service, books, loans, clock) = CreateSut();
        var borrowerId = Guid.NewGuid();
        var borrowerKey = borrowerId.ToString();
        var book = CreateBook("DDD", "9780321125217", totalCopies: 2, availableCopies: 2);
        books.Seed(book);

        var dto = await service.IssueAsync(new IssueLoanDto
        {
            BookId = book.Id,
            BorrowerId = borrowerId,
            LoanDays = 14
        });

        Assert.Equal(1, book.AvailableCopies);
        Assert.Single(loans.Loans);
        Assert.Equal(clock.GetUtcNow().UtcDateTime.AddDays(14), dto.DueAtUtc);
        Assert.Equal(borrowerKey, loans.Loans[0].BorrowerId);
    }

    [Fact]
    public async Task IssueAsync_Refuses_At_Max_Active_Loans()
    {
        var (service, books, loans, clock) = CreateSut();
        var now = clock.GetUtcNow().UtcDateTime;
        var borrowerId = Guid.NewGuid();
        var borrowerKey = borrowerId.ToString();

        for (var i = 0; i < 3; i++)
        {
            var b = CreateBook($"Book {i}", $"isbn-{i}", totalCopies: 1, availableCopies: 0);
            books.Seed(b);
            loans.Loans.Add(new Loan(b.Id, borrowerKey, now.AddDays(-5), now.AddDays(9)));
        }

        var target = CreateBook("Book 4", "isbn-4", totalCopies: 1, availableCopies: 1);
        books.Seed(target);

        var ex = await Assert.ThrowsAsync<DomainException>(() =>
            service.IssueAsync(new IssueLoanDto
            {
                BookId = target.Id,
                BorrowerId = borrowerId,
                LoanDays = 14
            }));

        Assert.Equal("LoanMaxActiveReached", ex.Message);
    }

    [Fact]
    public async Task IssueAsync_Refuses_Duplicate_Active_Loan()
    {
        var (service, books, loans, clock) = CreateSut();
        var now = clock.GetUtcNow().UtcDateTime;
        var borrowerId = Guid.NewGuid();
        var borrowerKey = borrowerId.ToString();
        var book = CreateBook("CLR via C#", "9780735667457", totalCopies: 2, availableCopies: 1);
        books.Seed(book);
        loans.Loans.Add(new Loan(book.Id, borrowerKey, now.AddDays(-2), now.AddDays(12)));

        var ex = await Assert.ThrowsAsync<DomainException>(() =>
            service.IssueAsync(new IssueLoanDto
            {
                BookId = book.Id,
                BorrowerId = borrowerId,
                LoanDays = 14
            }));

        Assert.Equal("LoanDuplicateBook", ex.Message);
    }

    [Fact]
    public async Task ReturnAsync_Restores_Stock_And_Refuses_Second_Return()
    {
        var (service, books, loans, clock) = CreateSut();
        var now = clock.GetUtcNow().UtcDateTime;
        var book = CreateBook("Refactoring", "9780134757599", totalCopies: 1, availableCopies: 0);
        books.Seed(book);
        var loan = new Loan(book.Id, "user-1", now.AddDays(-10), now.AddDays(4));
        loans.Loans.Add(loan);

        await service.ReturnAsync(loan.Id);
        Assert.Equal(1, book.AvailableCopies);

        var ex = await Assert.ThrowsAsync<DomainException>(() => service.ReturnAsync(loan.Id));
        Assert.Equal(DomainErrorCodes.LoanAlreadyReturned, ex.Code);
        Assert.Equal(1, book.AvailableCopies);
    }

    [Fact]
    public async Task GetOverdueAsync_Returns_Only_Past_Due_Active_Loans()
    {
        var (service, books, loans, clock) = CreateSut();
        var now = clock.GetUtcNow().UtcDateTime;

        var overdueBook = CreateBook("Overdue", "isbn-o", totalCopies: 1, availableCopies: 0);
        var returnedBook = CreateBook("Returned", "isbn-r", totalCopies: 1, availableCopies: 1);
        var activeBook = CreateBook("Active", "isbn-a", totalCopies: 1, availableCopies: 0);
        books.Seed(overdueBook);
        books.Seed(returnedBook);
        books.Seed(activeBook);

        var overdueLoan = new Loan(overdueBook.Id, "u1", now.AddDays(-20), now.AddDays(-2));
        var returnedLoan = new Loan(returnedBook.Id, "u2", now.AddDays(-20), now.AddDays(-2));
        returnedLoan.MarkReturned(now.AddDays(-1));
        var activeLoan = new Loan(activeBook.Id, "u3", now.AddDays(-2), now.AddDays(12));

        loans.Loans.AddRange(new[] { overdueLoan, returnedLoan, activeLoan });

        var result = await service.GetOverdueAsync();

        Assert.Single(result);
        Assert.Equal(overdueLoan.Id, result[0].LoanId);
    }

    [Fact]
    public async Task GetMyLoansAsync_Filters_By_BorrowerId()
    {
        var (service, books, loans, clock) = CreateSut();
        var now = clock.GetUtcNow().UtcDateTime;
        var b1 = CreateBook("B1", "isbn-1", totalCopies: 1, availableCopies: 0);
        var b2 = CreateBook("B2", "isbn-2", totalCopies: 1, availableCopies: 0);
        books.Seed(b1);
        books.Seed(b2);

        loans.Loans.Add(new Loan(b1.Id, "user-a", now.AddDays(-3), now.AddDays(11)));
        loans.Loans.Add(new Loan(b2.Id, "user-b", now.AddDays(-3), now.AddDays(11)));

        var myLoans = await service.GetMyLoansAsync("user-a");

        Assert.Single(myLoans);
        Assert.Equal(b1.Id, myLoans[0].BookId);
    }
}