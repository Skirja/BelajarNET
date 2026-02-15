using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BelajarNET.Models.Entities;

namespace BelajarNET.Data.Configurations;

public class PpdbRegistrationConfiguration : IEntityTypeConfiguration<PpdbRegistration>
{
    public void Configure(EntityTypeBuilder<PpdbRegistration> builder)
    {
        builder.ToTable("PpdbRegistrations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.RegistrationNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.RegistrationNumber)
            .IsUnique();

        builder.Property(x => x.FullName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.PlaceOfBirth)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Address)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.Phone)
            .HasMaxLength(20);

        builder.Property(x => x.ParentName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.ParentPhone)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(x => x.PreviousSchool)
            .HasMaxLength(200);

        builder.Property(x => x.Religion)
            .HasMaxLength(50);

        builder.Property(x => x.RejectionReason)
            .HasMaxLength(500);

        builder.HasOne(x => x.AcademicYear)
            .WithMany()
            .HasForeignKey(x => x.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Documents)
            .WithOne(x => x.PpdbRegistration)
            .HasForeignKey(x => x.PpdbRegistrationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
