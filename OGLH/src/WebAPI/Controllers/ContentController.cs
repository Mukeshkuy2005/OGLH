using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OGLH.Domain.Entities;
using OGLH.Infrastructure.Persistence.Repositories;
using OGLH.Application.Interfaces;

namespace OGLH.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ContentController : ControllerBase
    {
        private readonly ILessonRepository _lessonRepository;
        private readonly IUserRepository _userRepository;

        public ContentController(
            ILessonRepository lessonRepository,
            IUserRepository userRepository)
        {
            _lessonRepository = lessonRepository;
            _userRepository = userRepository;
        }

        [HttpGet("lessons")]
        public async Task<IActionResult> GetLessons([FromQuery] LessonFilters filters)
        {
            var lessons = await _lessonRepository.GetFilteredAsync(
                filters.Grade,
                filters.Subject,
                filters.Language
            );

            var response = lessons.Select(l => new
            {
                id = l.Id,
                title = l.Title,
                grade = l.Grade,
                subject = l.Subject,
                language = l.Language,
                filePath = l.FilePath
            });

            return Ok(response);
        }

        [HttpGet("lessons/{id}")]
        public async Task<IActionResult> GetLesson(int id)
        {
            var lesson = await _lessonRepository.GetByIdAsync(id);
            if (lesson == null)
            {
                return NotFound(new { message = "Lesson not found" });
            }

            return Ok(new
            {
                id = lesson.Id,
                title = lesson.Title,
                grade = lesson.Grade,
                subject = lesson.Subject,
                language = lesson.Language,
                description = lesson.Description,
                filePath = lesson.FilePath,
                createdBy = lesson.CreatedBy,
                createdAt = lesson.CreatedAt
            });
        }

        [HttpPost("lessons")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> CreateLesson([FromBody] CreateLessonRequest request)
        {
            var creator = await _userRepository.GetByIdAsync(request.CreatedBy);
            if (creator == null)
            {
                return BadRequest(new { message = "Invalid creator ID" });
            }

            var lesson = new Lesson
            {
                Title = request.Title,
                Grade = request.Grade,
                Subject = request.Subject,
                Language = request.Language,
                Description = request.Description,
                FilePath = request.FilePath,
                CreatedBy = request.CreatedBy,
                CreatedAt = DateTime.UtcNow
            };

            await _lessonRepository.AddAsync(lesson);
            await _lessonRepository.SaveChangesAsync();

            return Ok(new { message = "Lesson created successfully", lessonId = lesson.Id });
        }
    }

    public class LessonFilters
    {
        public int? Grade { get; set; }
        public string? Subject { get; set; }
        public string? Language { get; set; }
    }

    public class CreateLessonRequest
    {
        public string Title { get; set; } = null!;
        public int Grade { get; set; }
        public string Subject { get; set; } = null!;
        public string Language { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string FilePath { get; set; } = null!;
        public int CreatedBy { get; set; }
    }
}