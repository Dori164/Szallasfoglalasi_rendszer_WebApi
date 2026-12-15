using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Szallasfoglalasi_rendszer_WebApi.Models;
using Szallasfoglalasi_rendszer_WebApi.Data;
using Szallasfoglalasi_rendszer_WebApi.DTOs;

[Route("api/[controller]")]
[ApiController]
public class RoomsController : ControllerBase
{
    private readonly SzallasfoglalasDbContext _context;
    public RoomsController(SzallasfoglalasDbContext context)
    {
        _context = context;
    }

    [HttpGet("search")]
    public async Task<ActionResult<IReadOnlyList<RoomSearchDto>>> Search(
        DateTime? checkIn,
        DateTime? checkOut,
        int? numberOfGuests,
        int? roomTypeId)
    {
        if (!checkIn.HasValue || !checkOut.HasValue || checkOut <= checkIn)
            return BadRequest("Érvényes érkezési és későbbi távozási dátumot kell megadni.");
        if (!numberOfGuests.HasValue || numberOfGuests.Value < 1)
            return BadRequest("A vendégek száma legalább 1.");

        var query = _context.Rooms
            .Where(r => r.IsActive &&
                        r.RoomType.Capacity >= numberOfGuests.Value &&
                        (!roomTypeId.HasValue || r.RoomTypeId == roomTypeId.Value) &&
                        !r.Bookings.Any(b => b.Status != "Lemondott" &&
                                             b.CheckIn < checkOut.Value &&
                                             checkIn.Value < b.CheckOut));

        var result = await query
            .OrderBy(r => r.Floor)
            .ThenBy(r => r.Number)
            .Select(r => new RoomSearchDto
            {
                Id = r.Id,
                Number = r.Number,
                Floor = r.Floor,
                RoomTypeName = r.RoomType.Name!,
                Capacity = r.RoomType.Capacity,
                PricePerNight = r.RoomType.PricePerNight
            })
            .ToListAsync();

        return result;
    }

    // GET: api/Room
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomDto>>> GetRoom()
    {
        return await _context.Rooms
            .Select(room => new RoomDto
            {
                Id = room.Id,
                Number = room.Number,
                Floor = room.Floor,
                RoomTypeId = room.RoomTypeId,
                RoomTypeName = room.RoomType.Name,
                IsActive = room.IsActive
            })
            .ToListAsync();
    }

    // GET: api/Room/5
    [HttpGet("{id}")]
    public async Task<ActionResult<RoomDto>> GetRoom(int id)
    {
        var room = await _context.Rooms
            .Where(item => item.Id == id)
            .Select(item => new RoomDto
            {
                Id = item.Id,
                Number = item.Number,
                Floor = item.Floor,
                RoomTypeId = item.RoomTypeId,
                RoomTypeName = item.RoomType.Name,
                IsActive = item.IsActive
            })
            .FirstOrDefaultAsync();

        if (room == null)
        {
            return NotFound();
        }

        return room;
    }

    // PUT: api/Room/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutRoom(int id, UpdateRoomDto dto)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null)
        {
            return NotFound();
        }

        if (!await _context.RoomTypes.AnyAsync(roomType => roomType.Id == dto.RoomTypeId))
        {
            return BadRequest("A megadott szobatípus nem létezik.");
        }
        if (await _context.Rooms.AnyAsync(r => r.Id != id && r.Number == dto.Number))
            return Conflict("Ezzel a szobaszámmal már létezik szoba.");

        room.Number = dto.Number;
        room.Floor = dto.Floor;
        room.RoomTypeId = dto.RoomTypeId;
        room.IsActive = dto.IsActive;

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

    // POST: api/Room
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<RoomDto>> PostRoom(CreateRoomDto dto)
    {
        if (!await _context.RoomTypes.AnyAsync(roomType => roomType.Id == dto.RoomTypeId))
        {
            return BadRequest("A megadott szobatípus nem létezik.");
        }
        if (await _context.Rooms.AnyAsync(r => r.Number == dto.Number))
            return Conflict("Ezzel a szobaszámmal már létezik szoba.");

        var room = new Room
        {
            Number = dto.Number,
            Floor = dto.Floor,
            RoomTypeId = dto.RoomTypeId,
            IsActive = dto.IsActive
        };

        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();

        var result = new RoomDto
        {
            Id = room.Id,
            Number = room.Number,
            Floor = room.Floor,
            RoomTypeId = room.RoomTypeId,
            IsActive = room.IsActive
        };

        return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, result);
    }

    // DELETE: api/Room/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoom(int id)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null)
        {
            return NotFound();
        }

        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();

        return NoContent();
    }

}
