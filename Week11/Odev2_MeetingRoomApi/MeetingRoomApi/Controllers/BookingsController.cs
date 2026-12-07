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
        public async Task<ActionResult<List<BookingResponse>>> GetAll(
           [FromQuery] BookingFilter filter
        )
        {
            var query = _dbContext.Bookings
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrEmpty(filter.RoomCode))
            {
                query = query.Where(b => b.RoomCode == filter.RoomCode);
            }

            if (filter.BookingDate.HasValue)
            {
                query = query.Where(b => b.BookingDate == filter.BookingDate.Value);
            }

            if (filter.MinAttendees.HasValue)
            {
                query = query.Where(
                    b => b.AttendeeCount >= filter.MinAttendees.Value
                );
            }

            var totalCount = await query.CountAsync();

            query = filter.Sort switch
            {
                "date" => query
                    .OrderBy(b => b.BookingDate)
                    .ThenBy(b => b.Id),

                "-date" => query
                    .OrderByDescending(b => b.BookingDate)
                    .ThenBy(b => b.Id),

                "start" => query
                    .OrderBy(b => b.StartTime)
                    .ThenBy(b => b.Id),

                "-start" => query
                    .OrderByDescending(b => b.StartTime)
                    .ThenBy(b => b.Id),

                _ => query
                    .OrderBy(b => b.BookingDate)
                    .ThenBy(b => b.Id)
            };

            var bookings = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            var items = bookings
                .Select(BookingResponse.From)
                .ToList();

            var response = new BookingPagedResponse(
                filter.Page,
                filter.PageSize,
                totalCount,
                items
            );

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

            var validationError = ValidateBookingRules(request);
            if (validationError != null)
            {
                return Problem(
                    title: "Geçersiz rezervasyon.",
                    detail: validationError,
                    statusCode: 400
                );
            }

            var hasConflict = await HasBookingConflictAsync(
                request.RoomCode,
                request.BookingDate!.Value,
                request.StartTime!.Value,
                request.EndTime!.Value
            );

            if (hasConflict)
            {
                return Problem(
                    title: "Oda bu saat aralığında dolu.",

                    detail: $"{request.RoomCode} odasında " +
                    $"{request.BookingDate.Value:yyyy-MM-dd} tarihinde " +
                    $"{request.StartTime.Value:HH:mm} - " +
                    $"{request.EndTime.Value:HH:mm} saatleri arasında " +
                    "başka bir rezervasyon bulunmaktadır.",

                    statusCode: 409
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

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, BookingRequest request)
        {
            var booking = await _dbContext.Bookings
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
            {
                return NotFound();
            }

            var validationError = ValidateBookingRules(request);
            if (validationError != null)
            {
                return Problem(
                    title: "Geçersiz rezervasyon.",
                    detail: validationError,
                    statusCode: 400
                );
            }

            var hasConflict = await HasBookingConflictAsync(
                request.RoomCode,
                request.BookingDate!.Value,
                request.StartTime!.Value,
                request.EndTime!.Value,
                id
            );

            if (hasConflict)
            {
                return Problem(
                    title: "Oda bu saat aralığında dolu.",
                    detail: $"{request.RoomCode} odasında " +
                            $"{request.BookingDate.Value:yyyy-MM-dd} tarihinde " +
                            $"{request.StartTime.Value:HH:mm} - " +
                            $"{request.EndTime.Value:HH:mm} saatleri arasında " +
                            "başka bir rezervasyon bulunmaktadır.",
                    statusCode: 409
                );
            }

            booking.RoomCode = request.RoomCode;
            booking.BookedBy = request.BookedBy;
            booking.ContactEmail = request.ContactEmail;
            booking.BookingDate = request.BookingDate!.Value;
            booking.StartTime = request.StartTime!.Value;
            booking.EndTime = request.EndTime!.Value;
            booking.AttendeeCount = request.AttendeeCount;
            booking.Purpose = request.Purpose;

            await _dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var booking = await _dbContext.Bookings
                .FirstOrDefaultAsync(b => b.Id == id);
            if (booking == null)
            {
                return NotFound();
            }

            _dbContext.Bookings.Remove(booking);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }











        private string? ValidateBookingRules(BookingRequest request)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            if (request.BookingDate!.Value < today)
            {
                return "Geçmiş bir tarihe rezervasyon yapılamaz.";
            }
            if (request.BookingDate.Value > today.AddDays(90))
            {
                return "En fazla 90 gün sonrasına rezervasyon yapılabilir.";
            }

            var startTime = request.StartTime!.Value;
            var endTime = request.EndTime!.Value;

            if ((startTime.Minute != 0 && startTime.Minute != 30) ||
                (endTime.Minute != 0 && endTime.Minute != 30))
            {
                return "Saat yalnızca 00 veya 30 dakikada başlayıp bitebilir.";
            }

            if (startTime < new TimeOnly(8, 0))
            {
                return "Başlangıç saati 08:00'den önce olamaz.";
            }

            if (endTime > new TimeOnly(20, 0))
            {
                return "Bitiş saati 20:00'den sonra olamaz.";
            }

            if (endTime <= startTime)
            {
                return "Bitiş saati başlangıçtan sonra olmalıdır.";
            }

            if (endTime - startTime > TimeSpan.FromHours(4))
            {
                return "Bir rezervasyon en fazla 4 saat sürebilir.";
            }

            // Oda kapasitesi
            int capacity = request.RoomCode[0] switch
            {
                'A' => 6,
                'B' => 12,
                'C' => 20,
                _ => 0
            };

            if (request.AttendeeCount > capacity)
            {
                return $"{request.RoomCode[0]} blokta en fazla {capacity} kişi rezervasyon yapabilir.";
            }

            return null;
        }

        private async Task<bool> HasBookingConflictAsync(
            string roomCode,
            DateOnly bookingDate,
            TimeOnly startTime,
            TimeOnly endTime,
            int? excludeBookingId = null)
        {
            var query = _dbContext.Bookings
                .Where(b =>
                    b.RoomCode == roomCode &&
                    b.BookingDate == bookingDate &&
                    b.StartTime < endTime &&
                    b.EndTime > startTime
                );
            if (excludeBookingId.HasValue)
            {
                query = query.Where(
                    b => b.Id != excludeBookingId.Value
                );
            }

            return await query.AnyAsync();
        }
    }
}
