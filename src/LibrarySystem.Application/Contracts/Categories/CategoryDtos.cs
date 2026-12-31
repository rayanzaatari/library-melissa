namespace LibrarySystem.Application.Contracts.Categories;

public sealed record CategoryDto(Guid Id, string Name);
public sealed record CreateCategoryDto(string Name);
public sealed record UpdateCategoryDto(Guid Id, string Name);