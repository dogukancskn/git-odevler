using System;
using HelpDeskApi.Models;
using HelpDeskApi.Repositories;

namespace HelpDeskApi.Services;

public class TicketService(ITicketRepository ticketRepository,
    ILogger<TicketService> logger)
{
    public async Task<List<TicketResponse>> GetAllAsync()
    {
        var tickets = await ticketRepository.GetAllAsync();

        return tickets
            .Select(TicketResponse.From)
            .ToList();
    }

    public async Task<TicketResponse?> GetByIdAsync(int id)
    {
        var ticket = await ticketRepository.GetByIdAsync(id);

        if (ticket is null) return null;

        return TicketResponse.From(ticket);
    }

    public async Task<TicketResponse> CreateAsync(
        CreateTicketRequest request,
        string userId
    )
    {
        var openTicketCount = await ticketRepository.CountOpenByUserAsync(userId);

        if (openTicketCount >= 3)
        {
            logger.LogWarning("Kullanıcı {UserId} yeni talep            oluşturamadı. Açık talep sayısı: {Count}",
                userId,
                openTicketCount);
            throw new TooManyOpenTicketsException();
        }

        var duplicateExists = await ticketRepository.ExistsOpenWithTitleAsync(
            userId,
            request.Title
        );

        if (duplicateExists)
        {
            logger.LogWarning(
                "Kullanıcı {UserId} aynı başlıkta tekrar talep oluşturmayı denedi: {Title}",
                userId,
                request.Title);

            throw new DuplicateTicketException();
        }

        var ticket = new Ticket
        {
            Title = request.Title,
            Description = request.Description,
            Category = request.Category,
            Priority = request.Priority ?? "normal",
            Status = "Open",
            CreatedById = userId,
            CreatedAt = DateTime.UtcNow
        };

        await ticketRepository.AddAsync(ticket);

        return TicketResponse.From(ticket);
    }
}
