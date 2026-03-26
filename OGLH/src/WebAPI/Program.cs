using System.Text.Json.Serialization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using OGLH.Api.Extensions;
using OGLH.Api.Middlewares;
using OGLH.Infrastructure;
using OGLH.Infrastructure.Persistence;
using Serilog;
using System.Threading.RateLimiting;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
var builder = WebApplication.CreateBuilder(args);

// Fixed port (overrides launchSettings when set)
builder.WebHost.UseUrls("http://localhost:5052");

// Serilog
builder.Host.UseSerilog((ctx, lc) =>
{
    lc.ReadFrom.Configuration(ctx.Configuration)
      .Enrich.FromLogContext()
      .WriteTo.Console();
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = ctx =>
        {
            var errors = ctx.ModelState
                .Where(e => e.Value?.Errors.Count > 0)
                .ToDictionary(
                    e => e.Key,
                    e => e.Value!.Errors.Select(x => x.ErrorMessage).ToArray());
            var message = errors.Count > 0
                ? string.Join(" ", errors.Values.SelectMany(v => v))
                : "One or more validation errors occurred.";
            return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(new OGLH.Shared.Models.ApiErrorResponse
            {
                Message = message,
                Errors = errors,
                StatusCode = 400
            });
        };
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(cfg =>
{
    cfg.SwaggerDoc("v1", new OpenApiInfo { Title = "OGLH API", Version = "v1" });
});

var isProduction = builder.Environment.IsProduction();

// CORS from config
builder.Services.AddCorsPolicy(builder.Configuration);

// Rate limiting (.NET 7+ built-in)
builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
    {
        var permitLimit = builder.Configuration.GetValue("RateLimiting:PermitLimit", 100);
        var window = TimeSpan.FromSeconds(builder.Configuration.GetValue("RateLimiting:Window", 60));
        return RateLimitPartition.GetFixedWindowLimiter("default", _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = permitLimit,
            Window = window
        });
    });
});

// Application & Infrastructure
OGLH.Application.DependencyInjection.AddApplication(builder.Services);
builder.Services.AddScoped<OGLH.Application.Interfaces.IUserService, OGLH.Application.Services.UserService>();

var defaultConn = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");

// Production: require real database
if (isProduction && string.IsNullOrWhiteSpace(defaultConn))
{
    throw new InvalidOperationException("ConnectionStrings:DefaultConnection must be set in production. Use env var ConnectionStrings__DefaultConnection or config.");
}

builder.Services.AddInfrastructure(defaultConn);
builder.Services.AddJwtAuth(builder.Configuration, isProduction);
builder.Services.AddFluentValidationServices();

if (isProduction)
{
    builder.Services.AddHsts(options =>
    {
        options.Preload = true;
        options.IncludeSubDomains = true;
        options.MaxAge = TimeSpan.FromDays(365);
    });
}

// Health checks
var healthBuilder = builder.Services.AddHealthChecks();
if (!string.IsNullOrWhiteSpace(defaultConn))
{
    healthBuilder.AddNpgSql(defaultConn!, name: "postgresql", tags: new[] { "db", "ready" });
}
else
{
    healthBuilder.AddCheck("database", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy("Using in-memory database"), tags: new[] { "ready" });
}

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseMiddleware<ErrorHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
if (isProduction)
{
    app.UseHsts();
}
app.UseRateLimiter();
app.UseCors("CorsPolicy");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health").AllowAnonymous();
app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
}).AllowAnonymous();

// Migrations: only in non-production (or run separately in prod)
if (!isProduction)
{
    try
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;
        var db = services.GetService<AppDbContext>();
        if (db != null && db.Database.IsRelational())
        {
            await db.Database.MigrateAsync();
        }
    }
    catch (Exception ex)
    {
        var logger = app.Services.GetService<ILogger<Program>>();
        logger?.LogError(ex, "Database migration failed on startup.");
    }
}

app.Run();
