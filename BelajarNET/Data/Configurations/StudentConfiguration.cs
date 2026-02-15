using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BelajarNET.Models.Entities;

namespace BelajarNET.Data.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Students");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Nis)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.Nis)
            .IsUnique();

        builder.Property(x => x.Nisn)
            .HasMaxLength(50);

        builder.HasIndex(x => x.Nisn)
            .IsUnique()
            .HasFilter("[Nisn] IS NOT NULL");

        builder.Property(x => x.FullName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.PlaceOfBirth)
            .HasMaxLength(100);

        builder.Property(x => x.Religion)
            .HasMaxLength(50);

        builder.Property(x => x.Address)
            .HasMaxLength(500);

        builder.Property(x => x.Phone)
            .HasMaxLength(20);

        builder.Property(x => x.Email)
            .HasMaxLength(256);

        builder.Property(x => x.FatherName)
            .HasMaxLength(200);

        builder.Property(x => x.MotherName)
            .HasMaxLength(200);

        builder.Property(x => x.ParentOccupation)
            .HasMaxLength(100);

        builder.Property(x => x.ParentIncome)
            .HasMaxLength(100);

        builder.Property(x => x.PreviousSchool)
            .HasMaxLength(200);

        builder.Property(x => x.PhotoPath)
            .HasMaxLength(500);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.UserId)
            .IsUnique();

        builder.HasMany(x => x.StudentClassRooms)
            .WithOne(x => x.Student)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.ParentStudents)
            .WithOne(x => x.Student)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.StudentExtracurriculars)
            .WithOne(x => x.Student)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
