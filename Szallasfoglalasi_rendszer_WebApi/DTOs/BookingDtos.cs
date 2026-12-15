using System.ComponentModel.DataAnnotations;

namespace Szallasfoglalasi_rendszer_WebApi.DTOs;

public class BookingDto
{
    public int Id { get; set; }
    public int GuestId { get; set; }
    public int RoomId { get; set; }
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public int NumberOfGuests { get; set; }
    public string Status { get; set; } = string.Empty;
    public int TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateBookingDto : IValidatableObject
{
    [Range(1, int.MaxValue)]
    public int GuestId { get; set; }

    [Range(1, int.MaxValue)]
    public int RoomId { get; set; }

    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }

    [Range(1, int.MaxValue)]
    public int NumberOfGuests { get; set; }

    public string Status { get; set; } = "Függő";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (CheckOut <= CheckIn)
        {
            yield return new ValidationResult(
                "A kijelentkezés dátumának későbbinek kell lennie az érkezés dátumánál.",
                new[] { nameof(CheckIn), nameof(CheckOut) });
        }
    }
}

public class UpdateBookingDto : CreateBookingDto
{
}

public class PagedResultDto<T>
{
    public IReadOnlyList<T> Items { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
}
