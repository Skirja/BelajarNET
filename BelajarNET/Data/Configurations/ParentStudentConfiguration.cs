using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BelajarNET.Models.Entities;

namespace BelajarNET.Data.Configurations;

public class ParentStudentConfiguration : IEntityTypeConfiguration<ParentStudent>
{
    public void Configure(EntityTypeBuilder<ParentStudent> builder)
    {
        builder.ToTable("ParentStudents");

        builder.HasKey(x => new { x.ParentUserId, x.StudentId });

        builder.HasOne(x => x.ParentUser)
            .WithMany()
            .HasForeignKey(x => x.ParentUserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Student)
            .WithMany(x => x.ParentStudents)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
