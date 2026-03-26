using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using OGLH.Infrastructure.Persistence;
using OGLH.Infrastructure.Persistence.Repositories;
using OGLH.Infrastructure.Persistence.Seed;
using OGLH.Infrastructure.Repositories;
using OGLH.Infrastructure.Services;
using OGLH.Application.Interfaces;

namespace OGLH.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string? connectionString = null)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            if (!string.IsNullOrEmpty(connectionString))
            {
                options.UseNpgsql(connectionString);
            }
            else
            {
                // fallback for dev
                options.UseInMemoryDatabase("EduPlatformDev");
            }
        });

    // Repositories
    // Explicitly reference the persistence implementation to avoid ambiguous references
    services.AddScoped<IUserRepository, OGLH.Infrastructure.Persistence.Repositories.UserRepository>();
        services.AddScoped<ILessonRepository, LessonRepository>();
        services.AddScoped<IQuizRepository, QuizRepository>();
        services.AddScoped<IClassRepository, ClassRepository>();
        services.AddScoped<IAssignmentRepository, AssignmentRepository>();
        services.AddScoped<IProgressRepository, ProgressRepository>();
        services.AddScoped<IOfflineEventRepository, OfflineEventRepository>();
        services.AddScoped<IBadgeRepository, BadgeRepository>();
        services.AddScoped<ILeaderboardRepository, LeaderboardRepository>();
        services.AddScoped<ISchoolRepository, SchoolRepository>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<IDashboardRepository, DashboardRepository>();
        services.AddScoped<IClassJoinCodeRepository, ClassJoinCodeRepository>();
        services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<DataSeeder>();

        // JWT token generation (AuthController uses Application.Interfaces.IJwtService)
        services.AddSingleton<OGLH.Application.Interfaces.IJwtService, JwtService>();

        // AI / Gamification
        services.AddHttpClient<IGeminiService, GeminiService>();
        services.AddHttpClient<IImageGenerationService, LeonardoAIService>();
        services.AddHttpClient<ITextToSpeechService, ElevenLabsService>();

        return services;
    }
}