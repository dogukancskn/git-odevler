using System;
using HelpDeskApi.Data;
using HelpDeskApi.Models;
using HelpDeskApi.Repositories;
using Microsoft.AspNetCore.Identity;

namespace HelpDeskApi.Services;

public class TicketService(ITicketRepository ticketRepository,
    IPrioritySuggestionService prioritySuggestionService,
    UserManager<ApplicationUser> userManager,
    ILogger<TicketService> logger)
{
    public async Task<List<TicketResponse>> GetAllAsync(string userId,
        bool isStaff)
    {
        var tickets = await ticketRepository.GetAllAsync(userId, isStaff);

        return tickets
            .Select(TicketResponse.From)
            .ToList();
    }

    public async Task<TicketResponse?> AssignAsync(
        int id,
        string assignedToId
    )
    {
        var ticket = await ticketRepository.GetByIdAsync(id);
        if (ticket is null)
        {
            return null;
        }

        var agent = await userManager.FindByIdAsync(assignedToId);
        if (agent is null)
        {
            throw new InvalidAssignedAgentException(
                "Atanacak kullanıcı bulunamadı.");
        }

        var isAgent = await userManager.IsInRoleAsync(agent, Roles.Agent);

        if (!isAgent)
        {
            throw new InvalidAssignedAgentException(
                "Talep yalnızca Agent rolündeki bir kullanıcıya atanabilir.");
        }
        ticket.AssignedToId = agent.Id;

        await ticketRepository.UpdateAsync(id, ticket);
        return TicketResponse.From(ticket);
    }

    public async Task<TicketResponse?> GetByIdAsync(int id, string userId, bool isStaff)
    {
        var ticket = await ticketRepository.GetByIdForUserAsync(id, userId, isStaff);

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
        int id, string newStatus, string userId, bool isStaff
    )
    {
        var ticket = await ticketRepository.GetByIdAsync(id);

        if (ticket is null)
        {
            return null;
        }

        if (!isStaff && ticket.CreatedById != userId)
        {
            return null;
        }
        if (!isStaff && newStatus != "Closed")
        {
            throw new TicketForbiddenException();
        }

        var currentStatus = ticket.Status;

        if (currentStatus == newStatus)
        {

            throw new InvalidStatusTransitionException(currentStatus, newStatus);
        }

        bool isValidTransition;
        if (isStaff)
        {
            isValidTransition =
                (currentStatus == "Open" &&
                 newStatus == "InProgress") ||
                (currentStatus == "InProgress" &&
                 newStatus == "Closed");
        }
        else
        {
            isValidTransition =
                newStatus == "Closed" &&
                (currentStatus == "Open" ||
                 currentStatus == "InProgress");
        }

        if (!isValidTransition)
        {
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

    public async Task<bool> DeleteAsync(int id)
    {
        var ticket = await ticketRepository.GetByIdAsync(id);
        if (ticket is null)
        {
            return false;
        }

        await ticketRepository.DeleteAsync(id);

        return true;
    }
}
