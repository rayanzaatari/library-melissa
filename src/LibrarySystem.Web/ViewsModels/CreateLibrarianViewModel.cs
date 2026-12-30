using System.ComponentModel.DataAnnotations;

public sealed class CreateLibrarianViewModel
{
    [Required(ErrorMessage = "FullNameRequired")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "EmailRequired")]
    [EmailAddress(ErrorMessage = "EmailInvalid")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "PasswordRequired")]
    [MinLength(8, ErrorMessage = "PasswordLength")]
    public string Password { get; set; } = string.Empty;
}