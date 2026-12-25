using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.ViewModels.Categories;

public sealed class CategoryListItemVm
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
}

public sealed class CategoryFormVm
{
    public Guid? Id { get; init; }

    [Required(ErrorMessage = "NameRequired")]
    [StringLength(100, ErrorMessage = "NameMaxLength")]
    [Display(Name = "Name")]
    public string Name { get; set; } = string.Empty;
}