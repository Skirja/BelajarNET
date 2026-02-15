using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BelajarNET.Models.Entities;

namespace BelajarNET.Data.Configurations;

public class PpdbQuotaConfiguration : IEntityTypeConfiguration<PpdbQuota>
{
    public void Configure(EntityTypeBuilder<PpdbQuota> builder)
    {
        builder.ToTable("PpdbQuotas");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => new { x.AcademicYearId, x.GradeLevel })
            .IsUnique();

        builder.HasOne(x => x.AcademicYear)
            .WithMany()
            .HasForeignKey(x => x.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
