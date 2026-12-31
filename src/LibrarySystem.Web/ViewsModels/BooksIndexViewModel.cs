using LibrarySystem.Application.Common;
using LibrarySystem.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibrarySystem.Web.ViewModels;

public sealed class BooksIndexViewModel
{
    public required PagedResult<Book> Books { get; init; }
    public string? Search { get; init; }
    public Guid? CategoryId { get; init; }
    public int PageSize { get; init; } = 10;
    public IReadOnlyList<SelectListItem> Categories { get; init; } = [];
}