using BelajarNET.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BelajarNET.Data.Configurations;

public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.HasKey(i => i.Id);

        builder.Property(i => i.InvoiceNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(i => i.Amount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(i => i.PaidAmount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(i => i.LateFee)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(i => i.DueDate)
            .IsRequired();

        builder.Property(i => i.Status)
            .IsRequired();

        builder.Property(i => i.Month);

        builder.Property(i => i.Year)
            .IsRequired();

        builder.HasOne(i => i.Student)
            .WithMany()
            .HasForeignKey(i => i.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.BillingType)
            .WithMany(bt => bt.Invoices)
            .HasForeignKey(i => i.BillingTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.AcademicYear)
            .WithMany()
            .HasForeignKey(i => i.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(i => i.InvoiceNumber)
            .IsUnique()
            .HasDatabaseName("UX_Invoice_Number");

        builder.HasIndex(i => new { i.StudentId, i.BillingTypeId, i.Month, i.Year })
            .HasDatabaseName("IX_Invoice_Student_Type_Period");

        builder.HasIndex(i => new { i.Status, i.DueDate })
            .HasDatabaseName("IX_Invoice_Status_DueDate");

        builder.HasQueryFilter(i => !i.IsDeleted);
    }
}
