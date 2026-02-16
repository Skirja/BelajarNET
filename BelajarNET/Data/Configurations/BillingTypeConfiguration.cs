using BelajarNET.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BelajarNET.Data.Configurations;

public class BillingTypeConfiguration : IEntityTypeConfiguration<BillingType>
{
    public void Configure(EntityTypeBuilder<BillingType> builder)
    {
        builder.HasKey(bt => bt.Id);

        builder.Property(bt => bt.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(bt => bt.IsRecurring)
            .IsRequired();

        builder.HasIndex(bt => bt.Name);

        builder.HasQueryFilter(bt => !bt.IsDeleted);
    }
}
