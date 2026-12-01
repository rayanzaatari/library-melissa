using LibrarySystem.Domain.Exceptions;

namespace LibrarySystem.Domain.Entities;

public class Category
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    private Category() { }

    public Category(string name)
    {
        Rename(name);
        Id = Guid.NewGuid();
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Category name cannot be empty.", DomainErrorCodes.InvalidName);

        Name = name.Trim();
    }
}