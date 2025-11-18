using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OGLH.Domain.Entities;
using OGLH.Application.Interfaces;

namespace OGLH.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class QuizController : ControllerBase
    {
        private readonly IQuizRepository _quizRepository;

        public QuizController(IQuizRepository quizRepository)
        {
            _quizRepository = quizRepository;
        }

        [HttpGet("{lessonId}")]
        public async Task<IActionResult> GetQuizQuestions(int lessonId)
        {
            var quiz = await _quizRepository.GetByLessonIdAsync(lessonId);
            if (quiz == null)
            {
                return NotFound(new { message = "Quiz not found for this lesson" });
            }

            // Quiz.Questions is stored as JSON string in the domain model; deserialize to a list
            var questions = System.Text.Json.JsonSerializer.Deserialize<List<QuestionDto>>(quiz.Questions ?? "[]") ?? new List<QuestionDto>();

            return Ok(new
            {
                lessonId = quiz.LessonId,
                questions = questions.Select(q => new
                {
                    question = q.Text,
                    options = q.Options,
                    answer = q.CorrectOptionIndex
                })
            });
        }

        private record QuestionDto(string Text, List<string> Options, int CorrectOptionIndex);
    }
}