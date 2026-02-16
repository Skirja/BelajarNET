using BelajarNET.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BelajarNET.Data.Configurations;

public class GradeComponentConfiguration : IEntityTypeConfiguration<GradeComponent>
{
    public void Configure(EntityTypeBuilder<GradeComponent> builder)
    {
        builder.ToTable("GradeComponents");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Weight)
            .IsRequired()
            .HasPrecision(5, 2); // Max 999.99

        // Foreign Keys
        builder.HasOne(x => x.Subject)
            .WithMany()
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Semester)
            .WithMany()
            .HasForeignKey(x => x.SemesterId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(x => new { x.SubjectId, x.SemesterId, x.Name })
            .HasDatabaseName("IX_GradeComponents_Subject_Semester_Name");

        builder.HasIndex(x => new { x.SubjectId, x.SemesterId })
            .HasDatabaseName("IX_GradeComponents_Subject_Semester");
    }
}
