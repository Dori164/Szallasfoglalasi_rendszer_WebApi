using System.ComponentModel.DataAnnotations;

namespace Szallasfoglalasi_rendszer_WebApi.DTOs;

public class RoomTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int PricePerNight { get; set; }
    public string? Description { get; set; }
}

public class CreateRoomTypeDto
{
    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Range(1, 10)]
    public int Capacity { get; set; }

    [Range(1, int.MaxValue)]
    public int PricePerNight { get; set; }

    public string? Description { get; set; }
}

public class UpdateRoomTypeDto : CreateRoomTypeDto
{
}
