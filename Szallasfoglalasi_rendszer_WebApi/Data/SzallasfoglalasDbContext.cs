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
                .WithMany(rt => rt.Rooms)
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
                .Property(g => g.Phone)
                .HasMaxLength(30);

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
                .WithMany(g => g.Bookings)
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
                .WithOne(b => b.Review)
                .HasForeignKey<Review>(r => r.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Review>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Review_Rating",
                        "[Rating] >= 1 AND [Rating] <= 5");
                });

            modelBuilder.Entity<RoomType>().HasData(
                new RoomType { Id = 1, Name = "Egyágyas", Capacity = 1, PricePerNight = 18000, Description = "Csendes egyszemélyes szoba." },
                new RoomType { Id = 2, Name = "Kétágyas", Capacity = 2, PricePerNight = 26000, Description = "Kétágyas standard szoba." },
                new RoomType { Id = 3, Name = "Családi apartman", Capacity = 5, PricePerNight = 42000, Description = "Nagyobb családok számára." });

            modelBuilder.Entity<Room>().HasData(
                new Room { Id = 1, Number = 101, Floor = 1, RoomTypeId = 1, IsActive = true },
                new Room { Id = 2, Number = 102, Floor = 1, RoomTypeId = 1, IsActive = true },
                new Room { Id = 3, Number = 201, Floor = 2, RoomTypeId = 2, IsActive = true },
                new Room { Id = 4, Number = 202, Floor = 2, RoomTypeId = 2, IsActive = true },
                new Room { Id = 5, Number = 203, Floor = 2, RoomTypeId = 2, IsActive = false },
                new Room { Id = 6, Number = 301, Floor = 3, RoomTypeId = 3, IsActive = true },
                new Room { Id = 7, Number = 302, Floor = 3, RoomTypeId = 3, IsActive = true },
                new Room { Id = 8, Number = 303, Floor = 3, RoomTypeId = 3, IsActive = true });

            modelBuilder.Entity<Guest>().HasData(
                new Guest { Id = 1, Name = "Nagy Anna", Email = "anna.nagy@example.com", Phone = "+36 30 123 4501", RegisteredAt = new DateTime(2026, 1, 10, 12, 0, 0, DateTimeKind.Utc) },
                new Guest { Id = 2, Name = "Kovács Péter", Email = "peter.kovacs@example.com", Phone = "+36 30 123 4502", RegisteredAt = new DateTime(2026, 1, 15, 12, 0, 0, DateTimeKind.Utc) },
                new Guest { Id = 3, Name = "Szabó Luca", Email = "luca.szabo@example.com", Phone = "+36 30 123 4503", RegisteredAt = new DateTime(2026, 2, 1, 12, 0, 0, DateTimeKind.Utc) },
                new Guest { Id = 4, Name = "Tóth Bence", Email = "bence.toth@example.com", Phone = "+36 30 123 4504", RegisteredAt = new DateTime(2026, 2, 10, 12, 0, 0, DateTimeKind.Utc) },
                new Guest { Id = 5, Name = "Horváth Dóra", Email = "dora.horvath@example.com", Phone = "+36 30 123 4505", RegisteredAt = new DateTime(2026, 3, 1, 12, 0, 0, DateTimeKind.Utc) });

            modelBuilder.Entity<Booking>().HasData(
                new Booking { Id = 1, GuestId = 1, RoomId = 1, CheckIn = new DateTime(2026, 1, 15), CheckOut = new DateTime(2026, 1, 18), NumberOfGuests = 1, Status = "Kijelentkezett", TotalPrice = 54000, CreatedAt = new DateTime(2026, 1, 10, 12, 0, 0, DateTimeKind.Utc) },
                new Booking { Id = 2, GuestId = 2, RoomId = 3, CheckIn = new DateTime(2026, 2, 5), CheckOut = new DateTime(2026, 2, 8), NumberOfGuests = 2, Status = "Kijelentkezett", TotalPrice = 78000, CreatedAt = new DateTime(2026, 1, 20, 12, 0, 0, DateTimeKind.Utc) },
                new Booking { Id = 3, GuestId = 3, RoomId = 6, CheckIn = new DateTime(2026, 3, 10), CheckOut = new DateTime(2026, 3, 13), NumberOfGuests = 4, Status = "Kijelentkezett", TotalPrice = 126000, CreatedAt = new DateTime(2026, 2, 12, 12, 0, 0, DateTimeKind.Utc) },
                new Booking { Id = 4, GuestId = 4, RoomId = 2, CheckIn = new DateTime(2026, 4, 2), CheckOut = new DateTime(2026, 4, 5), NumberOfGuests = 1, Status = "Bejelentkezett", TotalPrice = 54000, CreatedAt = new DateTime(2026, 3, 1, 12, 0, 0, DateTimeKind.Utc) },
                new Booking { Id = 5, GuestId = 5, RoomId = 4, CheckIn = new DateTime(2026, 4, 10), CheckOut = new DateTime(2026, 4, 12), NumberOfGuests = 2, Status = "Megerősített", TotalPrice = 52000, CreatedAt = new DateTime(2026, 3, 15, 12, 0, 0, DateTimeKind.Utc) },
                new Booking { Id = 6, GuestId = 1, RoomId = 7, CheckIn = new DateTime(2026, 5, 1), CheckOut = new DateTime(2026, 5, 4), NumberOfGuests = 3, Status = "Függő", TotalPrice = 126000, CreatedAt = new DateTime(2026, 3, 20, 12, 0, 0, DateTimeKind.Utc) },
                new Booking { Id = 7, GuestId = 2, RoomId = 8, CheckIn = new DateTime(2026, 5, 10), CheckOut = new DateTime(2026, 5, 14), NumberOfGuests = 5, Status = "Függő", TotalPrice = 168000, CreatedAt = new DateTime(2026, 3, 22, 12, 0, 0, DateTimeKind.Utc) },
                new Booking { Id = 8, GuestId = 3, RoomId = 1, CheckIn = new DateTime(2026, 6, 1), CheckOut = new DateTime(2026, 6, 3), NumberOfGuests = 1, Status = "Megerősített", TotalPrice = 36000, CreatedAt = new DateTime(2026, 4, 1, 12, 0, 0, DateTimeKind.Utc) },
                new Booking { Id = 9, GuestId = 4, RoomId = 3, CheckIn = new DateTime(2026, 6, 15), CheckOut = new DateTime(2026, 6, 18), NumberOfGuests = 2, Status = "Lemondott", TotalPrice = 78000, CreatedAt = new DateTime(2026, 4, 5, 12, 0, 0, DateTimeKind.Utc) },
                new Booking { Id = 10, GuestId = 5, RoomId = 6, CheckIn = new DateTime(2026, 7, 1), CheckOut = new DateTime(2026, 7, 6), NumberOfGuests = 4, Status = "Függő", TotalPrice = 210000, CreatedAt = new DateTime(2026, 4, 10, 12, 0, 0, DateTimeKind.Utc) });

            modelBuilder.Entity<Review>().HasData(
                new Review { Id = 1, BookingId = 1, Rating = 5, Comment = "Nagyon tiszta és nyugodt szoba.", CreatedAt = new DateTime(2026, 1, 19, 12, 0, 0, DateTimeKind.Utc) },
                new Review { Id = 2, BookingId = 2, Rating = 4, Comment = "Kellemes tartózkodás.", CreatedAt = new DateTime(2026, 2, 9, 12, 0, 0, DateTimeKind.Utc) },
                new Review { Id = 3, BookingId = 3, Rating = 5, Comment = "Családnak kiváló volt.", CreatedAt = new DateTime(2026, 3, 14, 12, 0, 0, DateTimeKind.Utc) });
        }


    }
}
