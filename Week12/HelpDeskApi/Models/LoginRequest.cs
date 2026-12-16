using System.ComponentModel.DataAnnotations;

namespace HelpDeskApi.Models;

public record class LoginRequest
{
    private string _email = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email
    {
        get => _email;
        init => _email = value?.Trim().ToLowerInvariant() ?? string.Empty;
    }

    [Required(ErrorMessage = "Parola zorunludur.")]
    public string Password { get; init; } = string.Empty;
}
