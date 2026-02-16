using BelajarNET.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BelajarNET.Data.Configurations;

public class LearningMaterialConfiguration : IEntityTypeConfiguration<LearningMaterial>
{
    public void Configure(EntityTypeBuilder<LearningMaterial> builder)
    {
        builder.ToTable("LearningMaterials");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.Description)
            .HasMaxLength(2000);

        builder.Property(e => e.FilePath)
            .HasMaxLength(500);

        builder.Property(e => e.FileName)
            .HasMaxLength(255);

        builder.Property(e => e.ExternalUrl)
            .HasMaxLength(1000);

        builder.Property(e => e.MaterialType)
            .IsRequired()
            .HasConversion<int>();

        // Foreign keys
        builder.HasOne(e => e.Subject)
            .WithMany()
            .HasForeignKey(e => e.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Teacher)
            .WithMany()
            .HasForeignKey(e => e.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.ClassRoom)
            .WithMany()
            .HasForeignKey(e => e.ClassRoomId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Semester)
            .WithMany()
            .HasForeignKey(e => e.SemesterId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(e => new { e.SubjectId, e.ClassRoomId, e.SemesterId });
    }
}
