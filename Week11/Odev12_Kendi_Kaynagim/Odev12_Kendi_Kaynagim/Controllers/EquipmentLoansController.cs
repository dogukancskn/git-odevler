using KendiKaynagim.Data;
using KendiKaynagim.DTOs;
using KendiKaynagim.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KendiKaynagim.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentLoansController(AppDbContext context) : ControllerBase
    {
        private readonly AppDbContext _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EquipmentLoanResponse>>> GetlAll(
            [FromQuery] string? equipmentCode,
            [FromQuery] string? borrowerUnit,
            [FromQuery] bool? isReturned,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string sortBy = "createdAt",
            [FromQuery] bool descending = true
        )
        {
            var query = _context.EquipmentLoans.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(equipmentCode))
            {
                query = query.Where(e => e.EquipmentCode.Contains(equipmentCode));
            }
            if (!string.IsNullOrWhiteSpace(borrowerUnit))
            {
                query = query.Where(e => e.BorrowerUnit.Contains(borrowerUnit));
            }
            if (isReturned.HasValue)
            {
                query = query.Where(x => x.IsReturned == isReturned.Value);
            }

            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 50);

            query = sortBy.ToLowerInvariant() switch
            {
                "borrowdate" => descending
                    ? query.OrderByDescending(x => x.BorrowDate)
                    : query.OrderBy(x => x.BorrowDate),

                _ => descending
                    ? query.OrderByDescending(x => x.CreatedAt)
                    : query.OrderBy(x => x.CreatedAt)
            };

            var loans = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var response = loans.Select(EquipmentLoanResponse.From);

            return Ok(response);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EquipmentLoanResponse>> GetById(int id)
        {
            var loan = await _context.EquipmentLoans
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);
            if (loan is null)
            {
                return NotFound();
            }

            return Ok(EquipmentLoanResponse.From(loan));
        }

        [HttpPost]
        public async Task<ActionResult<EquipmentLoanResponse>> Create(
            [FromBody] EquipmentLoanRequest request,
            [FromHeader(Name = "X-Loan-Channel")] string? loanChannel
        )
        {
            if (string.IsNullOrWhiteSpace(loanChannel))
            {
                return Problem(
                    title: "Geçersiz istek",
                    detail: "X-Loan-Channel alanı zorunludur.",
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            if (request.ReturnDate <= request.BorrowDate)
            {
                return Problem(
                    title: "Geçersiz tarih",
                    detail: "ReturnDate alanı, BorrowDate alanından sonra olmalıdır.",
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var hasConflict = await _context.EquipmentLoans
                .AnyAsync(e =>
                    e.EquipmentCode == request.EquipmentCode &&
                    !e.IsReturned &&
                    e.BorrowDate <= request.ReturnDate!.Value &&
                    e.ReturnDate >= request.BorrowDate!.Value
                );
            if (hasConflict)
            {
                return Problem(
                    title: "Ekipman müsait değil",
                    detail: "Bu ekipman belirtilen tarih aralığında başka bir ödünç verme kaydında bulunmaktadır.",
                    statusCode: StatusCodes.Status409Conflict
                );
            }

            var loan = new EquipmentLoan
            {
                EquipmentCode = request.EquipmentCode,
                EquipmentName = request.EquipmentName,
                BorrowerUnit = request.BorrowerUnit,
                BorrowDate = request.BorrowDate!.Value,
                ReturnDate = request.ReturnDate!.Value,
                Quantity = request.Quantity,
                Purpose = request.Purpose,
                LoanChannel = loanChannel.Trim(),
                CreatedAt = DateTime.UtcNow,
                IsReturned = false
            };

            await _context.EquipmentLoans.AddAsync(loan);
            await _context.SaveChangesAsync();

            var response = EquipmentLoanResponse.From(loan);

            return CreatedAtAction(
                nameof(GetById),
                new { id = loan.Id },
                response
            );
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id,
        [FromBody] EquipmentLoanRequest request)
        {
            var loan = await _context.EquipmentLoans
                .FirstOrDefaultAsync(e => e.Id == id);
            if (loan is null)
            {
                return NotFound();
            }

            if (request.ReturnDate <= request.BorrowDate)
            {
                return Problem(
                    title: "Geçersiz tarih",
                    detail: "ReturnDate alanı, BorrowDate alanından sonra olmalıdır.",
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var hasConflict = await _context.EquipmentLoans.AnyAsync(
                x =>
                x.Id != id &&
                x.EquipmentCode == request.EquipmentCode &&
                !x.IsReturned &&
                x.BorrowDate <= request.ReturnDate!.Value &&
                x.ReturnDate >= request.BorrowDate!.Value
            );

            if (hasConflict)
            {
                return Problem(
                    title: "Ekipman müsait değil",
                    detail: "Bu ekipman belirtilen tarih aralığında başka bir ödünç verme kaydında bulunmaktadır.",
                    statusCode: StatusCodes.Status409Conflict
                );

            }

            loan.EquipmentCode = request.EquipmentCode;
            loan.EquipmentName = request.EquipmentName;
            loan.BorrowerUnit = request.BorrowerUnit;
            loan.BorrowDate = request.BorrowDate!.Value;
            loan.ReturnDate = request.ReturnDate!.Value;
            loan.Quantity = request.Quantity;
            loan.Purpose = request.Purpose;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var loan = await _context.EquipmentLoans
                .FirstOrDefaultAsync(x => x.Id == id);

            if (loan is null)
            {
                return NotFound();
            }

            _context.EquipmentLoans.Remove(loan);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
