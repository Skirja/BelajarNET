using BelajarNET.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BelajarNET.Data.Configurations;

public class SliderConfiguration : IEntityTypeConfiguration<Slider>
{
    public void Configure(EntityTypeBuilder<Slider> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Subtitle)
            .HasMaxLength(300);

        builder.Property(x => x.ImagePath)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.LinkUrl)
            .HasMaxLength(500);

        builder.Property(x => x.OrderIndex)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .IsRequired();

        // Index on OrderIndex for sorting
        builder.HasIndex(x => x.OrderIndex)
            .HasDatabaseName("IX_Sliders_OrderIndex");

        // Index on IsActive for filtering active sliders
        builder.HasIndex(x => x.IsActive)
            .HasDatabaseName("IX_Sliders_IsActive");

        // Global query filter for soft delete
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
