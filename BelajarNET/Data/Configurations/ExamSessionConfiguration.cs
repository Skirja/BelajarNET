using BelajarNET.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BelajarNET.Data.Configurations;

public class ExamSessionConfiguration : IEntityTypeConfiguration<ExamSession>
{
    public void Configure(EntityTypeBuilder<ExamSession> builder)
    {
        builder.ToTable("ExamSessions");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Token)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.TotalScore)
            .HasPrecision(6, 2);

        builder.Property(e => e.QuestionOrder)
            .HasMaxLength(5000);

        builder.Property(e => e.OptionOrders)
            .HasMaxLength(5000);

        // Foreign keys
        builder.HasOne(e => e.Exam)
            .WithMany(x => x.ExamSessions)
            .HasForeignKey(e => e.ExamId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Student)
            .WithMany()
            .HasForeignKey(e => e.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(e => e.Token).IsUnique();
        builder.HasIndex(e => new { e.ExamId, e.StudentId });
    }
}
