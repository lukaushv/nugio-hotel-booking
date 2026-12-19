using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nugios.Domain.Models;

namespace Nugios.Infrastructure.Database.Configurations
{
    public class HotelInventoryConfiguration : IEntityTypeConfiguration<HotelInventory>
    {
        public void Configure(EntityTypeBuilder<HotelInventory> builder)
        {
            builder.ToTable("HotelInventory", t =>
            {
                t.HasCheckConstraint("CK_HotelInventory_AvailableRooms_NonNegative", "[AvailableRooms] >= 0");
                t.HasCheckConstraint("CK_HotelInventory_AvailableRooms_Maximum", "[TotalRooms] >= [AvailableRooms]");
                t.HasCheckConstraint("CK_HotelInventory_NightlyRate_NonNegative", "[NightlyRate] >= 0");
            });

            builder.HasKey(hi => new {hi.HotelId, hi.RoomTypeId, hi.StayDate});

            builder.HasOne(hi => hi.RoomType)
                .WithMany()
                .HasForeignKey(hi => new {hi.HotelId, hi.RoomTypeId})
                .HasPrincipalKey(rt => new {rt.HotelId, rt.Id })
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(hi => hi.NightlyRate).HasPrecision(12,2);

        }
    }
}
