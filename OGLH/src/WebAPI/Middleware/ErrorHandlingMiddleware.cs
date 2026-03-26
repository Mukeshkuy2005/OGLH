using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OGLH.Shared.Exceptions;
using OGLH.Shared.Models;
using System.Collections.Generic;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
namespace OGLH.Api.Middlewares
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;
        private readonly IHostEnvironment _env;
        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger, IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task Invoke(HttpContext ctx)
        {
            try
            {
                await _next(ctx);
            }
            catch (ApiException ex)
            {
                _logger.LogWarning(ex, "API exception: {Message}", ex.Message);
                var errors = ex.Errors as Dictionary<string, string[]>;
                await WriteErrorAsync(ctx, ex.StatusCode, ex.Message, errors);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized: {Message}", ex.Message);
                await WriteErrorAsync(ctx, (int)HttpStatusCode.Unauthorized, ex.Message ?? "Unauthorized.");
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Not found: {Message}", ex.Message);
                await WriteErrorAsync(ctx, (int)HttpStatusCode.NotFound, ex.Message ?? "Resource not found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception: {Message}", GetFullMessage(ex));
                var message = _env.IsProduction()
                    ? "An unexpected error occurred. Please try again later."
                    : GetFullMessage(ex);
                await WriteErrorAsync(ctx, (int)HttpStatusCode.InternalServerError, message);
            }
        }

        private static string GetFullMessage(Exception ex)
        {
            var msgs = new System.Text.StringBuilder();
            var current = ex;
            while (current != null)
            {
                msgs.Append(current.Message);
                current = current.InnerException;
                if (current != null) msgs.Append(" → ");
            }
            return msgs.ToString();
        }

        private static async Task WriteErrorAsync(HttpContext ctx, int statusCode, string message, Dictionary<string, string[]>? errors = null)
        {
            ctx.Response.ContentType = "application/json";
            ctx.Response.StatusCode = statusCode;
            var response = new ApiErrorResponse
            {
                Message = message,
                Errors = errors,
                StatusCode = statusCode
            };
            await ctx.Response.WriteAsync(JsonSerializer.Serialize(response, JsonOptions));
        }
    }
}
