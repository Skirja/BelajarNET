using BelajarNET.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BelajarNET.Data.Configurations;

public class QuestionBankItemConfiguration : IEntityTypeConfiguration<QuestionBankItem>
{
    public void Configure(EntityTypeBuilder<QuestionBankItem> builder)
    {
        builder.ToTable("QuestionBankItems");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.QuestionText)
            .IsRequired()
            .HasMaxLength(5000);

        builder.Property(e => e.QuestionImagePath)
            .HasMaxLength(500);

        builder.Property(e => e.OptionA)
            .HasMaxLength(1000);

        builder.Property(e => e.OptionB)
            .HasMaxLength(1000);

        builder.Property(e => e.OptionC)
            .HasMaxLength(1000);

        builder.Property(e => e.OptionD)
            .HasMaxLength(1000);

        builder.Property(e => e.OptionE)
            .HasMaxLength(1000);

        builder.Property(e => e.CorrectAnswer)
            .HasMaxLength(1);

        builder.Property(e => e.Points)
            .HasPrecision(5, 2);

        builder.Property(e => e.QuestionType)
            .IsRequired()
            .HasConversion<int>();

        // Foreign keys
        builder.HasOne(e => e.Subject)
            .WithMany()
            .HasForeignKey(e => e.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.CreatedByTeacher)
            .WithMany()
            .HasForeignKey(e => e.CreatedByTeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(e => new { e.SubjectId, e.QuestionType });
    }
}
