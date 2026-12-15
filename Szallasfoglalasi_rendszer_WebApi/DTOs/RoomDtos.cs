using System.ComponentModel.DataAnnotations;

namespace Szallasfoglalasi_rendszer_WebApi.DTOs;

public class RoomDto
{
    public int Id { get; set; }
    public int Number { get; set; }
    public int Floor { get; set; }
    public int RoomTypeId { get; set; }
    public string? RoomTypeName { get; set; }
    public bool IsActive { get; set; }
}

public class CreateRoomDto
{
    [Range(1, int.MaxValue)]
    public int Number { get; set; }

    public int Floor { get; set; }

    [Range(1, int.MaxValue)]
    public int RoomTypeId { get; set; }

    public bool IsActive { get; set; } = true;
}

public class UpdateRoomDto : CreateRoomDto
{
}

public class RoomSearchDto
{
    public int Id { get; set; }
    public int Number { get; set; }
    public int Floor { get; set; }
    public string RoomTypeName { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int PricePerNight { get; set; }
}
