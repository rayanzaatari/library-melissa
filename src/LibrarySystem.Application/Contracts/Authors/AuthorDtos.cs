namespace LibrarySystem.Application.Contracts.Authors;

public sealed record AuthorDto(Guid Id, string Name);
public sealed record CreateAuthorDto(string Name);
public sealed record UpdateAuthorDto(Guid Id, string Name);