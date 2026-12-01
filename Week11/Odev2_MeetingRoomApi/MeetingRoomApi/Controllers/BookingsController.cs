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
                .FirstOrDefaultAsync(b=> b.Id == id);
            if(booking is null) return NotFound();

            var response = BookingResponse.From(booking);

            return Ok(response);
        }
    }
}
