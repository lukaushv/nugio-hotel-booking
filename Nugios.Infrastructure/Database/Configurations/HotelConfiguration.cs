using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nugios.Domain.Models;

namespace Nugios.Infrastructure.Database.Configurations
{
    public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
    {
        public void Configure(EntityTypeBuilder<Hotel> builder)
        {
            builder.ToTable("Hotels");

            builder.HasKey(h => h.Id);

            builder.Property(h => h.Id).ValueGeneratedNever();
            builder.Property(h => h.Name).HasMaxLength(200);
            builder.Property(h => h.City).HasMaxLength(100);
        }
    }
}
