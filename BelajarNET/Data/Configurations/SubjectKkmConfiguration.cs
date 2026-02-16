using BelajarNET.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BelajarNET.Data.Configurations;

public class SubjectKkmConfiguration : IEntityTypeConfiguration<SubjectKkm>
{
    public void Configure(EntityTypeBuilder<SubjectKkm> builder)
    {
        builder.ToTable("SubjectKkms");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.KkmValue)
            .IsRequired()
            .HasPrecision(5, 2); // Max 999.99

        // Foreign Keys
        builder.HasOne(x => x.Subject)
            .WithMany()
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AcademicYear)
            .WithMany()
            .HasForeignKey(x => x.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique constraint: satu subject hanya boleh punya satu KKM per academic year
        builder.HasIndex(x => new { x.SubjectId, x.AcademicYearId })
            .IsUnique()
            .HasDatabaseName("UX_SubjectKkms_Subject_AcademicYear");
    }
}
