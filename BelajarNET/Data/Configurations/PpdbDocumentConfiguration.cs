using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BelajarNET.Models.Entities;

namespace BelajarNET.Data.Configurations;

public class PpdbDocumentConfiguration : IEntityTypeConfiguration<PpdbDocument>
{
    public void Configure(EntityTypeBuilder<PpdbDocument> builder)
    {
        builder.ToTable("PpdbDocuments");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DocumentType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.FilePath)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.FileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.HasOne(x => x.PpdbRegistration)
            .WithMany(x => x.Documents)
            .HasForeignKey(x => x.PpdbRegistrationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
