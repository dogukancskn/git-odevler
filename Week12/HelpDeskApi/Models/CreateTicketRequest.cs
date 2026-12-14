using System.ComponentModel.DataAnnotations;

namespace HelpDeskApi.Models;

public sealed record CreateTicketRequest
{
    private string _title = string.Empty;
    private string _description = string.Empty;
    private string _category = string.Empty;
    private string? _priority;

    [Required(ErrorMessage = "Başlık alanı zorunludur.")]
    [StringLength(100, MinimumLength = 5,
        ErrorMessage = "Başlık 5-100 karakter arasında olmalıdır.")]
    public string Title
    {
        get => _title;
        init => _title = value?.Trim() ?? string.Empty;
    }

    [Required(ErrorMessage = "Açıklama alanı zorunludur.")]
    [StringLength(1000, MinimumLength = 10,
        ErrorMessage = "Açıklama 10-1000 karakter arasında olmalıdır.")]
    public string Description
    {
        get => _description;
        init => _description = value?.Trim() ?? string.Empty;
    }

    [Required(ErrorMessage = "Kategori alanı zorunludur.")]
    [RegularExpression(
        "^(Network|Hardware|Software|Account|Other)$",
        ErrorMessage = "Kategori Network, Hardware, Software, Account veya Other olmalıdır.")]
    public string Category
    {
        get => _category;
        init => _category = value?.Trim() ?? string.Empty;
    }

    [RegularExpression(
        "^(low|normal|high)$",
        ErrorMessage = "Öncelik low, normal veya high olmalıdır.")]
    public string? Priority
    {
        get => _priority;
        init => _priority = string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim().ToLowerInvariant();
    }
}
