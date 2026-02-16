using BelajarNET.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BelajarNET.Data.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Amount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(p => p.PaymentMethod)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.PaymentDate)
            .IsRequired();

        builder.Property(p => p.Notes)
            .HasMaxLength(1000);

        builder.Property(p => p.ReceivedBy)
            .HasMaxLength(100);

        builder.Property(p => p.ExternalTransactionId)
            .HasMaxLength(100);

        builder.HasOne(p => p.Invoice)
            .WithMany(i => i.Payments)
            .HasForeignKey(p => p.InvoiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => p.InvoiceId)
            .HasDatabaseName("IX_Payment_Invoice");

        builder.HasIndex(p => p.PaymentDate)
            .HasDatabaseName("IX_Payment_Date");

        builder.HasIndex(p => p.ExternalTransactionId)
            .HasDatabaseName("IX_Payment_ExternalTransactionId");

        builder.HasQueryFilter(p => !p.IsDeleted);
    }
}
