using System;
using HelpDeskApi.Models;

namespace HelpDeskApi.Repositories;

public interface ITicketRepository
{
    Task<List<Ticket>> GetAllAsync(string userId,bool isStaff);

    Task<Ticket?> GetByIdAsync(int id);

    Task<Ticket?> GetByIdForUserAsync(int id,string userId,bool isStaff);

    Task AddAsync(Ticket ticket);

    Task UpdateAsync(int id, Ticket ticket);

    Task DeleteAsync(int id);

    Task<int> CountOpenByUserAsync(string userId);

    Task<bool> ExistsOpenWithTitleAsync(string userId, string title);
}
