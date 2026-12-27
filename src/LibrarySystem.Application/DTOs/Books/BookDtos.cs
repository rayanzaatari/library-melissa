namespace LibrarySystem.Application.DTOs.Books;

public sealed record BookListItemDto(
    Guid Id,
    string Title,
    string Isbn,
    Guid AuthorId,
    string AuthorName,
    Guid CategoryId,
    string CategoryName,
    int TotalCopies,
    int AvailableCopies);

public sealed record BookDetailsDto(
    Guid Id,
    string Title,
    string Isbn,
    Guid AuthorId,
    string AuthorName,
    Guid CategoryId,
    string CategoryName,
    int TotalCopies,
    int AvailableCopies);

public sealed record CreateBookDto(
    string Title,
    string Isbn,
    Guid AuthorId,
    Guid CategoryId,
    int InitialCopies);

public sealed record UpdateBookDto(
    Guid Id,
    string Title,
    int AdditionalCopies);