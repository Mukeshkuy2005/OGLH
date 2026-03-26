using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OGLH.Domain.Entities;

namespace OGLH.Infrastructure.Persistence.Configurations;

public class QuizConfiguration : IEntityTypeConfiguration<Quiz>
{
    public void Configure(EntityTypeBuilder<Quiz> builder)
    {
        builder.HasKey(q => q.Id);
        builder.Property(q => q.Questions);
        builder.Property(q => q.CreatedAt);

        builder.HasOne(q => q.Lesson)
               .WithMany(l => l.Quizzes)
               .HasForeignKey(q => q.LessonId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}