using Microsoft.EntityFrameworkCore;
using OGLH.Application.Interfaces;
using OGLH.Domain.Entities;
using OGLH.Infrastructure.Persistence;

namespace OGLH.Infrastructure.Repositories
{
    public class LessonRepository : ILessonRepository
    {
        private readonly AppDbContext _context;

        public LessonRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Lesson>> GetFilteredAsync(int? grade, string? subject, string? language)
        {
            var query = _context.Lessons.AsQueryable();

            if (grade.HasValue)
                query = query.Where(l => l.Grade == grade.Value);
            
            if (!string.IsNullOrWhiteSpace(subject))
                query = query.Where(l => l.Subject == subject);
            
            if (!string.IsNullOrWhiteSpace(language))
                query = query.Where(l => l.Language == language);

            return await query.ToListAsync();
        }

        public async Task<Lesson?> GetByIdAsync(int id)
        {
            return await _context.Lessons
                .Include(l => l.CreatedBy)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task AddAsync(Lesson lesson)
        {
            await _context.Lessons.AddAsync(lesson);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }

    public class QuizRepository : IQuizRepository
    {
        private readonly AppDbContext _context;

        public QuizRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Quiz?> GetByLessonIdAsync(int lessonId)
        {
            return await _context.Quizzes
                .Include(q => q.Questions)
                .FirstOrDefaultAsync(q => q.LessonId == lessonId);
        }

        public async Task AddAsync(Quiz quiz)
        {
            await _context.Quizzes.AddAsync(quiz);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }

    public class ProgressRepository : IProgressRepository
    {
        private readonly AppDbContext _context;

        public ProgressRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Progress?> GetByUserIdAsync(int userId)
        {
            return await _context.Progress
                .FirstOrDefaultAsync(p => p.UserId == userId);
        }

        public async Task<Progress> GetOrCreateAsync(int userId)
        {
            var progress = await GetByUserIdAsync(userId);
            if (progress == null)
            {
                // Domain Progress is per-lesson. Create a placeholder progress record if none exists.
                progress = new Progress
                {
                    UserId = userId,
                    LessonId = 0,
                    Completed = false,
                    Score = null,
                    Timestamp = DateTime.UtcNow
                };
                await AddAsync(progress);
                await SaveChangesAsync();
            }
            return progress;
        }

        public async Task<IEnumerable<Progress>> GetByClassIdAsync(int classId)
        {
            return await _context.Progress
                .Include(p => p.User)
                .Where(p => p.User!.Classes!.Any(c => c.Id == classId))
                .ToListAsync();
        }

        public async Task AddAsync(Progress progress)
        {
            await _context.Progress.AddAsync(progress);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }

    // More repository implementations will follow the same pattern
}