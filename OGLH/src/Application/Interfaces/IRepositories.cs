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
        Task<int> AssignTeacherAsync(int classId, int teacherId);
        Task<IEnumerable<User>> GetTeachersAsync(int classId);
        Task AddAsync(Class class_);
        Task SaveChangesAsync();
    }

    public interface IAssignmentRepository
    {
        Task<Assignment?> GetByIdAsync(int id);
        Task<IEnumerable<AssignmentStatus>> GetStudentStatusesAsync(int assignmentId);
        Task AddAsync(Assignment assignment);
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
        Task SaveChangesAsync();
    }

    public interface ISchoolRepository
    {
        Task<School?> GetByIdAsync(int id);
        Task<IEnumerable<School.Subscription>> GetAllSubscriptionsAsync();
        Task UpsertSubscriptionAsync(School.Subscription subscription);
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
    }

    public interface IClassJoinCodeRepository
    {
        Task<ClassJoinCode?> GetByCodeAsync(string code);
        Task AddAsync(ClassJoinCode joinCode);
        Task SaveChangesAsync();
    }

    public interface IEnrollmentRepository
    {
        Task<Enrollment?> GetByStudentAndClassAsync(int studentId, int classId);
        Task AddAsync(Enrollment enrollment);
        Task SaveChangesAsync();
    }
}