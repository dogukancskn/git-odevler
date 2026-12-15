using System;
using System.ComponentModel.DataAnnotations;

namespace HelpDeskApi.Models;

public class UpdateTicketStatusRequest
{
    [Required(ErrorMessage = "Durum alanı zorunludr.")]
    [RegularExpression(
        "^(Open|InProgress|Closed)$",
        ErrorMessage = "Durum Open, InProgress veya Closed olmalıdır.")]
    public string Status { get; init; } = string.Empty;
}
