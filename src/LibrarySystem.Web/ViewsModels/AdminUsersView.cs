using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.ViewsModels;

public sealed record UserListItemViewModel(
    string Id,
    string FullName,
    string Email,
    IReadOnlyList<string> Roles,
    bool IsActive,
    bool IsCurrentUser);

public sealed class CreateLibrarianViewModel
{
    [Required]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;
}

public sealed class ChangeUserRoleViewModel
{
    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public string NewRole { get; set; } = string.Empty;
}