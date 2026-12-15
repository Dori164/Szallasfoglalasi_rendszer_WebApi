using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Szallasfoglalasi_rendszer_WebApi.Models
{
    public class RoomType
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Room type name is required.")]
        [MaxLength(50, ErrorMessage = "Room type name cannot exceed 50 characters.")]
        public string? Name { get; set; }
        
        [Required(ErrorMessage = "Room type capacity is required.")]
        [Range(1, 10, ErrorMessage = "Room type capacity must be between 1 and 10.")]
        public int Capacity { get; set; }
        
        [Required(ErrorMessage = "Room type price per night is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Room type price per night must be positive.")]
        public int PricePerNight { get; set; }
        public string? Description { get; set; }
        public List<Room> Rooms { get; set; } = [];
    }
}
