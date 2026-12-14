namespace HelpDeskApi.Models;

public sealed record TicketResponse(
    int Id,
    string Title,
    string Description,
    string Category,
    string Priority,
    string Status,
    string CreatedBy,
    string? AssignedToId,
    DateTime CreatedAt,
    DateTime? ClosedAt
)
{
    public static TicketResponse From(Ticket ticket)
    {
        return new TicketResponse(
            ticket.Id,
            ticket.Title,
            ticket.Description,
            ticket.Category,
            ticket.Priority,
            ticket.Status,
            ticket.CreatedById,
            ticket.AssignedToId,
            ticket.CreatedAt,
            ticket.ClosedAt
        );
    }
}
