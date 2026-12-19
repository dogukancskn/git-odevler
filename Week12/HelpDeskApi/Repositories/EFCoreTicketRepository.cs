using System;
using HelpDeskApi.Data;
using HelpDeskApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskApi.Repositories;

public class EFCoreTicketRepository(HelpDeskDbContext context) : ITicketRepository
{
    public async Task AddAsync(Ticket ticket)
    {
        await context.AddAsync(ticket);

        await context.SaveChangesAsync();

    }

    public async Task<int> CountOpenByUserAsync(string userId)
    {
        return await context.Tickets
            .CountAsync(t =>
                t.CreatedById == userId &&
                t.Status != "Closed"
            );
    }

    public async Task DeleteAsync(int id)
    {
        var ticket = await context.Tickets.FindAsync(id);

        if (ticket is null)
        {
            return;
        }

        context.Tickets.Remove(ticket);

        await context.SaveChangesAsync();
    }

    public async Task<bool> ExistsOpenWithTitleAsync(string userId, string title)
    {
        return await context.Tickets.AnyAsync(t =>
            t.CreatedById == userId &&
            t.Status != "Closed" &&
            t.Title == title
        );
    }

    public async Task<List<Ticket>> GetAllAsync(string userId, bool isStaff)
    {

        var query = context.Tickets.AsNoTracking();

        if (!isStaff)
        {
            query = query.Where(t => t.CreatedById == userId);
        }

        return await query.ToListAsync();

    }

    public async Task<Ticket?> GetByIdAsync(int id)
    {
        return await context.Tickets
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Ticket?> GetByIdForUserAsync(int id, string userId, bool isStaff)
    {
        var query = context.Tickets.AsNoTracking();

        if (!isStaff)
        {
            query = query.Where(t => t.CreatedById == userId);
        }

        return await query.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task UpdateAsync(int id, Ticket ticket)
    {
        if (id != ticket.Id)
        {
            throw new ArgumentException("URL üzerinden gelen ID ile Ticket ID eşleşmiyor.");
        }

        context.Entry(ticket).State = EntityState.Modified;

        await context.SaveChangesAsync();
    }
}
