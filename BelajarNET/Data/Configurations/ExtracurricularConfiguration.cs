using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BelajarNET.Models.Entities;

namespace BelajarNET.Data.Configurations;

public class ExtracurricularConfiguration : IEntityTypeConfiguration<Extracurricular>
{
    public void Configure(EntityTypeBuilder<Extracurricular> builder)
    {
        builder.ToTable("Extracurriculars");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Description)
            .HasMaxLength(500);

        builder.HasOne(x => x.SupervisorTeacher)
            .WithMany()
            .HasForeignKey(x => x.SupervisorTeacherId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.AcademicYear)
            .WithMany()
            .HasForeignKey(x => x.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.StudentExtracurriculars)
            .WithOne(x => x.Extracurricular)
            .HasForeignKey(x => x.ExtracurricularId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
