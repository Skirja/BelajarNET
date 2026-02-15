using BelajarNET.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BelajarNET.Data.Configurations;

public class StudentAttendanceConfiguration : IEntityTypeConfiguration<StudentAttendance>
{
    public void Configure(EntityTypeBuilder<StudentAttendance> builder)
    {
        builder.ToTable("StudentAttendances");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Date)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.Notes)
            .HasMaxLength(500);

        // Relationships
        builder.HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Schedule)
            .WithMany()
            .HasForeignKey(x => x.ScheduleId)
            .OnDelete(DeleteBehavior.Restrict);

        // Index for performance (common queries)
        builder.HasIndex(x => new { x.ScheduleId, x.Date })
            .HasDatabaseName("IX_StudentAttendances_ScheduleId_Date");

        builder.HasIndex(x => new { x.StudentId, x.Date })
            .HasDatabaseName("IX_StudentAttendances_StudentId_Date");

        // Unique constraint: satu siswa hanya bisa punya satu record per schedule per tanggal
        builder.HasIndex(x => new { x.StudentId, x.ScheduleId, x.Date })
            .IsUnique()
            .HasDatabaseName("IX_StudentAttendances_StudentId_ScheduleId_Date");
    }
}
