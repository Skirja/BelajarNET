using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BelajarNET.Models.Entities;

namespace BelajarNET.Data.Configurations;

public class StudentExtracurricularConfiguration : IEntityTypeConfiguration<StudentExtracurricular>
{
    public void Configure(EntityTypeBuilder<StudentExtracurricular> builder)
    {
        builder.ToTable("StudentExtracurriculars");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Grade)
            .HasMaxLength(10);

        builder.Property(x => x.Description)
            .HasMaxLength(500);

        builder.HasIndex(x => new { x.StudentId, x.ExtracurricularId, x.SemesterId })
            .IsUnique();

        builder.HasOne(x => x.Student)
            .WithMany(x => x.StudentExtracurriculars)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Extracurricular)
            .WithMany(x => x.StudentExtracurriculars)
            .HasForeignKey(x => x.ExtracurricularId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Semester)
            .WithMany()
            .HasForeignKey(x => x.SemesterId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
