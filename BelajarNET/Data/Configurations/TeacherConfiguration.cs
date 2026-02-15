using BelajarNET.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BelajarNET.Data.Configurations;

public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.Property(x => x.Nip)
            .HasMaxLength(50);

        builder.Property(x => x.Nuptk)
            .HasMaxLength(50);

        builder.Property(x => x.FullName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Gender)
            .IsRequired();

        builder.Property(x => x.PlaceOfBirth)
            .HasMaxLength(100);

        builder.Property(x => x.Address)
            .HasMaxLength(500);

        builder.Property(x => x.Phone)
            .HasMaxLength(20);

        builder.Property(x => x.Email)
            .HasMaxLength(256);

        builder.Property(x => x.LastEducation)
            .HasMaxLength(100);

        builder.Property(x => x.EmploymentStatus)
            .HasMaxLength(50);

        builder.Property(x => x.PhotoPath)
            .HasMaxLength(500);

        builder.HasIndex(x => x.Nip)
            .IsUnique()
            .HasFilter("[Nip] IS NOT NULL");

        builder.HasIndex(x => x.UserId)
            .IsUnique();

        builder.HasOne(x => x.User)
            .WithOne()
            .HasForeignKey<Teacher>(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
