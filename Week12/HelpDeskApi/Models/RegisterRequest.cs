using System;
using System.ComponentModel.DataAnnotations;

namespace HelpDeskApi.Models;

public sealed record RegisterRequest
{
    private string _email = string.Empty;
    private string _fullName = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email
    {
        get => _email;
        init => _email = value?.Trim().ToLowerInvariant() ?? string.Empty;
    }

    [Required(ErrorMessage = "Parola zorunludur.")]
    [MinLength(8, ErrorMessage = "Parola en az 8 karakter olmalıdır.")]
    public string Password { get; set; } = string.Empty;

    public string FullName
    {
        get => _fullName;
        init => _fullName = value?.Trim() ?? string.Empty;
    }
}
