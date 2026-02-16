using BelajarNET.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BelajarNET.Data.Configurations;

public class NewsConfiguration : IEntityTypeConfiguration<News>
{
    public void Configure(EntityTypeBuilder<News> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.Slug)
            .IsRequired()
            .HasMaxLength(350);

        builder.Property(x => x.Content)
            .IsRequired()
            .HasColumnType("TEXT");

        builder.Property(x => x.FeaturedImagePath)
            .HasMaxLength(500);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.PublishedAt);

        // Unique index on Slug
        builder.HasIndex(x => x.Slug)
            .IsUnique()
            .HasDatabaseName("UX_News_Slug");

        // Index on Status and PublishedAt for filtering published news
        builder.HasIndex(x => new { x.Status, x.PublishedAt })
            .HasDatabaseName("IX_News_Status_PublishedAt");

        // Index on CategoryId for filtering by category
        builder.HasIndex(x => x.CategoryId)
            .HasDatabaseName("IX_News_CategoryId");

        // Global query filter for soft delete
        builder.HasQueryFilter(x => !x.IsDeleted);

        // Relationships
        builder.HasOne(x => x.Category)
            .WithMany(x => x.News)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Author)
            .WithMany()
            .HasForeignKey(x => x.AuthorUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
