using Microsoft.Extensions.Configuration;
using OGLH.Application.Interfaces;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OGLH.Infrastructure.Services;

public class GeminiService : IGeminiService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;
    private readonly string _baseUrl;

    public GeminiService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["Gemini:ApiKey"] ?? "";
        _model = configuration["Gemini:Model"] ?? "gemini-1.5-flash-latest";
        _baseUrl = configuration["Gemini:BaseUrl"] ?? "https://generativelanguage.googleapis.com/v1beta/models/";
    }

    public async Task<string?> GenerateGameConfigAsync(string textToConvert, string context = "")
    {
        var prompt = $@"
        You are an AI game designer expert. Convert the following educational assignment content into a detailed 2D game configuration JSON.
        The game should be character-based where the player navigates through levels based on their knowledge.
        
        Assignment Content:
        {textToConvert}
        
        Additional Context:
        {context}
        
        Return ONLY valid JSON with this structure:
        {{
            ""gameTitle"": string,
            ""theme"": ""Space"" | ""Jungle"" | ""Castle"" | ""Lab"",
            ""characterType"": string,
            ""characterVisualDescription"": string,
            ""story"": string,
             ""levels"": [
                {{
                    ""levelNum"": number,
                    ""challenges"": [
                        {{
                            ""question"": string,
                            ""options"": [""Option A"", ""Option B"", ""Option C"", ""Option D""],
                            ""correctAnswer"": string,
                            ""obstacleType"": ""enemy"" | ""gate"" | ""poison"",
                            ""narrationScript"": string
                        }}
                    ]
                }}
             ]
        }}";

        var url = $"{_baseUrl}{_model}:generateContent?key={_apiKey}";
        
        var requestBody = new
        {
            contents = new[]
            {
                new { parts = new[] { new { text = prompt } } }
            }
        };

        try
        {
            var response = await _httpClient.PostAsJsonAsync(url, requestBody);
            response.EnsureSuccessStatusCode();
            
            var result = await response.Content.ReadFromJsonAsync<GeminiResponse>();
            var jsonString = result?.Candidates?[0]?.Content?.Parts?[0]?.Text;
            
            // Basic cleanup in case AI includes markdown ```json code blocks
            if (jsonString != null && jsonString.Contains("```json"))
            {
                jsonString = jsonString.Replace("```json", "").Replace("```", "").Trim();
            }
            
            return jsonString;
        }
        catch (Exception ex)
        {
            // Log error
            Console.WriteLine($"Error calling Gemini: {ex.Message}");
            return null;
        }
    }
}

public class GeminiResponse
{
    [JsonPropertyName("candidates")]
    public List<Candidate> Candidates { get; set; } = new();
}

public class Candidate
{
    [JsonPropertyName("content")]
    public Content Content { get; set; } = new();
}

public class Content
{
    [JsonPropertyName("parts")]
    public List<Part> Parts { get; set; } = new();
}

public class Part
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = "";
}
