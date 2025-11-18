using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using OGLH.Shared.Exceptions;
using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace OGLH.Api.Middlewares
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext ctx)
        {
            try
            {
                await _next(ctx);
            }
            catch (ApiException ex)
            {
                _logger.LogWarning(ex, "API exception");
                ctx.Response.ContentType = "application/json";
                ctx.Response.StatusCode = ex.StatusCode;
                var result = JsonSerializer.Serialize(new { message = ex.Message, errors = ex.Errors });
                await ctx.Response.WriteAsync(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");
                ctx.Response.ContentType = "application/json";
                ctx.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                var result = JsonSerializer.Serialize(new { message = "An error occurred." });
                await ctx.Response.WriteAsync(result);
            }
        }
    }
}
