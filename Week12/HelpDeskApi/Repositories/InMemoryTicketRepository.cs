
using HelpDeskApi.Models;

namespace HelpDeskApi.Repositories;

public class InMemoryTicketRepository : ITicketRepository
{
    private readonly List<Ticket> _tickets = new();

    private int _nextId = 1;

    public Task<List<Ticket>> GetAllAsync(
        string userId,
        bool isStaff)
    {
        var query = _tickets.AsEnumerable();

        if (!isStaff)
        {
            query = query.Where(t => t.CreatedById == userId);
        }

        return Task.FromResult(query.ToList());
    }

    public Task<Ticket?> GetByIdAsync(int id)
    {
        var ticket = _tickets.FirstOrDefault(t => t.Id == id);

        return Task.FromResult(ticket);
    }

    public Task<Ticket?> GetByIdForUserAsync(
        int id,
        string userId,
        bool isStaff)
    {
        var ticket = _tickets.FirstOrDefault(t =>
            t.Id == id &&
            (isStaff || t.CreatedById == userId));

        return Task.FromResult(ticket);
    }

    public Task AddAsync(Ticket ticket)
    {
        ticket.Id = _nextId++;

        _tickets.Add(ticket);

        return Task.CompletedTask;
    }

    public Task UpdateAsync(int id, Ticket ticket)
    {
        var existingTicket = _tickets.FirstOrDefault(t => t.Id == id);

        if (existingTicket is null)
        {
            return Task.CompletedTask;
        }

        existingTicket.Title = ticket.Title;
        existingTicket.Description = ticket.Description;
        existingTicket.Category = ticket.Category;
        existingTicket.Priority = ticket.Priority;
        existingTicket.Status = ticket.Status;
        existingTicket.AssignedToId = ticket.AssignedToId;
        existingTicket.ClosedAt = ticket.ClosedAt;

        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        var ticket = _tickets.FirstOrDefault(t => t.Id == id);

        if (ticket is not null)
        {
            _tickets.Remove(ticket);
        }

        return Task.CompletedTask;
    }

    public Task<int> CountOpenByUserAsync(string userId)
    {
        var count = _tickets.Count(t =>
            t.CreatedById == userId &&
            t.Status != "Closed");

        return Task.FromResult(count);
    }

    public Task<bool> ExistsOpenWithTitleAsync(
        string userId,
        string title)
    {
        var exists = _tickets.Any(t =>
            t.CreatedById == userId &&
            t.Status != "Closed" &&
            string.Equals(
                t.Title,
                title,
                StringComparison.OrdinalIgnoreCase));

        return Task.FromResult(exists);
    }
}
