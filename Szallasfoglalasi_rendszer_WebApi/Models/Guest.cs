using System.ComponentModel.DataAnnotations;

namespace Szallasfoglalasi_rendszer_WebApi.Models
{
    public class Guest
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Guest name is required.")]
        [MaxLength(100, ErrorMessage = "Guest name cannot exceed 100 characters.")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "Guest email is required.")]
        public string? Email { get; set; }
        [Phone]
        [MaxLength(30)]
        public string? Phone { get; set; }
        [Required(ErrorMessage = "Guest's registered date is required.")]
        public DateTime RegisteredAt { get; set; }
        public List<Booking> Bookings { get; set; } = [];
    }
}
