using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using OGLH.Api.Extensions;
using OGLH.Api.Middlewares;
using OGLH.Infrastructure;
using OGLH.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(cfg =>
{
    cfg.SwaggerDoc("v1", new OpenApiInfo { Title = "OGLH API", Version = "v1" });
});

// Allow local frontend dev servers (Angular/Vite) to call this API during development.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalDev", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "http://127.0.0.1:4200", "http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Register application services (explicitly call the Application project's DI to ensure IPasswordHasher, MediatR, validators are registered)
OGLH.Application.DependencyInjection.AddApplication(builder.Services);
// Register IUserService implementation (the WebAPI-level AddApplication was shadowing the application one)
builder.Services.AddScoped<OGLH.Application.Interfaces.IUserService, OGLH.Application.Services.UserService>();

// Only register infrastructure once to avoid multiple DbContext providers
var defaultConn = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddInfrastructure(defaultConn);
builder.Services.AddJwtAuth(builder.Configuration);
builder.Services.AddFluentValidationServices(); // adds FluentValidation integration
// Removed duplicate AddInfrastructureServices to prevent multiple provider registration

var app = builder.Build();

// // ✅ Test the EF Core connection here
// using (var scope = app.Services.CreateScope())
// {
//     var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
//     try
//     {
//         db.Database.OpenConnection();
//         Console.WriteLine("✅ EF Core connected to PostgreSQL successfully!");
//         db.Database.CloseConnection();
//     }
//     catch (Exception ex)
//     {
//         Console.WriteLine("❌ EF Core connection failed: " + ex.Message);
//     }
// }



app.UseMiddleware<ErrorHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowLocalDev");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Apply database migrations (if using a relational DB) on startup and log any errors.
try
{
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            var db = services.GetService<OGLH.Infrastructure.Persistence.AppDbContext>();
            if (db != null)
            {
                // Only apply migrations when using a relational provider (e.g. Npgsql/SqlServer).
                if (db.Database.IsRelational())
                {
                    try
                    {
                        db.Database.Migrate();
                    }
                    catch (Exception ex)
                    {
                        var logger = services.GetService<ILogger<Program>>();
                        logger?.LogError(ex, "Database migration failed on startup. Check your DefaultConnection and that the database server is reachable.");
                    }
                }
            }
        }
        catch (Exception outer)
        {
            var logger = app.Services.GetService<ILogger<Program>>();
            logger?.LogError(outer, "Unexpected error while attempting DB migrations on startup.");
        }
    }
}
catch { }

app.Run();
