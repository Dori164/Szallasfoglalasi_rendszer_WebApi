using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Szallasfoglalasi_rendszer_WebApi.Models;
using Szallasfoglalasi_rendszer_WebApi.Data;
using Szallasfoglalasi_rendszer_WebApi.DTOs;

[Route("api/[controller]")]
[ApiController]
public class RoomTypesController : ControllerBase
{
    private readonly SzallasfoglalasDbContext _context;
    public RoomTypesController(SzallasfoglalasDbContext context)
    {
        _context = context;
    }

    // GET: api/RoomType
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomTypeDto>>> GetRoomType()
    {
        return await _context.RoomTypes
            .Select(roomType => new RoomTypeDto
            {
                Id = roomType.Id,
                Name = roomType.Name!,
                Capacity = roomType.Capacity,
                PricePerNight = roomType.PricePerNight,
                Description = roomType.Description
            })
            .ToListAsync();
    }

    // GET: api/RoomType/5
    [HttpGet("{id}")]
    public async Task<ActionResult<RoomTypeDto>> GetRoomType(int id)
    {
        var roomtype = await _context.RoomTypes
            .Where(roomType => roomType.Id == id)
            .Select(roomType => new RoomTypeDto
            {
                Id = roomType.Id,
                Name = roomType.Name!,
                Capacity = roomType.Capacity,
                PricePerNight = roomType.PricePerNight,
                Description = roomType.Description
            })
            .FirstOrDefaultAsync();

        if (roomtype == null)
        {
            return NotFound();
        }

        return roomtype;
    }

    // PUT: api/RoomType/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutRoomType(int id, UpdateRoomTypeDto dto)
    {
        var roomtype = await _context.RoomTypes.FindAsync(id);
        if (roomtype == null)
        {
            return NotFound();
        }

        if (await _context.RoomTypes.AnyAsync(r => r.Id != id && r.Name == dto.Name))
            return Conflict("Ezzel a névvel már létezik szobatípus.");

        roomtype.Name = dto.Name;
        roomtype.Capacity = dto.Capacity;
        roomtype.PricePerNight = dto.PricePerNight;
        roomtype.Description = dto.Description;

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

    // POST: api/RoomType
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<RoomTypeDto>> PostRoomType(CreateRoomTypeDto dto)
    {
        if (await _context.RoomTypes.AnyAsync(r => r.Name == dto.Name))
            return Conflict("Ezzel a névvel már létezik szobatípus.");
        var roomtype = new RoomType
        {
            Name = dto.Name,
            Capacity = dto.Capacity,
            PricePerNight = dto.PricePerNight,
            Description = dto.Description
        };

        _context.RoomTypes.Add(roomtype);
        await _context.SaveChangesAsync();

        var result = new RoomTypeDto
        {
            Id = roomtype.Id,
            Name = roomtype.Name!,
            Capacity = roomtype.Capacity,
            PricePerNight = roomtype.PricePerNight,
            Description = roomtype.Description
        };

        return CreatedAtAction(nameof(GetRoomType), new { id = roomtype.Id }, result);
    }

    // DELETE: api/RoomType/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoomType(int id)
    {
        var roomtype = await _context.RoomTypes.FindAsync(id);
        if (roomtype == null)
        {
            return NotFound();
        }

        _context.RoomTypes.Remove(roomtype);
        await _context.SaveChangesAsync();

        return NoContent();
    }

}
