using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OGLH.Application.Interfaces;
using OGLH.Infrastructure.Persistence;
using OGLH.Infrastructure.Persistence.Repositories;
using OGLH.Infrastructure.Services;

namespace OGLH.Infrastructure
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration config)
        {
            // Register only one provider: Npgsql if connection string is present, otherwise InMemory
            var defaultConn = config.GetConnectionString("DefaultConnection");
            if (!string.IsNullOrWhiteSpace(defaultConn))
            {
                // Use Npgsql (PostgreSQL)
                services.AddDbContext<AppDbContext>(opts =>
                    opts.UseNpgsql(defaultConn));
            }
            else
            {
                // Use InMemory only if no connection string is present
                services.AddDbContext<AppDbContext>(opts =>
                    opts.UseInMemoryDatabase("OGLH_InMemory_Db"));
            }

            // Repositories
            services.AddScoped<IUserRepository, UserRepository>();

            // JWT Service
            services.AddSingleton<IJwtService, JwtService>();

            return services;
        }
    }
}