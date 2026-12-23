using System.Security.Claims;
using HelpDeskApi.Data;
using HelpDeskApi.Models;
using HelpDeskApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController(TicketService ticketService, UserManager<ApplicationUser> userManager) : ControllerBase
    {
        private string? GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        private bool IsStaff()
        {
            return User.IsInRole(Roles.Admin) ||
                   User.IsInRole(Roles.Agent);
        }

        [HttpGet]
        public async Task<ActionResult<List<TicketResponse>>> GetAll()
        {
            var userId = GetUserId();
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }
            var tickets = await ticketService.GetAllAsync(
                userId,
                IsStaff()
            );

            return Ok(tickets);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TicketResponse>> GetById(int id)
        {
            var userId = GetUserId();
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }
            var ticket = await ticketService.GetByIdAsync(id, userId, IsStaff());

            if (ticket is null)
            {
                return NotFound();
            }

            return Ok(ticket);
        }

        [HttpPost]
        public async Task<ActionResult<TicketResponse>> Create(
            [FromBody] CreateTicketRequest request
        )
        {
            var userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var user = await userManager.FindByIdAsync(userId);

            if (user is null)
            {
                return Unauthorized(new
                {
                    message = "Kullanıcı hesabı artık mevcut değil. Lütfen tekrar giriş yapın."
                });
            }

            try
            {
                var ticket = await ticketService.CreateAsync(
                    request,
                    userId);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = ticket.Id },
                    ticket);
            }
            catch (TooManyOpenTicketsException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: ex.Message);
            }
            catch (DuplicateTicketException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: ex.Message);
            }
        }

        [HttpPut("{id:int}/status")]
        public async Task<ActionResult<TicketResponse>> UpdateStatus(
            int id,
            [FromBody] UpdateTicketStatusRequest request
        )
        {

            var userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var isStaff = IsStaff();

            // Customer yalnızca Closed durumuna geçiş yapabilir.
            if (!isStaff && request.Status != "Closed")
            {
                return Forbid();
            }

            try
            {
                const string userRole = Roles.Agent;

                var ticket = await ticketService.UpdateStatusAsync(id, request.Status,
                userId,
                isStaff);

                if (ticket is null)
                {
                    return NotFound();
                }

                return Ok(ticket);

            }
            catch (TicketForbiddenException)
            {
                return Forbid();
            }
            catch (InvalidStatusTransitionException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: ex.Message
                );
            }
        }


        [HttpPut("{id:int}/assing")]
        [Authorize(Policy = "CanManageTickets")]
        public async Task<ActionResult<TicketResponse>> Assing(int id,
        [FromBody] AssignTicketRequest request)
        {
            try
            {
                var ticket = await ticketService.AssignAsync(id, request.AssignedToId);

                if (ticket is null)
                {
                    return NotFound();
                }

                return Ok(ticket);

            }
            catch (InvalidAssignedAgentException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    detail: ex.Message);
            }
        }

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "CanDeleteTickets")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await ticketService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
