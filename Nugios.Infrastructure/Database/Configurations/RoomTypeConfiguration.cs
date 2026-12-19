using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nugios.Domain.Models;

namespace Nugios.Infrastructure.Database.Configurations
{
    public class RoomTypeConfiguration : IEntityTypeConfiguration<RoomType>
    {
        public void Configure(EntityTypeBuilder<RoomType> builder)
        {
            builder.ToTable("RoomTypes");

            builder.HasKey(rt => rt.Id);

            builder.Property(rt => rt.Id).ValueGeneratedNever();

            builder.HasOne(rt => rt.Hotel)
                .WithMany()
                .HasForeignKey(rt => rt.HotelId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(rt => rt.Name).HasMaxLength(100);
        }
    }
}
