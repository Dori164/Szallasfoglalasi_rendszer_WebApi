using Microsoft.EntityFrameworkCore;
using Szallasfoglalasi_rendszer_WebApi.Models;

namespace Szallasfoglalasi_rendszer_WebApi.Data
{
    public class SzallasfoglalasDbContext : DbContext
    {
        public SzallasfoglalasDbContext(DbContextOptions<SzallasfoglalasDbContext> options) : base(options)
        {
        }

        public DbSet<Room> Rooms { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<RoomType> RoomTypes { get; set; }
    }
}
