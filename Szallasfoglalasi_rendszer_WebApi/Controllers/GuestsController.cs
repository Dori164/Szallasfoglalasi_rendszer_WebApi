using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Szallasfoglalasi_rendszer_WebApi.Models;
using Szallasfoglalasi_rendszer_WebApi.Data;
using Szallasfoglalasi_rendszer_WebApi.DTOs;

[Route("api/[controller]")]
[ApiController]
public class GuestsController : ControllerBase
{
    private readonly SzallasfoglalasDbContext _context;
    public GuestsController(SzallasfoglalasDbContext context)
    {
        _context = context;
    }

    // GET: api/Guest
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GuestDto>>> GetGuest()
    {
        return await _context.Guests
            .Select(guest => new GuestDto
            {
                Id = guest.Id,
                Name = guest.Name!,
                Email = guest.Email!,
                Phone = guest.Phone,
                RegisteredAt = guest.RegisteredAt
            })
            .ToListAsync();
    }

    // GET: api/Guest/5
    [HttpGet("{id}")]
    public async Task<ActionResult<GuestDto>> GetGuest(int id)
    {
        var guest = await _context.Guests
            .Where(item => item.Id == id)
            .Select(item => new GuestDto
            {
                Id = item.Id,
                Name = item.Name!,
                Email = item.Email!,
                Phone = item.Phone,
                RegisteredAt = item.RegisteredAt
            })
            .FirstOrDefaultAsync();

        if (guest == null)
        {
            return NotFound();
        }

        return guest;
    }

    // PUT: api/Guest/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutGuest(int id, UpdateGuestDto dto)
    {
        var guest = await _context.Guests.FindAsync(id);
        if (guest == null)
        {
            return NotFound();
        }

        if (await _context.Guests.AnyAsync(item => item.Id != id && item.Email == dto.Email))
        {
            return Conflict("Ezzel az e-mail-címmel már létezik vendég.");
        }

        guest.Name = dto.Name;
        guest.Email = dto.Email;
        guest.Phone = dto.Phone;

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

    // POST: api/Guest
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<GuestDto>> PostGuest(CreateGuestDto dto)
    {
        if (await _context.Guests.AnyAsync(guest => guest.Email == dto.Email))
        {
            return Conflict("Ezzel az e-mail-címmel már létezik vendég.");
        }

        var guest = new Guest
        {
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone,
            RegisteredAt = DateTime.UtcNow
        };

        _context.Guests.Add(guest);
        await _context.SaveChangesAsync();

        var result = new GuestDto
        {
            Id = guest.Id,
            Name = guest.Name!,
            Email = guest.Email!,
            Phone = guest.Phone,
            RegisteredAt = guest.RegisteredAt
        };

        return CreatedAtAction(nameof(GetGuest), new { id = guest.Id }, result);
    }

    // DELETE: api/Guest/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGuest(int id)
    {
        var guest = await _context.Guests.FindAsync(id);
        if (guest == null)
        {
            return NotFound();
        }

        _context.Guests.Remove(guest);
        await _context.SaveChangesAsync();

        return NoContent();
    }

}
