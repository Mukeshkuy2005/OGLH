using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OGLH.Domain.Entities;

namespace OGLH.Infrastructure.Persistence.Configurations
{
    public class SchoolConfiguration : IEntityTypeConfiguration<School>
    {
        public void Configure(EntityTypeBuilder<School> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(s => s.Location)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(s => s.CreatedAt)
                .IsRequired();

            // Indexes
            builder.HasIndex(s => s.Name);
        }
    }

    public class SchoolSubscriptionConfiguration : IEntityTypeConfiguration<School.Subscription>
    {
        public void Configure(EntityTypeBuilder<School.Subscription> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Type)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(s => s.Status)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(s => s.StartDate)
                .IsRequired();

            builder.Property(s => s.EndDate)
                .IsRequired();

            // Relationships
            builder.HasOne(s => s.School)
                .WithOne(s => s.CurrentSubscription)
                .HasForeignKey<School.Subscription>(s => s.SchoolId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(s => s.SchoolId)
                .IsUnique();
        }
    }

    // ClassConfiguration is defined in ClassConfiguration.cs to avoid duplicate definitions.

    public class ClassJoinCodeConfiguration : IEntityTypeConfiguration<ClassJoinCode>
    {
        public void Configure(EntityTypeBuilder<ClassJoinCode> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Code)
                .IsRequired()
                .HasMaxLength(10);

            builder.Property(c => c.ExpiresAt)
                .IsRequired();

            // Relationships
            builder.HasOne(c => c.Class)
                .WithMany()
                .HasForeignKey(c => c.ClassId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(c => c.Code)
                .IsUnique();
        }
    }
}