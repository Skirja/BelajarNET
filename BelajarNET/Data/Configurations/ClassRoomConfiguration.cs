using BelajarNET.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BelajarNET.Data.Configurations;

public class ClassRoomConfiguration : IEntityTypeConfiguration<ClassRoom>
{
    public void Configure(EntityTypeBuilder<ClassRoom> builder)
    {
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.GradeLevel)
            .IsRequired();

        builder.Property(x => x.RoomLocation)
            .HasMaxLength(100);

        builder.Property(x => x.Capacity)
            .IsRequired();

        builder.HasOne(x => x.AcademicYear)
            .WithMany(x => x.ClassRooms)
            .HasForeignKey(x => x.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.HomeroomTeacher)
            .WithMany(x => x.HomeroomClasses)
            .HasForeignKey(x => x.HomeroomTeacherId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
