using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace OGLH.Api.Extensions;

/// <summary>
/// Production-grade helpers to obtain current user context from JWT.
/// </summary>
public static class ControllerBaseExtensions
{
    /// <summary>
    /// Gets the current user ID from JWT claims (ClaimTypes.NameIdentifier or "sub").
    /// Returns null if not authenticated or claim missing.
    /// </summary>
    public static int? GetCurrentUserId(this ControllerBase controller)
    {
        var value = controller.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? controller.User.FindFirst("sub")?.Value;
        return int.TryParse(value, out var id) ? id : null;
    }

    /// <summary>
    /// Gets the current user ID or throws UnauthorizedException if not found.
    /// </summary>
    public static int GetCurrentUserIdOrThrow(this ControllerBase controller)
    {
        var id = controller.GetCurrentUserId();
        if (id == null)
            throw new UnauthorizedAccessException("User not authenticated.");
        return id.Value;
    }

    /// <summary>
    /// Returns true if the current user has any of the given roles.
    /// </summary>
    public static bool IsInAnyRole(this ControllerBase controller, params string[] roles)
    {
        return roles.Any(r => controller.User.IsInRole(r));
    }
}
