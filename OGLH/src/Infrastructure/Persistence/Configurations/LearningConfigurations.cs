using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OGLH.Domain.Entities;

namespace OGLH.Infrastructure.Persistence.Configurations
{
    public class LessonConfiguration : IEntityTypeConfiguration<Lesson>
    {
        public void Configure(EntityTypeBuilder<Lesson> builder)
        {
            builder.HasKey(l => l.Id);

            builder.Property(l => l.Title)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(l => l.Grade)
                .IsRequired();

            builder.Property(l => l.Subject)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(l => l.Language)
                .IsRequired()
                .HasMaxLength(10);

            builder.Property(l => l.Description)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(l => l.FilePath)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(l => l.CreatedAt)
                .IsRequired();

            // Relationships
            // Lesson has a Creator navigation and CreatedBy foreign key
            builder.HasOne(l => l.Creator)
                .WithMany()
                .HasForeignKey(l => l.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Lesson can have many quizzes
            builder.HasMany(l => l.Quizzes)
                .WithOne(q => q.Lesson)
                .HasForeignKey(q => q.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(l => new { l.Grade, l.Subject, l.Language });
        }
    }

    // Quiz configuration is defined in QuizConfiguration.cs to avoid duplicate definitions.

    public class AssignmentConfiguration : IEntityTypeConfiguration<Assignment>
    {
        public void Configure(EntityTypeBuilder<Assignment> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.AssignedAt)
                .IsRequired();

            // Relationships
            builder.HasOne(a => a.Assigner)
                .WithMany()
                .HasForeignKey(a => a.AssignedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Class)
                .WithMany(c => c.Assignments)
                .HasForeignKey(a => a.ClassId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(a => a.Lesson)
                .WithMany(l => l.Assignments)
                .HasForeignKey(a => a.LessonId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class AssignmentStatusConfiguration : IEntityTypeConfiguration<AssignmentStatus>
    {
        public void Configure(EntityTypeBuilder<AssignmentStatus> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Status)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(s => s.Score)
                .HasPrecision(5, 2);

            builder.Property(s => s.CompletedAt);

            // Relationships
            builder.HasOne(s => s.Assignment)
                .WithMany()
                .HasForeignKey(s => s.AssignmentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(s => s.Student)
                .WithMany()
                .HasForeignKey(s => s.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(s => new { s.AssignmentId, s.StudentId })
                .IsUnique();
        }
    }
}