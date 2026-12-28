using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.ViewModels.Authors;

public sealed class AuthorListItemVm
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
}

public sealed class AuthorFormVm
{
    public Guid? Id { get; init; }

    [Required(ErrorMessage = "NameRequired")]
    [StringLength(150, ErrorMessage = "NameMaxLength")]
    [Display(Name = "Name")]
    public string Name { get; set; } = string.Empty;
}