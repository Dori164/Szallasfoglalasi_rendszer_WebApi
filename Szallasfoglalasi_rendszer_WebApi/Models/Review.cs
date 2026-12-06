using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Szallasfoglalasi_rendszer_WebApi.Models
{
    public class Review
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Booking ID is required.")]
        [ForeignKey("BookingId")]
        public int BookingId { get; set; }
        [Required(ErrorMessage = "Rating is required.")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; }
        public string? Comment { get; set; }
        [Required(ErrorMessage = "Creation date is required.")]
        public DateTime CreatedAt { get; set; }
        public Booking Booking { get; set; }
    }
}
