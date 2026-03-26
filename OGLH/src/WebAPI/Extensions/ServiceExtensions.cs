using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using OGLH.Application.Interfaces;
using OGLH.Application.Services;
using OGLH.Infrastructure.Persistence;
using OGLH.Infrastructure.Persistence.Repositories;
using OGLH.Infrastructure.Services;
using System.Text;
using Microsoft.Extensions.Configuration;
using FluentValidation.AspNetCore;
using FluentValidation;

namespace OGLH.Api.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddJwtAuth(this IServiceCollection services, IConfiguration config, bool isProduction)
        {
            var key = config["Jwt:Key"] ?? Environment.GetEnvironmentVariable("JWT_KEY");
            if (string.IsNullOrWhiteSpace(key))
            {
                if (isProduction)
                    throw new InvalidOperationException("Jwt:Key must be configured in production. Set JWT_KEY env var or Jwt:Key in config.");
                key = "dev-ReplaceThisWithAStrongKeyAtLeast32Chars!";
            }

            var issuer = config["Jwt:Issuer"] ?? "OGLH";
            var audience = config["Jwt:Audience"] ?? "OGLH";
            var keyBytes = Encoding.UTF8.GetBytes(key);

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = isProduction;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidIssuer = issuer,
                    ValidAudience = audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });

            return services;
        }

        public static IServiceCollection AddCorsPolicy(this IServiceCollection services, IConfiguration config)
        {
            var origins = config.GetSection("Cors:AllowedOrigins").Get<string[]>()
                ?? new[] { "http://localhost:4200", "http://127.0.0.1:4200" };

            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", policy =>
                {
                    // For dev/flexibility, allow any origin if not explicitly restricted
                    policy.SetIsOriginAllowed(_ => true) 
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });
            return services;
        }

        public static IServiceCollection AddFluentValidationServices(this IServiceCollection services)
        {
            services.AddValidatorsFromAssemblyContaining<Program>();
            services.AddFluentValidationAutoValidation();
            services.AddFluentValidationClientsideAdapters();
            return services;
        }
    }
}
