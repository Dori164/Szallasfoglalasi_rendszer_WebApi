using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Szallasfoglalasi_rendszer_WebApi.Models
{
    public class Booking
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Guest ID is required.")]
        [ForeignKey("GuestId")]
        public int GuestId { get; set; }
        [Required(ErrorMessage = "Room ID is required.")]
        [ForeignKey("RoomId")]
        public int RoomId { get; set; }
        [Required(ErrorMessage = "Check-in date is required.")]
        public DateTime CheckIn { get; set; }
        [Required(ErrorMessage = "Check-out date is required.")]

        public DateTime CheckOut { get; set; }
        [Required(ErrorMessage = "Number of guests is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Number of guests must be a positive integer.")]
        public int NumberOfGuests { get; set; }
        [Required(ErrorMessage = "Booking status is required.")]
        public string? Status { get; set; }
        [Required(ErrorMessage = "Total price is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Total price must be a positive integer.")]
        public int TotalPrice { get; set; }
        [Required(ErrorMessage = "Booking creation date is required.")]
        public DateTime CreatedAt { get; set; }
        public Room Room { get; set; }
        public Guest Guest { get; set; }
        public Review Review { get; set; }
    }
}
