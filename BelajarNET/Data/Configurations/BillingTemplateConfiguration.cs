using BelajarNET.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BelajarNET.Data.Configurations;

public class BillingTemplateConfiguration : IEntityTypeConfiguration<BillingTemplate>
{
    public void Configure(EntityTypeBuilder<BillingTemplate> builder)
    {
        builder.HasKey(bt => bt.Id);

        builder.Property(bt => bt.Amount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(bt => bt.GradeLevel);

        builder.Property(bt => bt.DueDay);

        builder.HasOne(bt => bt.BillingType)
            .WithMany(b => b.BillingTemplates)
            .HasForeignKey(bt => bt.BillingTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(bt => bt.AcademicYear)
            .WithMany()
            .HasForeignKey(bt => bt.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(bt => new { bt.BillingTypeId, bt.AcademicYearId, bt.GradeLevel })
            .HasDatabaseName("IX_BillingTemplates_Type_Year_Grade");

        builder.HasQueryFilter(bt => !bt.IsDeleted);
    }
}
