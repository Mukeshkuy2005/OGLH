using Microsoft.EntityFrameworkCore;
using OGLH.Application.Interfaces;
using OGLH.Domain.Entities;
using OGLH.Infrastructure.Persistence;
using OGLH.Application.DTOs;

namespace OGLH.Infrastructure.Repositories
{
    public class ClassRepository : IClassRepository
    {
        private readonly AppDbContext _context;

        public ClassRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Class?> GetByIdAsync(int id)
        {
            return await _context.Classes.FindAsync(id);
        }

        public async Task<IEnumerable<Class>> GetByTeacherIdAsync(int teacherId)
        {
            return await _context.Classes
                .Where(c => c.TeacherId == teacherId)
                .ToListAsync();
        }

        public async Task<int> AssignTeacherAsync(int classId, int teacherId)
        {
            var class_ = await _context.Classes.FindAsync(classId);
            var teacher = await _context.Users.FindAsync(teacherId);

            if (class_ != null && teacher != null)
            {
                // set the teacher id on the class (domain model uses a single Teacher)
                class_.TeacherId = teacherId;
                class_.Teacher = teacher;
                await SaveChangesAsync();
                return class_.Id;
            }
            throw new InvalidOperationException("Class or teacher not found");
        }

        public async Task<IEnumerable<User>> GetTeachersAsync(int classId)
        {
            var class_ = await _context.Classes
                .Include(c => c.Teacher)
                .FirstOrDefaultAsync(c => c.Id == classId);

            if (class_?.Teacher != null)
                return new List<User> { class_.Teacher };

            return new List<User>();
        }

        public async Task AddAsync(Class class_)
        {
            await _context.Classes.AddAsync(class_);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }

    public class AssignmentRepository : IAssignmentRepository
    {
        private readonly AppDbContext _context;

        public AssignmentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Assignment?> GetByIdAsync(int id)
        {
            return await _context.Assignments.FindAsync(id);
        }

        public async Task<IEnumerable<AssignmentStatus>> GetStudentStatusesAsync(int assignmentId)
        {
            return await _context.AssignmentStatuses
                .Where(s => s.AssignmentId == assignmentId)
                .ToListAsync();
        }

        public async Task AddAsync(Assignment assignment)
        {
            await _context.Assignments.AddAsync(assignment);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }

    public class OfflineEventRepository : IOfflineEventRepository
    {
        private readonly AppDbContext _context;

        public OfflineEventRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(OfflineEvent offlineEvent)
        {
            await _context.OfflineEvents.AddAsync(offlineEvent);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }

    public class BadgeRepository : IBadgeRepository
    {
        private readonly AppDbContext _context;

        public BadgeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Badge>> GetUserBadgesAsync(int userId)
        {
            return await _context.Badges
                .Where(b => b.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Badge>> ProcessEventsForBadgesAsync(int userId, IEnumerable<OfflineEventRequest> events)
        {
            var newBadges = new List<Badge>();

            // Implement badge processing logic based on events
            foreach (var evt in events)
            {
                // Example: Award badge for completing first lesson
                if (evt.EventType == "LESSON_COMPLETED")
                {
                    var existingBadge = await _context.Badges
                        .FirstOrDefaultAsync(b => b.UserId == userId && b.BadgeName == "First Lesson");

                    if (existingBadge == null)
                    {
                        var badge = new Badge
                        {
                            UserId = userId,
                            BadgeName = "First Lesson",
                            Description = "Completed your first lesson!",
                            EarnedAt = DateTime.UtcNow
                        };
                        newBadges.Add(badge);
                        await AddAsync(badge);
                    }
                }
            }

            await SaveChangesAsync();
            return newBadges;
        }

        public async Task AddAsync(Badge badge)
        {
            await _context.Badges.AddAsync(badge);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }

    public class LeaderboardRepository : ILeaderboardRepository
    {
        private readonly AppDbContext _context;

        public LeaderboardRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Leaderboard>> GetClassLeaderboardAsync(int classId)
        {
            return await _context.Leaderboard
                .Where(l => l.ClassId == classId)
                .OrderByDescending(l => l.Score)
                .ToListAsync();
        }

        public async Task UpdateScoreAsync(int userId, int score)
        {
            var entry = await _context.Leaderboard.FirstOrDefaultAsync(l => l.UserId == userId);
            if (entry != null)
            {
                entry.Score = score;
                entry.UpdatedAt = DateTime.UtcNow;
            }
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }

    public class SchoolRepository : ISchoolRepository
    {
        private readonly AppDbContext _context;

        public SchoolRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<School?> GetByIdAsync(int id)
        {
            return await _context.Schools.FindAsync(id);
        }

        public async Task<IEnumerable<School.Subscription>> GetAllSubscriptionsAsync()
        {
            return await _context.SchoolSubscriptions.ToListAsync();
        }

        public async Task UpsertSubscriptionAsync(School.Subscription subscription)
        {
            var existing = await _context.SchoolSubscriptions
                .FirstOrDefaultAsync(s => s.SchoolId == subscription.SchoolId);

            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(subscription);
            }
            else
            {
                await _context.SchoolSubscriptions.AddAsync(subscription);
            }
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }

    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly AppDbContext _context;

        public AuditLogRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AuditLog>> GetAllAsync()
        {
            return await _context.AuditLogs
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();
        }

        public async Task AddAsync(AuditLog log)
        {
            await _context.AuditLogs.AddAsync(log);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }

    public class DashboardRepository : IDashboardRepository
    {
        private readonly AppDbContext _context;

        public DashboardRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardSummary> GetSummaryAsync()
        {
            return new DashboardSummary
            {
                TotalSchools = await _context.Schools.CountAsync(),
                TotalStudents = await _context.Users.CountAsync(u => u.Role == Domain.Enums.Role.Student),
                TotalTeachers = await _context.Users.CountAsync(u => u.Role == Domain.Enums.Role.Teacher),
                ActiveClasses = await _context.Classes.CountAsync(c => c.Enrollments != null && c.Enrollments.Any()),
                LessonsCreated = await _context.Lessons.CountAsync(),
                Assignments = await _context.Assignments.CountAsync()
            };
        }
    }
}