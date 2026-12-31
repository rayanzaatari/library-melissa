using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Application.DTOs.Books;

public sealed class CreateBookDto
{
    [Required(ErrorMessage = "FieldRequired")]
    public string Title { get; init; } = string.Empty;

    [Required(ErrorMessage = "IsbnRequired")]
    public string Isbn { get; init; } = string.Empty;

    [Required(ErrorMessage = "AuthorRequired")]
    public Guid? AuthorId { get; init; }

    [Required(ErrorMessage = "CategoryRequired")]
    public Guid? CategoryId { get; init; }

    [Range(0, int.MaxValue, ErrorMessage = "InitialCopiesMinZero")]
    public int InitialCopies { get; init; }
}