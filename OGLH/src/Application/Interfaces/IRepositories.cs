using System.Collections.Generic;
using System.Threading.Tasks;
using OGLH.Domain.Entities;
using OGLH.Application.DTOs;

namespace OGLH.Application.Interfaces
{
    public interface ILessonRepository
    {
        Task<IEnumerable<Lesson>> GetFilteredAsync(int? grade, string? subject, string? language);
        Task<Lesson?> GetByIdAsync(int id);
        Task AddAsync(Lesson lesson);
        Task SaveChangesAsync();
    }

    public interface IQuizRepository
    {
        Task<Quiz?> GetByLessonIdAsync(int lessonId);
        Task AddAsync(Quiz quiz);
        Task SaveChangesAsync();
    }

    public interface IClassRepository
    {
        Task<Class?> GetByIdAsync(int id);
        Task<IEnumerable<Class>> GetByTeacherIdAsync(int teacherId);
        Task<IEnumerable<Class>> GetBySchoolIdAsync(int schoolId);
        Task<IEnumerable<Class>> GetAllAsync();
        Task<IEnumerable<Class>> GetBySchoolIdWithDetailsAsync(int schoolId);
        Task<IEnumerable<Class>> GetByTeacherIdWithDetailsAsync(int teacherId);
        Task<IEnumerable<Class>> GetAllWithDetailsAsync();
        Task<int> AssignTeacherAsync(int classId, int teacherId);
        Task<IEnumerable<User>> GetTeachersAsync(int classId);
        Task AddAsync(Class class_);
        Task DeleteAsync(int id);
        Task SaveChangesAsync();
    }

    public interface IAssignmentRepository
    {
        Task<Assignment?> GetByIdAsync(int id);
        Task<IEnumerable<Assignment>> GetByTeacherIdAsync(int teacherId);
        Task<IEnumerable<Assignment>> GetByStudentIdAsync(int studentId);
        Task<IEnumerable<AssignmentStatus>> GetStudentStatusesAsync(int assignmentId);
        Task<AssignmentStatus?> GetStatusAsync(int assignmentId, int studentId);
        Task AddAsync(Assignment assignment);
        Task UpdateAsync(Assignment assignment);
        Task AddAsync(AssignmentStatus status);
        Task SaveChangesAsync();
    }

    public interface IProgressRepository
    {
        Task<Progress?> GetByUserIdAsync(int userId);
        Task<Progress> GetOrCreateAsync(int userId);
        Task<IEnumerable<Progress>> GetByClassIdAsync(int classId);
        Task AddAsync(Progress progress);
        Task SaveChangesAsync();
    }

    public interface IOfflineEventRepository
    {
        Task AddAsync(OfflineEvent offlineEvent);
        Task SaveChangesAsync();
    }

    public interface IBadgeRepository
    {
        Task<IEnumerable<Badge>> GetUserBadgesAsync(int userId);
        Task<IEnumerable<Badge>> ProcessEventsForBadgesAsync(int userId, IEnumerable<OfflineEventRequest> events);
        Task AddAsync(Badge badge);
        Task SaveChangesAsync();
    }

    public interface ILeaderboardRepository
    {
        Task<IEnumerable<Leaderboard>> GetClassLeaderboardAsync(int classId);
        Task UpdateScoreAsync(int userId, int score);
        Task AddOrUpdateScoreAsync(int userId, int classId, int score);
        Task SaveChangesAsync();
    }

    public interface ISchoolRepository
    {
        Task<School?> GetByIdAsync(int id);
        Task<IEnumerable<School.Subscription>> GetAllSubscriptionsAsync();
        Task UpsertSubscriptionAsync(School.Subscription subscription);
        Task<IEnumerable<School>> GetAllAsync();
        Task AddAsync(School school);
        Task UpdateAsync(School school);
        Task SaveChangesAsync();
    }

    public interface IAuditLogRepository
    {
        Task<IEnumerable<AuditLog>> GetAllAsync();
        Task AddAsync(AuditLog log);
        Task SaveChangesAsync();
    }

    public interface IDashboardRepository
    {
        Task<DashboardSummary> GetSummaryAsync();
        Task<SchoolDashboardStats> GetSchoolStatsAsync(int schoolId);
        Task<IEnumerable<SchoolTopStudentDto>> GetSchoolTopStudentsAsync(int schoolId, int limit = 10);
        Task<IEnumerable<SchoolClassSummaryDto>> GetSchoolClassSummariesAsync(int schoolId);
    }

    public class SchoolDashboardStats
    {
        public int TotalStudents { get; set; }
        public int TotalTeachers { get; set; }
        public int TotalClasses { get; set; }
        public int PendingSyncs { get; set; }
    }

    public class SchoolTopStudentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string ClassName { get; set; } = null!;
        public int Score { get; set; }
    }

    public class SchoolClassSummaryDto
    {
        public string Name { get; set; } = null!;
        public string Teacher { get; set; } = null!;
        public int Students { get; set; }
        public string Attendance { get; set; } = null!;
        public string Grade { get; set; } = null!;
        public string Status { get; set; } = null!;
    }

    public interface IClassJoinCodeRepository
    {
        Task<ClassJoinCode?> GetByCodeAsync(string code);
        Task<ClassJoinCode?> GetByClassIdAsync(int classId);
        Task AddAsync(ClassJoinCode joinCode);
        Task SaveChangesAsync();
    }

    public interface IEnrollmentRepository
    {
        Task<Enrollment?> GetByStudentAndClassAsync(int studentId, int classId);
        Task<IEnumerable<int>> GetClassesForStudentAsync(int studentId);
        Task AddAsync(Enrollment enrollment);
        Task SaveChangesAsync();
    }
}