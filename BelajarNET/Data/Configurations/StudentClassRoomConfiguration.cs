using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BelajarNET.Models.Entities;

namespace BelajarNET.Data.Configurations;

public class StudentClassRoomConfiguration : IEntityTypeConfiguration<StudentClassRoom>
{
    public void Configure(EntityTypeBuilder<StudentClassRoom> builder)
    {
        builder.ToTable("StudentClassRooms");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => new { x.StudentId, x.AcademicYearId, x.SemesterId })
            .IsUnique();

        builder.HasOne(x => x.Student)
            .WithMany(x => x.StudentClassRooms)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.ClassRoom)
            .WithMany()
            .HasForeignKey(x => x.ClassRoomId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AcademicYear)
            .WithMany()
            .HasForeignKey(x => x.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Semester)
            .WithMany()
            .HasForeignKey(x => x.SemesterId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
