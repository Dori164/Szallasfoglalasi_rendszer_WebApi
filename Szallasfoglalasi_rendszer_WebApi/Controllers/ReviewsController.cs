using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Szallasfoglalasi_rendszer_WebApi.Models;
using Szallasfoglalasi_rendszer_WebApi.Data;
using Szallasfoglalasi_rendszer_WebApi.DTOs;

[Route("api/[controller]")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly SzallasfoglalasDbContext _context;
    public ReviewsController(SzallasfoglalasDbContext context)
    {
        _context = context;
    }

    // GET: api/Review
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReview()
    {
        return await _context.Reviews
            .Select(review => new ReviewDto
            {
                Id = review.Id,
                BookingId = review.BookingId,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt
            })
            .ToListAsync();
    }

    // GET: api/Review/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ReviewDto>> GetReview(int id)
    {
        var review = await _context.Reviews
            .Where(item => item.Id == id)
            .Select(item => new ReviewDto
            {
                Id = item.Id,
                BookingId = item.BookingId,
                Rating = item.Rating,
                Comment = item.Comment,
                CreatedAt = item.CreatedAt
            })
            .FirstOrDefaultAsync();

        if (review == null)
        {
            return NotFound();
        }

        return review;
    }

    // PUT: api/Review/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutReview(int id, UpdateReviewDto dto)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null)
        {
            return NotFound();
        }

        review.Rating = dto.Rating;
        review.Comment = dto.Comment;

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

    // POST: api/Review
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<ReviewDto>> PostReview(CreateReviewDto dto)
    {
        var booking = await _context.Bookings.FindAsync(dto.BookingId);
        if (booking == null)
        {
            return NotFound("A megadott foglalás nem létezik.");
        }

        if (booking.Status != "Kijelentkezett")
        {
            return BadRequest("Értékelés csak kijelentkezett foglaláshoz adható.");
        }

        if (await _context.Reviews.AnyAsync(review => review.BookingId == dto.BookingId))
        {
            return Conflict("Ehhez a foglaláshoz már tartozik értékelés.");
        }

        var review = new Review
        {
            BookingId = dto.BookingId,
            Rating = dto.Rating,
            Comment = dto.Comment,
            CreatedAt = DateTime.UtcNow
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        var result = new ReviewDto
        {
            Id = review.Id,
            BookingId = review.BookingId,
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = review.CreatedAt
        };

        return CreatedAtAction(nameof(GetReview), new { id = review.Id }, result);
    }

    // DELETE: api/Review/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null)
        {
            return NotFound();
        }

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();

        return NoContent();
    }

}
