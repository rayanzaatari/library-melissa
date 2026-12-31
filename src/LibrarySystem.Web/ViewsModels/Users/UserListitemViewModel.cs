namespace LibrarySystem.Web.ViewModels.Users;

public sealed record UserListItemViewModel(
    string Id,
    string FullName,
    string Email,
    IReadOnlyList<string> Roles,
    bool IsActive,
    bool IsCurrentUser);

public sealed class ChangeUserRoleViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string NewRole { get; set; } = string.Empty;
}