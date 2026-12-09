using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Szallasfoglalasi_rendszer_WebApi.Models;
using Szallasfoglalasi_rendszer_WebApi.Data;
using Szallasfoglalasi_rendszer_WebApi.DTOs;

[Route("api/[controller]")]
[ApiController]
public class BookingsController : ControllerBase
{
    private readonly SzallasfoglalasDbContext _context;
    public BookingsController(SzallasfoglalasDbContext context)
    {
        _context = context;
    }

    // GET: api/Booking
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetBooking()
    {
        return await _context.Bookings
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

        var room = await _context.Rooms
            .Include(item => item.RoomType)
            .FirstOrDefaultAsync(item => item.Id == dto.RoomId);

        if (room == null || !await _context.Guests.AnyAsync(guest => guest.Id == dto.GuestId))
        {
            return BadRequest("A megadott vendég vagy szoba nem létezik.");
        }

        if (!room.IsActive || dto.NumberOfGuests > room.RoomType.Capacity)
        {
            return BadRequest("A szoba nem aktív, vagy nem rendelkezik elegendő kapacitással.");
        }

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
        var room = await _context.Rooms
            .Include(item => item.RoomType)
            .FirstOrDefaultAsync(item => item.Id == dto.RoomId);

        if (room == null || !await _context.Guests.AnyAsync(guest => guest.Id == dto.GuestId))
        {
            return BadRequest("A megadott vendég vagy szoba nem létezik.");
        }

        if (!room.IsActive || dto.NumberOfGuests > room.RoomType.Capacity)
        {
            return BadRequest("A szoba nem aktív, vagy nem rendelkezik elegendő kapacitással.");
        }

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

        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();

        return NoContent();
    }

}
