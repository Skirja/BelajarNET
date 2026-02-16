using BelajarNET.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BelajarNET.Data.Configurations;

public class LateFeeConfigConfiguration : IEntityTypeConfiguration<LateFeeConfig>
{
    public void Configure(EntityTypeBuilder<LateFeeConfig> builder)
    {
        builder.HasKey(lfc => lfc.Id);

        builder.Property(lfc => lfc.IsEnabled)
            .IsRequired();

        builder.Property(lfc => lfc.FeeType)
            .IsRequired();

        builder.Property(lfc => lfc.Amount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(lfc => lfc.MaxFee)
            .HasColumnType("decimal(18,2)");

        builder.HasOne(lfc => lfc.AcademicYear)
            .WithMany()
            .HasForeignKey(lfc => lfc.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(lfc => lfc.AcademicYearId)
            .HasDatabaseName("IX_LateFeeConfig_AcademicYear");

        builder.HasQueryFilter(lfc => !lfc.IsDeleted);
    }
}
