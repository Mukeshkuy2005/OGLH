using Microsoft.EntityFrameworkCore;
using OGLH.Application.Interfaces;
using OGLH.Domain.Entities;
using OGLH.Infrastructure.Persistence;
using OGLH.Application.DTOs;

namespace OGLH.Infrastructure.Repositories
{
    public class ClassJoinCodeRepository : IClassJoinCodeRepository
    {
        private readonly AppDbContext _context;

        public ClassJoinCodeRepository(AppDbContext context) => _context = context;

        public async Task<ClassJoinCode?> GetByCodeAsync(string code) =>
            await _context.ClassJoinCodes.FirstOrDefaultAsync(c => c.Code == code);

        public async Task<ClassJoinCode?> GetByClassIdAsync(int classId) =>
            await _context.ClassJoinCodes.FirstOrDefaultAsync(c => c.ClassId == classId && (c.ExpiresAt == null || c.ExpiresAt > DateTime.UtcNow));

        public async Task AddAsync(ClassJoinCode joinCode) => await _context.ClassJoinCodes.AddAsync(joinCode);

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }

    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly AppDbContext _context;

        public EnrollmentRepository(AppDbContext context) => _context = context;

        public async Task<Enrollment?> GetByStudentAndClassAsync(int studentId, int classId) =>
            await _context.Enrollments.FirstOrDefaultAsync(e => e.StudentId == studentId && e.ClassId == classId);

        public async Task<IEnumerable<int>> GetClassesForStudentAsync(int studentId) =>
            await _context.Enrollments.Where(e => e.StudentId == studentId).Select(e => e.ClassId).ToListAsync();

        public async Task AddAsync(Enrollment enrollment) => await _context.Enrollments.AddAsync(enrollment);

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }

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
            return await _context.Classes.Where(c => c.TeacherId == teacherId).ToListAsync();
        }

        public async Task<IEnumerable<Class>> GetBySchoolIdAsync(int schoolId)
        {
            return await _context.Classes.Where(c => c.SchoolId == schoolId).ToListAsync();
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

        public async Task<IEnumerable<Class>> GetAllAsync()
        {
            return await _context.Classes.ToListAsync();
        }

        public async Task<IEnumerable<Class>> GetBySchoolIdWithDetailsAsync(int schoolId)
        {
            return await _context.Classes
                .Include(c => c.Teacher)
                .Include(c => c.Enrollments)
                .Where(c => c.SchoolId == schoolId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Class>> GetByTeacherIdWithDetailsAsync(int teacherId)
        {
            return await _context.Classes
                .Include(c => c.Teacher)
                .Include(c => c.Enrollments)
                .Where(c => c.TeacherId == teacherId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Class>> GetAllWithDetailsAsync()
        {
            return await _context.Classes
                .Include(c => c.Teacher)
                .Include(c => c.Enrollments)
                .ToListAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var class_ = await _context.Classes.FindAsync(id);
            if (class_ != null)
            {
                _context.Classes.Remove(class_);
            }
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
            return await _context.Assignments
                .Include(a => a.Lesson)
                .Include(a => a.Class)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<IEnumerable<Assignment>> GetByTeacherIdAsync(int teacherId)
        {
            return await _context.Assignments
                .Include(a => a.Lesson)
                .Include(a => a.Class)
                .Where(a => a.AssignedBy == teacherId)
                .OrderByDescending(a => a.AssignedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Assignment>> GetByStudentIdAsync(int studentId)
        {
            var enrollmentClassIds = await _context.Enrollments
                .Where(e => e.StudentId == studentId)
                .Select(e => e.ClassId)
                .ToListAsync();

            return await _context.Assignments
                .Include(a => a.Lesson)
                .Include(a => a.Class)
                .Where(a => enrollmentClassIds.Contains(a.ClassId))
                .OrderByDescending(a => a.AssignedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<AssignmentStatus>> GetStudentStatusesAsync(int assignmentId)
        {
            return await _context.AssignmentStatuses.Where(s => s.AssignmentId == assignmentId).ToListAsync();
        }

        public async Task<AssignmentStatus?> GetStatusAsync(int assignmentId, int studentId)
        {
            return await _context.AssignmentStatuses.FirstOrDefaultAsync(s => s.AssignmentId == assignmentId && s.StudentId == studentId);
        }

        public async Task AddAsync(Assignment assignment)
        {
            await _context.Assignments.AddAsync(assignment);
        }

        public Task UpdateAsync(Assignment assignment)
        {
            _context.Assignments.Update(assignment);
            return Task.CompletedTask;
        }

        public async Task AddAsync(AssignmentStatus status)
        {
            await _context.AssignmentStatuses.AddAsync(status);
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

        public async Task AddOrUpdateScoreAsync(int userId, int classId, int score)
        {
            var entry = await _context.Leaderboard.FirstOrDefaultAsync(l => l.UserId == userId && l.ClassId == classId);
            if (entry != null)
            {
                entry.Score = Math.Max(entry.Score, score);
                entry.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                await _context.Leaderboard.AddAsync(new Leaderboard { UserId = userId, ClassId = classId, Score = score, Rank = 0, UpdatedAt = DateTime.UtcNow });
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

        public async Task<IEnumerable<School>> GetAllAsync()
        {
            return await _context.Schools.ToListAsync();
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

        public async Task AddAsync(School school)
        {
            await _context.Schools.AddAsync(school);
        }

        public Task UpdateAsync(School school)
        {
            _context.Schools.Update(school);
            return Task.CompletedTask;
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

        public async Task<SchoolDashboardStats> GetSchoolStatsAsync(int schoolId)
        {
            var classIds = await _context.Classes.Where(c => c.SchoolId == schoolId).Select(c => c.Id).ToListAsync();
            var teacherIds = await _context.Classes.Where(c => c.SchoolId == schoolId).Select(c => c.TeacherId).Distinct().ToListAsync();
            var studentIds = await _context.Enrollments.Where(e => classIds.Contains(e.ClassId)).Select(e => e.StudentId).Distinct().ToListAsync();

            return new SchoolDashboardStats
            {
                TotalStudents = studentIds.Count,
                TotalTeachers = teacherIds.Count,
                TotalClasses = classIds.Count,
                PendingSyncs = 0 // Placeholder until device sync model exists
            };
        }

        public async Task<IEnumerable<SchoolTopStudentDto>> GetSchoolTopStudentsAsync(int schoolId, int limit = 10)
        {
            var classIds = await _context.Classes.Where(c => c.SchoolId == schoolId).Select(c => c.Id).ToListAsync();
            var leaderboards = await _context.Leaderboard
                .Where(l => classIds.Contains(l.ClassId))
                .OrderByDescending(l => l.Score)
                .Take(limit)
                .ToListAsync();

            var userIds = leaderboards.Select(l => l.UserId).Distinct().ToList();
            var users = await _context.Users.Where(u => userIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id);
            var classes = await _context.Classes.Where(c => classIds.Contains(c.Id)).ToDictionaryAsync(c => c.Id);
            var enrollments = await _context.Enrollments.Where(e => classIds.Contains(e.ClassId)).ToListAsync();
            var studentToClass = enrollments.Where(e => userIds.Contains(e.StudentId)).GroupBy(e => e.StudentId).ToDictionary(g => g.Key, g => g.First().ClassId);

            return leaderboards.Select(l =>
            {
                var firstClassId = studentToClass.GetValueOrDefault(l.UserId, 0);
                var className = firstClassId != 0 && classes.TryGetValue(firstClassId, out var cls) ? cls.Name : "—";
                return new SchoolTopStudentDto
                {
                    Id = l.UserId,
                    Name = users.GetValueOrDefault(l.UserId)?.Username ?? "Unknown",
                    ClassName = className,
                    Score = l.Score
                };
            }).ToList();
        }

        public async Task<IEnumerable<SchoolClassSummaryDto>> GetSchoolClassSummariesAsync(int schoolId)
        {
            var classes = await _context.Classes
                .Include(c => c.Teacher)
                .Include(c => c.Enrollments)
                .Where(c => c.SchoolId == schoolId)
                .ToListAsync();

            var classIds = classes.Select(c => c.Id).ToList();
            var leaderboards = await _context.Leaderboard
                .Where(l => classIds.Contains(l.ClassId))
                .ToListAsync();

            var summaries = new List<SchoolClassSummaryDto>();

            foreach (var cls in classes)
            {
                var studentsCount = cls.Enrollments?.Count ?? 0;
                var clsLeaderboards = leaderboards.Where(l => l.ClassId == cls.Id).ToList();
                
                double avgScore = 0;
                if (clsLeaderboards.Any())
                {
                    avgScore = clsLeaderboards.Average(l => l.Score);
                }

                // Simple grading curve mapping
                string grade = "N/A";
                string status = "average"; // "good" | "average" | "poor"

                if (avgScore >= 85) { grade = "A"; status = "good"; }
                else if (avgScore >= 70) { grade = "B"; status = "good"; }
                else if (avgScore >= 50) { grade = "C"; status = "average"; }
                else if (avgScore > 0) { grade = "D"; status = "poor"; }

                summaries.Add(new SchoolClassSummaryDto
                {
                    Name = cls.Name,
                    Teacher = cls.Teacher?.Username ?? "No Teacher",
                    Students = studentsCount,
                    Attendance = "95%", // Future impl: connect to a real attendance module
                    Grade = grade,
                    Status = status
                });
            }

            return summaries;
        }
    }
}