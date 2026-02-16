using BelajarNET.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BelajarNET.Data.Configurations;

public class SpiritualSocialGradeConfiguration : IEntityTypeConfiguration<SpiritualSocialGrade>
{
    public void Configure(EntityTypeBuilder<SpiritualSocialGrade> builder)
    {
        builder.ToTable("SpiritualSocialGrades");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Type)
            .IsRequired();

        builder.Property(x => x.Grade)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        // Foreign Keys
        builder.HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Semester)
            .WithMany()
            .HasForeignKey(x => x.SemesterId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique constraint: satu siswa hanya boleh punya satu nilai per type (Spiritual/Social) per semester
        builder.HasIndex(x => new { x.StudentId, x.Type, x.SemesterId })
            .IsUnique()
            .HasDatabaseName("UX_SpiritualSocialGrades_Student_Type_Semester");

        // Index for queries
        builder.HasIndex(x => new { x.StudentId, x.SemesterId })
            .HasDatabaseName("IX_SpiritualSocialGrades_Student_Semester");
    }
}
