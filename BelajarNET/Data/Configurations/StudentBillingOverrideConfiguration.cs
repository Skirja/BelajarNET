using BelajarNET.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BelajarNET.Data.Configurations;

public class StudentBillingOverrideConfiguration : IEntityTypeConfiguration<StudentBillingOverride>
{
    public void Configure(EntityTypeBuilder<StudentBillingOverride> builder)
    {
        builder.HasKey(sbo => sbo.Id);

        builder.Property(sbo => sbo.CustomAmount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(sbo => sbo.Reason)
            .HasMaxLength(500);

        builder.HasOne(sbo => sbo.Student)
            .WithMany()
            .HasForeignKey(sbo => sbo.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(sbo => sbo.BillingTemplate)
            .WithMany(bt => bt.StudentBillingOverrides)
            .HasForeignKey(sbo => sbo.BillingTemplateId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(sbo => new { sbo.StudentId, sbo.BillingTemplateId })
            .IsUnique()
            .HasDatabaseName("UX_StudentBillingOverride_Student_Template");

        builder.HasQueryFilter(sbo => !sbo.IsDeleted);
    }
}
