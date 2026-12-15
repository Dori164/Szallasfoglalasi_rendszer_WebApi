using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Szallasfoglalasi_rendszer_WebApi.Models;
using Szallasfoglalasi_rendszer_WebApi.Data;
using Szallasfoglalasi_rendszer_WebApi.DTOs;
using Szallasfoglalasi_rendszer_WebApi.Services;

[Route("api/[controller]")]
[ApiController]
public class BookingsController : ControllerBase
{
    private readonly SzallasfoglalasDbContext _context;
    private readonly IBookingRules _rules;
    public BookingsController(SzallasfoglalasDbContext context, IBookingRules rules)
    {
        _context = context;
        _rules = rules;
    }

    // GET: api/Booking
    [HttpGet]
    public async Task<ActionResult<PagedResultDto<BookingDto>>> GetBooking(
        DateTime? from = null,
        DateTime? to = null,
        string? status = null,
        int? guestId = null,
        string sortBy = "CreatedAt",
        bool descending = true,
        int page = 1,
        int pageSize = 10)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
            return BadRequest("A lapozási paraméterek érvénytelenek.");

        var query = _context.Bookings.AsQueryable();
        if (from.HasValue) query = query.Where(b => b.CheckOut >= from.Value);
        if (to.HasValue) query = query.Where(b => b.CheckIn <= to.Value);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(b => b.Status == status);
        if (guestId.HasValue) query = query.Where(b => b.GuestId == guestId.Value);

        var totalCount = await query.CountAsync();
        query = sortBy.ToLowerInvariant() switch
        {
            "checkin" => descending ? query.OrderByDescending(b => b.CheckIn) : query.OrderBy(b => b.CheckIn),
            "checkout" => descending ? query.OrderByDescending(b => b.CheckOut) : query.OrderBy(b => b.CheckOut),
            "totalprice" => descending ? query.OrderByDescending(b => b.TotalPrice) : query.OrderBy(b => b.TotalPrice),
            _ => descending ? query.OrderByDescending(b => b.CreatedAt) : query.OrderBy(b => b.CreatedAt)
        };

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(booking => new BookingDto
            {
                Id = booking.Id,
                GuestId = booking.GuestId,
                RoomId = booking.RoomId,
                CheckIn = booking.CheckIn,
                CheckOut = booking.CheckOut,
                NumberOfGuests = booking.NumberOfGuests,
                Status = booking.Status!,
                TotalPrice = booking.TotalPrice,
                CreatedAt = booking.CreatedAt
            })
            .ToListAsync();

        return new PagedResultDto<BookingDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    // GET: api/Booking/5
    [HttpGet("{id}")]
    public async Task<ActionResult<BookingDto>> GetBooking(int id)
    {
        var booking = await _context.Bookings
            .Where(item => item.Id == id)
            .Select(item => new BookingDto
            {
                Id = item.Id,
                GuestId = item.GuestId,
                RoomId = item.RoomId,
                CheckIn = item.CheckIn,
                CheckOut = item.CheckOut,
                NumberOfGuests = item.NumberOfGuests,
                Status = item.Status!,
                TotalPrice = item.TotalPrice,
                CreatedAt = item.CreatedAt
            })
            .FirstOrDefaultAsync();

        if (booking == null)
        {
            return NotFound();
        }

        return booking;
    }

    // PUT: api/Booking/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutBooking(int id, UpdateBookingDto dto)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
        {
            return NotFound();
        }
        await _rules.ValidateCreateAsync(dto.GuestId, dto.RoomId, dto.CheckIn, dto.CheckOut, dto.NumberOfGuests, id);
        await _rules.ValidateStatusChangeAsync(booking, dto.Status);

        var room = await _context.Rooms.Include(item => item.RoomType).FirstAsync(item => item.Id == dto.RoomId);

        booking.GuestId = dto.GuestId;
        booking.RoomId = dto.RoomId;
        booking.CheckIn = dto.CheckIn;
        booking.CheckOut = dto.CheckOut;
        booking.NumberOfGuests = dto.NumberOfGuests;
        booking.Status = dto.Status;
        booking.TotalPrice = (dto.CheckOut - dto.CheckIn).Days * room.RoomType.PricePerNight;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }

        return NoContent();
    }

    // POST: api/Booking
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<BookingDto>> PostBooking(CreateBookingDto dto)
    {
        await _rules.ValidateCreateAsync(dto.GuestId, dto.RoomId, dto.CheckIn, dto.CheckOut, dto.NumberOfGuests);
        var room = await _context.Rooms.Include(item => item.RoomType).FirstAsync(item => item.Id == dto.RoomId);

        var booking = new Booking
        {
            GuestId = dto.GuestId,
            RoomId = dto.RoomId,
            CheckIn = dto.CheckIn,
            CheckOut = dto.CheckOut,
            NumberOfGuests = dto.NumberOfGuests,
            Status = "Függő",
            TotalPrice = (dto.CheckOut - dto.CheckIn).Days * room.RoomType.PricePerNight,
            CreatedAt = DateTime.UtcNow
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        var result = new BookingDto
        {
            Id = booking.Id,
            GuestId = booking.GuestId,
            RoomId = booking.RoomId,
            CheckIn = booking.CheckIn,
            CheckOut = booking.CheckOut,
            NumberOfGuests = booking.NumberOfGuests,
            Status = booking.Status!,
            TotalPrice = booking.TotalPrice,
            CreatedAt = booking.CreatedAt
        };

        return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, result);
    }

    // DELETE: api/Booking/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBooking(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
        {
            return NotFound();
        }
        if (await _context.Reviews.AnyAsync(r => r.BookingId == id))
            return Conflict("Értékeléssel rendelkező foglalás nem törölhető.");

        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();

        return NoContent();
    }

}
