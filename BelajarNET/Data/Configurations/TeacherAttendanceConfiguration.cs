using BelajarNET.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BelajarNET.Data.Configurations;

public class TeacherAttendanceConfiguration : IEntityTypeConfiguration<TeacherAttendance>
{
    public void Configure(EntityTypeBuilder<TeacherAttendance> builder)
    {
        builder.ToTable("TeacherAttendances");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Date)
            .IsRequired();

        builder.Property(x => x.CheckInTime)
            .IsRequired(false);

        builder.Property(x => x.CheckOutTime)
            .IsRequired(false);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.PhotoPath)
            .HasMaxLength(500);

        builder.Property(x => x.Notes)
            .HasMaxLength(500);

        // Relationship
        builder.HasOne(x => x.Teacher)
            .WithMany()
            .HasForeignKey(x => x.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        // Index for performance
        builder.HasIndex(x => new { x.TeacherId, x.Date })
            .HasDatabaseName("IX_TeacherAttendances_TeacherId_Date");

        // Unique constraint: satu guru hanya bisa punya satu record per hari
        builder.HasIndex(x => new { x.TeacherId, x.Date })
            .IsUnique()
            .HasDatabaseName("UX_TeacherAttendances_TeacherId_Date");
    }
}
