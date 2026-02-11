using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OGLH.Domain.Entities;
using OGLH.Application.Interfaces;
using OGLH.Api.Extensions;

namespace OGLH.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class QuizController : ControllerBase
    {
        private readonly IQuizRepository _quizRepository;
        private readonly IProgressRepository _progressRepository;
        private readonly ILeaderboardRepository _leaderboardRepository;

        public QuizController(IQuizRepository quizRepository, IProgressRepository progressRepository, ILeaderboardRepository leaderboardRepository)
        {
            _quizRepository = quizRepository;
            _progressRepository = progressRepository;
            _leaderboardRepository = leaderboardRepository;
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

        [HttpPost("submit")]
        public async Task<IActionResult> SubmitQuiz([FromBody] QuizSubmitRequest request)
        {
            var userId = this.GetCurrentUserIdOrThrow();
            var quiz = await _quizRepository.GetByLessonIdAsync(request.LessonId);
            if (quiz == null)
                return NotFound(new { message = "Quiz not found" });

            var questions = System.Text.Json.JsonSerializer.Deserialize<List<QuestionDto>>(quiz.Questions ?? "[]") ?? new List<QuestionDto>();
            int correct = 0;
            for (int i = 0; i < Math.Min(questions.Count, request.Answers?.Count ?? 0); i++)
            {
                if (questions[i].CorrectOptionIndex == (request.Answers![i].SelectedOptionIndex))
                    correct++;
            }
            int score = questions.Count > 0 ? (correct * 100) / questions.Count : 0;

            var progress = new Progress { UserId = userId, LessonId = request.LessonId, Completed = true, Score = score, Timestamp = DateTime.UtcNow };
            await _progressRepository.AddAsync(progress);
            if (request.ClassId.HasValue)
                await _leaderboardRepository.AddOrUpdateScoreAsync(userId, request.ClassId.Value, score);
            await _progressRepository.SaveChangesAsync();
            await _leaderboardRepository.SaveChangesAsync();
            return Ok(new { score, total = questions.Count, correct });
        }

        /// <summary>
        /// Record a standalone quiz/mini-game result. Uses authenticated user from JWT.
        /// </summary>
        [HttpPost("results")]
        public async Task<IActionResult> SaveQuizResult([FromBody] QuizResultRequest request)
        {
            var userId = this.GetCurrentUserIdOrThrow();
            var lessonId = request.LessonId ?? 0;
            var progress = new Progress { UserId = userId, LessonId = lessonId, Completed = true, Score = request.Score, Timestamp = DateTime.UtcNow };
            await _progressRepository.AddAsync(progress);
            if (request.ClassId.HasValue)
                await _leaderboardRepository.AddOrUpdateScoreAsync(userId, request.ClassId.Value, request.Score);
            await _progressRepository.SaveChangesAsync();
            await _leaderboardRepository.SaveChangesAsync();
            return Ok(new { message = "Result saved", score = request.Score });
        }

        private record QuestionDto(string Text, List<string> Options, int CorrectOptionIndex);
    }

    public class QuizSubmitRequest
    {
        public int LessonId { get; set; }
        public int? ClassId { get; set; }
        public List<QuizAnswerDto>? Answers { get; set; }
    }

    public class QuizResultRequest
    {
        public int Score { get; set; }
        public int? LessonId { get; set; }
        public int? ClassId { get; set; }
    }

    public class QuizAnswerDto
    {
        public int QuestionIndex { get; set; }
        public int SelectedOptionIndex { get; set; }
    }
}