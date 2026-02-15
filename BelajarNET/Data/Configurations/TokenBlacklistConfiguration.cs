using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BelajarNET.Models.Entities;

namespace BelajarNET.Data.Configurations;

public class TokenBlacklistConfiguration : IEntityTypeConfiguration<TokenBlacklist>
{
    public void Configure(EntityTypeBuilder<TokenBlacklist> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.Token);

        builder.Property(x => x.Token)
            .IsRequired()
            .HasMaxLength(500);
    }
}
