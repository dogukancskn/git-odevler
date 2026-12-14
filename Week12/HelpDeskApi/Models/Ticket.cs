using System;
using System.ComponentModel.DataAnnotations;

namespace HelpDeskApi.Models;

public class Ticket
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Category { get; set; } = string.Empty;

    [Required]
    [MaxLength(10)]
    public string Priority { get; set; } = "normal";

    [Required]
    [MaxLength(12)]
    public string Status { get; set; } = "Open";

    [Required]
    public string CreatedById { get; set; } = string.Empty;

    public ApplicationUser? CreatedBy { get; set; }

    public string? AssignedToId { get; set; }

    public ApplicationUser? AssignedTo { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ClosedAt { get; set; }
}
