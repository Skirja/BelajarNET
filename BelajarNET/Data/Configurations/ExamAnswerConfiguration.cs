using BelajarNET.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BelajarNET.Data.Configurations;

public class ExamAnswerConfiguration : IEntityTypeConfiguration<ExamAnswer>
{
    public void Configure(EntityTypeBuilder<ExamAnswer> builder)
    {
        builder.ToTable("ExamAnswers");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.SelectedOption)
            .HasMaxLength(1);

        builder.Property(e => e.EssayAnswer)
            .HasMaxLength(10000);

        builder.Property(e => e.Score)
            .HasPrecision(5, 2);

        // Foreign keys
        builder.HasOne(e => e.ExamSession)
            .WithMany(x => x.ExamAnswers)
            .HasForeignKey(e => e.ExamSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.ExamQuestion)
            .WithMany(x => x.ExamAnswers)
            .HasForeignKey(e => e.ExamQuestionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.GradedByTeacher)
            .WithMany()
            .HasForeignKey(e => e.GradedByTeacherId)
            .OnDelete(DeleteBehavior.SetNull);

        // Indexes
        builder.HasIndex(e => new { e.ExamSessionId, e.ExamQuestionId });
    }
}
