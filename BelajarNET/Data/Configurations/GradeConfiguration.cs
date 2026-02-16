using BelajarNET.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BelajarNET.Data.Configurations;

public class GradeConfiguration : IEntityTypeConfiguration<Grade>
{
    public void Configure(EntityTypeBuilder<Grade> builder)
    {
        builder.ToTable("Grades");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Score)
            .IsRequired()
            .HasPrecision(5, 2); // Max 999.99

        // Foreign Keys
        builder.HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Subject)
            .WithMany()
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.GradeComponent)
            .WithMany(x => x.Grades)
            .HasForeignKey(x => x.GradeComponentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Semester)
            .WithMany()
            .HasForeignKey(x => x.SemesterId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique constraint: satu siswa hanya boleh punya satu nilai per component per semester
        builder.HasIndex(x => new { x.StudentId, x.GradeComponentId, x.SemesterId })
            .IsUnique()
            .HasDatabaseName("UX_Grades_Student_Component_Semester");

        // Additional indexes for query performance
        builder.HasIndex(x => new { x.StudentId, x.SubjectId, x.SemesterId })
            .HasDatabaseName("IX_Grades_Student_Subject_Semester");

        builder.HasIndex(x => new { x.SubjectId, x.SemesterId })
            .HasDatabaseName("IX_Grades_Subject_Semester");
    }
}
