using System;
using HelpDeskApi.Models;
using HelpDeskApi.Repositories;

namespace HelpDeskApi.Services;

public class TicketService(ITicketRepository ticketRepository,
    IPrioritySuggestionService prioritySuggestionService,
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

        string priority;
        if (!string.IsNullOrWhiteSpace(request.Priority))
        {
            priority = request.Priority;
        }
        else
        {
            try
            {
                priority = await prioritySuggestionService
                    .SuggestPriorityAsync(
                        request.Title,
                        request.Description
                    );
                if (priority is not ("low" or "normal" or "high"))
                {
                    logger.LogWarning(
                        "Öneri servisi geçersiz öncelik döndürdü: {Priority}. Normal kullanılacak.",
                        priority);

                    priority = "normal";
                }

            }
            catch (Exception ex)
            {

                logger.LogWarning(
                    ex,
                       "Öncelik öneri servisi başarısız oldu. Normal öncelik kullanılacak."
                );
                priority = "normal";
            }
        }

        var ticket = new Ticket
        {
            Title = request.Title,
            Description = request.Description,
            Category = request.Category,
            Priority = priority,
            Status = "Open",
            CreatedById = userId,
            CreatedAt = DateTime.UtcNow
        };

        await ticketRepository.AddAsync(ticket);

        return TicketResponse.From(ticket);
    }

    public async Task<TicketResponse?> UpdateStatusAsync(
        int id, string newStatus, string userRole
    )
    {
        var ticket = await ticketRepository.GetByIdAsync(id);

        if (ticket is null)
        {
            return null;
        }

        var currentStatus = ticket.Status;

        if (currentStatus == newStatus)
        {
            logger.LogWarning(
                "Ticket {TicketId} zaten {Status} durumunda.",
                id,
                currentStatus
            );

            throw new InvalidStatusTransitionException(currentStatus, newStatus);
        }

        var isValidTransition =
            currentStatus == "Open" &&
            newStatus == "InProgress"
            ||
            currentStatus == "InProgress" &&
            newStatus == "Closed";

        if (!isValidTransition)
        {
            logger.LogWarning(
                "Ticket {TicketId} için geçersiz durum geçişi: {CurrentStatus} -> {NewStatus}",
                id,
                currentStatus,
                newStatus);

            throw new InvalidStatusTransitionException(
                currentStatus,
                newStatus);
        }

        ticket.Status = newStatus;

        if (newStatus == "Closed")
        {
            ticket.ClosedAt = DateTime.UtcNow;
        }

        await ticketRepository.UpdateAsync(id, ticket);

        return TicketResponse.From(ticket);
    }
}
