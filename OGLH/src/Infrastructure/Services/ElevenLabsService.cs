using Microsoft.Extensions.Configuration;
using OGLH.Application.Interfaces;

namespace OGLH.Infrastructure.Services;

public class ElevenLabsService : ITextToSpeechService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _voiceId;

    public ElevenLabsService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["ElevenLabs:ApiKey"] ?? "";
        _voiceId = configuration["ElevenLabs:VoiceId"] ?? "premade/coach";
    }

    public async Task<string> GetSpeechUrlAsync(string text)
    {
        // For now, return empty as frontend can use standard Web Speech API as fallback
        // Once Key is present, we'd hit /text-to-speech/{voiceId}
        return string.Empty;
    }
}
