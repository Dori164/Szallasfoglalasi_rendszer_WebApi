using System.ComponentModel.DataAnnotations;

namespace Szallasfoglalasi_rendszer_WebApi.DTOs;

public class ReviewDto
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateReviewDto
{
    [Range(1, int.MaxValue)]
    public int BookingId { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    public string? Comment { get; set; }
}

public class UpdateReviewDto
{
    [Range(1, 5)]
    public int Rating { get; set; }

    public string? Comment { get; set; }
}
