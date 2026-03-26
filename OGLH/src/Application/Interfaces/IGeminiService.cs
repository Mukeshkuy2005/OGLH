namespace OGLH.Application.Interfaces;

public interface IGeminiService
{
    Task<string?> GenerateGameConfigAsync(string textToConvert, string context = "");
}
