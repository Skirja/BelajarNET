using BelajarNET.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BelajarNET.Data.Configurations;

public class ExamQuestionConfiguration : IEntityTypeConfiguration<ExamQuestion>
{
    public void Configure(EntityTypeBuilder<ExamQuestion> builder)
    {
        builder.ToTable("ExamQuestions");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.OrderIndex)
            .IsRequired();

        // Foreign keys
        builder.HasOne(e => e.Exam)
            .WithMany(x => x.ExamQuestions)
            .HasForeignKey(e => e.ExamId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.QuestionBankItem)
            .WithMany(x => x.ExamQuestions)
            .HasForeignKey(e => e.QuestionBankItemId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(e => new { e.ExamId, e.OrderIndex });
    }
}
