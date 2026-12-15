using HelpDeskApi.Data;
using HelpDeskApi.Models;
using HelpDeskApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController(TicketService ticketService) : ControllerBase
    {
        private const string UserId = "demo-user";

        [HttpGet]
        public async Task<ActionResult<List<TicketResponse>>> GetAll()
        {
            var tickets = await ticketService.GetAllAsync();

            return Ok(tickets);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TicketResponse>> GetById(int id)
        {
            var ticket = await ticketService.GetByIdAsync(id);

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
            try
            {
                var ticket = await ticketService.CreateAsync(request, UserId);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = ticket.Id },
                    ticket
                );
            }
            catch (TooManyOpenTicketsException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: ex.Message
                );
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
            try
            {
                const string userRole = Roles.Agent;

                var ticket = await ticketService.UpdateStatusAsync(id, request.Status,
                userRole);

                if (ticket is null)
                {
                    return NotFound();
                }

                return Ok(ticket);

            }
            catch (InvalidStatusTransitionException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: ex.Message
                );
            }
        }
    }
}
