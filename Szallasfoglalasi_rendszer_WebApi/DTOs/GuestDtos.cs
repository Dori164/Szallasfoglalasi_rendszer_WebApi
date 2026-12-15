using System.ComponentModel.DataAnnotations;

namespace Szallasfoglalasi_rendszer_WebApi.DTOs;

public class GuestDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public DateTime RegisteredAt { get; set; }
}

public class CreateGuestDto
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Phone, MaxLength(30)]
    public string? Phone { get; set; }
}

public class UpdateGuestDto : CreateGuestDto
{
}
