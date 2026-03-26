using Microsoft.EntityFrameworkCore;
using OGLH.Domain.Entities;

namespace OGLH.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<School> Schools => Set<School>();
    public DbSet<Class> Classes => Set<Class>();
    public DbSet<ClassJoinCode> ClassJoinCodes => Set<ClassJoinCode>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<LessonBundle> LessonBundles => Set<LessonBundle>();
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<AssignmentStatus> AssignmentStatuses => Set<AssignmentStatus>();
    public DbSet<Progress> Progress => Set<Progress>();
    public DbSet<Badge> Badges => Set<Badge>();
    public DbSet<Leaderboard> Leaderboard => Set<Leaderboard>();
    public DbSet<OfflineEvent> OfflineEvents => Set<OfflineEvent>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<School.Subscription> SchoolSubscriptions => Set<School.Subscription>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Apply all configurations from the assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Configure value conversions for enums
        modelBuilder.UseIdentityColumns();
        
        // Configure default datetime values
        var dateTimeProperties = modelBuilder.Model.GetEntityTypes()
            .SelectMany(t => t.GetProperties())
            .Where(p => p.ClrType == typeof(DateTime) || p.ClrType == typeof(DateTime?));

        if (Database.IsRelational())
        {
            // 🕒 PostgreSQL timestamps & defaults
            foreach (var property in dateTimeProperties)
            {
                property.SetColumnType("timestamp without time zone");
                property.SetDefaultValueSql("now()");
            }

            // 🌐 PostgreSQL JSONB for Quiz
            modelBuilder.Entity<Quiz>().Property(q => q.Questions).HasColumnType("jsonb");
        }
    }
}