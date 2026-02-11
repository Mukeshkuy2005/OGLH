using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OGLH.Domain.Entities;

namespace OGLH.Infrastructure.Persistence.Configurations
{
    public class LeaderboardConfiguration : IEntityTypeConfiguration<Leaderboard>
    {
        public void Configure(EntityTypeBuilder<Leaderboard> builder)
        {
            builder.HasKey(l => l.Id);

            builder.Property(l => l.Score)
                .IsRequired();

            builder.Property(l => l.UpdatedAt)
                .IsRequired();

            // Relationships
            builder.HasOne(l => l.User)
                .WithMany()
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(l => l.Class)
                .WithMany(c => c.LeaderboardEntries)
                .HasForeignKey(l => l.ClassId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(l => new { l.ClassId, l.Score });
            builder.HasIndex(l => new { l.UserId, l.ClassId })
                .IsUnique();
        }
    }

    public class OfflineEventConfiguration : IEntityTypeConfiguration<OfflineEvent>
    {
        public void Configure(EntityTypeBuilder<OfflineEvent> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.EventType)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(e => e.Payload)
                .IsRequired()
                .HasColumnType("jsonb"); // For PostgreSQL

            builder.Property(e => e.CreatedAt)
                .IsRequired();

            // Relationships
            builder.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(e => new { e.UserId, e.EventType, e.CreatedAt });
        }
    }

    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Action)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.Details)
                .IsRequired()
                .HasColumnType("jsonb"); // For PostgreSQL

            builder.Property(a => a.Timestamp)
                .IsRequired();

            // Relationships
            builder.HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(a => a.Timestamp);
            builder.HasIndex(a => new { a.UserId, a.Action });
        }
    }

    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.EnrolledAt)
                .IsRequired();

            // Enrollment.Status was removed from the domain model; keep minimal enrollment mapping

            // Relationships
            builder.HasOne(e => e.Student)
                .WithMany()
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Class)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.ClassId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(e => new { e.StudentId, e.ClassId })
                .IsUnique();
        }
    }
}