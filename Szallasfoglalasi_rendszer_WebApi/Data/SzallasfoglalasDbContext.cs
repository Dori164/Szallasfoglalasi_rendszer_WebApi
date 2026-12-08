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



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ROOMTYPE
            modelBuilder.Entity<RoomType>()
                .HasKey(r => r.Id);

            modelBuilder.Entity<RoomType>()
                .Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<RoomType>()
                .HasIndex(r => r.Name)
                .IsUnique();

            modelBuilder.Entity<RoomType>()
                .Property(r => r.Capacity)
                .IsRequired();

            modelBuilder.Entity<RoomType>()
                .Property(r => r.PricePerNight)
                .IsRequired();

            modelBuilder.Entity<RoomType>()
                .Property(r => r.Description)
                .IsRequired(false);

            modelBuilder.Entity<RoomType>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_RoomType_Capacity",
                        "[Capacity] >= 1 AND [Capacity] <= 10");

                    t.HasCheckConstraint(
                        "CK_RoomType_PricePerNight",
                        "[PricePerNight] > 0");
                });


            // ROOM
            modelBuilder.Entity<Room>()
                .HasKey(r => r.Id);

            modelBuilder.Entity<Room>()
                .Property(r => r.Number)
                .IsRequired();

            modelBuilder.Entity<Room>()
                .HasIndex(r => r.Number)
                .IsUnique();

            modelBuilder.Entity<Room>()
                .Property(r => r.Floor)
                .IsRequired();

            modelBuilder.Entity<Room>()
                .Property(r => r.RoomTypeId)
                .IsRequired();

            modelBuilder.Entity<Room>()
                .Property(r => r.IsActive)
                .IsRequired();

            modelBuilder.Entity<Room>()
                .HasOne(r => r.RoomType)
                .WithMany()
                .HasForeignKey(r => r.RoomTypeId)
                .OnDelete(DeleteBehavior.Restrict);


            // GUEST
            modelBuilder.Entity<Guest>()
                .HasKey(g => g.Id);

            modelBuilder.Entity<Guest>()
                .Property(g => g.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Guest>()
                .Property(g => g.Email)
                .IsRequired();

            modelBuilder.Entity<Guest>()
                .HasIndex(g => g.Email)
                .IsUnique();

            modelBuilder.Entity<Guest>()
                .Property(g => g.Phone)
                .IsRequired(false);

            modelBuilder.Entity<Guest>()
                .Property(g => g.RegisteredAt)
                .IsRequired();


            // BOOKING
            modelBuilder.Entity<Booking>()
                .HasKey(b => b.Id);

            modelBuilder.Entity<Booking>()
                .Property(b => b.GuestId)
                .IsRequired();

            modelBuilder.Entity<Booking>()
                .Property(b => b.RoomId)
                .IsRequired();

            modelBuilder.Entity<Booking>()
                .Property(b => b.CheckIn)
                .IsRequired();

            modelBuilder.Entity<Booking>()
                .Property(b => b.CheckOut)
                .IsRequired();

            modelBuilder.Entity<Booking>()
                .Property(b => b.NumberOfGuests)
                .IsRequired();

            modelBuilder.Entity<Booking>()
                .Property(b => b.Status)
                .IsRequired();

            modelBuilder.Entity<Booking>()
                .Property(b => b.TotalPrice)
                .IsRequired();

            modelBuilder.Entity<Booking>()
                .Property(b => b.CreatedAt)
                .IsRequired();

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Guest)
                .WithMany()
                .HasForeignKey(b => b.GuestId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Booking_CheckOut",
                        "[CheckOut] > [CheckIn]");

                    t.HasCheckConstraint(
                        "CK_Booking_NumberOfGuests",
                        "[NumberOfGuests] >= 1");

                    t.HasCheckConstraint(
                        "CK_Booking_TotalPrice",
                        "[TotalPrice] >= 0");

                    t.HasCheckConstraint(
                        "CK_Booking_Status",
                        "[Status] IN ('Függő', 'Megerősített', 'Bejelentkezett', 'Kijelentkezett', 'Lemondott')");
                });


            // REVIEW
            modelBuilder.Entity<Review>()
                .HasKey(r => r.Id);

            modelBuilder.Entity<Review>()
                .Property(r => r.BookingId)
                .IsRequired();

            modelBuilder.Entity<Review>()
                .HasIndex(r => r.BookingId)
                .IsUnique();

            modelBuilder.Entity<Review>()
                .Property(r => r.Rating)
                .IsRequired();

            modelBuilder.Entity<Review>()
                .Property(r => r.Comment)
                .IsRequired(false);

            modelBuilder.Entity<Review>()
                .Property(r => r.CreatedAt)
                .IsRequired();

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Booking)
                .WithOne()
                .HasForeignKey<Review>(r => r.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Review>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Review_Rating",
                        "[Rating] >= 1 AND [Rating] <= 5");
                });
        }


    }
}
