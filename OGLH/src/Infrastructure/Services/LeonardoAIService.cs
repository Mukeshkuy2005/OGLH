using Microsoft.Extensions.Configuration;
using OGLH.Application.Interfaces;

namespace OGLH.Infrastructure.Services;

public class LeonardoAIService : IImageGenerationService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _baseUrl;

    public LeonardoAIService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["LeonardoAI:ApiKey"] ?? "";
        _baseUrl = configuration["LeonardoAI:BaseUrl"] ?? "";
    }

    public async Task<string> GenerateSpriteUrlAsync(string prompt)
    {
        if (string.IsNullOrEmpty(_apiKey) || _apiKey == "YOUR_LEONARDO_API_KEY")
        {
            // Fallback placeholder based on subject/prompt
            if (prompt.ToLower().Contains("space")) return "https://labs.phaser.io/assets/sprites/asmi.png";
            return "https://labs.phaser.io/assets/sprites/dude.png";
        }

        // Implementation for real API call goes here
        // 1. Post to /generations
        // 2. Poll for status
        // 3. Return image url
        return "https://labs.phaser.io/assets/sprites/dude.png"; 
    }
}
