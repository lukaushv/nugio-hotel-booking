using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nugios.Domain.Models;

namespace Nugios.Infrastructure.Database.Configurations
{
    public class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.ToTable("Bookings", b =>
            {
                b.HasCheckConstraint("CK_Bookings_CheckInBeforeCheckOut", "[CheckInDate] < [CheckOutDate]");
                b.HasCheckConstraint("CK_Bookings_TotalPrice_NonNegative", "[TotalPrice] >= 0");
                b.HasCheckConstraint("CK_Bookings_Quantity_Positive", "[Quantity] > 0");
                b.HasCheckConstraint("CK_Bookings_CustomerId_Positive", "[CustomerId] > 0");
                b.HasCheckConstraint("CK_Bookings_Currency_EUR", "[Currency] = 'EUR'");

            });



            builder.HasKey(b => b.Id);

            builder.HasOne(b => b.RoomType)
                .WithMany()
                .HasForeignKey(b => new { b.HotelId, b.RoomTypeId})
                .HasPrincipalKey(rt => new { rt.HotelId, rt.Id })
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(b => new { b.HotelId, b.RoomTypeId, b.CheckInDate, b.CheckOutDate });
            builder.HasIndex(b => new { b.CustomerId, b.IdempotencyKey }).IsUnique();

            builder.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);
            builder.Property(b => b.TotalPrice).HasPrecision(12, 2);
            builder.Property(b => b.Currency).HasMaxLength(3);
        }
    }
}
