using System;
using System.ComponentModel.DataAnnotations;

namespace HelpDeskApi.Models;

public sealed record AssignTicketRequest
{
    [Required(ErrorMessage = "Atanacak kullanıcı ID'si zorunludur.")]
    public string AssignedToId { get; set; } = string.Empty;
}
