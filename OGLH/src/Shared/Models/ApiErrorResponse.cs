namespace OGLH.Shared.Models;

/// <summary>
/// Standard API error response for consistent frontend handling.
/// </summary>
public class ApiErrorResponse
{
    public string Message { get; set; } = string.Empty;
    public Dictionary<string, string[]>? Errors { get; set; }
    public int? StatusCode { get; set; }
}
