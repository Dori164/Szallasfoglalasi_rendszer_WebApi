using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Szallasfoglalasi_rendszer_WebApi.Models
{
    public class Room
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Room number is required.")]
        public int Number { get; set; }
        [Required(ErrorMessage = "Room floor is required.")]
        public int Floor { get; set; }
        [Required(ErrorMessage = "Room type is required.")]
        [ForeignKey("RoomTypeId")]
        public int RoomTypeId { get; set; }
        [Required(ErrorMessage = "Room availability status is required.")]
        public bool IsActive { get; set; }
        public RoomType RoomType { get; set; }
        public List<Booking> Bookings { get; set; }
    }
}
