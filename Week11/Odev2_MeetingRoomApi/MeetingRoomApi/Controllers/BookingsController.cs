using MeetingRoomApi.Data;
using MeetingRoomApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MeetingRoomApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly MeetingRoomDbContext _dbContext;

        public BookingsController(MeetingRoomDbContext roomDbContext)
        {
            _dbContext = roomDbContext;
        }

        [HttpGet]
        public async Task<ActionResult<List<BookingResponse>>> GetAll()
        {
            var bookings = await _dbContext.Bookings
                .AsNoTracking()
                .ToListAsync();
            var response = bookings.
                Select(BookingResponse.From)
                .ToList();
            return Ok(response);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<BookingResponse>> GetById(int id)
        {
            var booking = await _dbContext.Bookings
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id);
            if (booking is null) return NotFound();

            var response = BookingResponse.From(booking);

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<BookingResponse>> Create(
            BookingRequest request,
            [FromHeader(Name = "X-Booking-Channel")] string? channel
        )
        {
            channel ??= "web";

            if (channel != "web" && channel != "mobile" && channel != "kiosk")
            {
                return BadRequest(
                     "Geçersiz kanal. web, mobile veya kiosk olmalıdır."
                );
            }

            var booking = new Booking
            {
                RoomCode = request.RoomCode,
                BookedBy = request.BookedBy,
                ContactEmail = request.ContactEmail,
                BookingDate = request.BookingDate!.Value,
                StartTime = request.StartTime!.Value,
                EndTime = request.EndTime!.Value,
                AttendeeCount = request.AttendeeCount,
                Purpose = request.Purpose,
                Channel = channel,
                CreatedAt = DateTime.UtcNow
            };

            await _dbContext.Bookings.AddAsync(booking);
            await _dbContext.SaveChangesAsync();

            var response = BookingResponse.From(booking);

            return CreatedAtAction(
                nameof(GetById),
                new { id = booking.Id },
                response
            );
        }
    }
}
