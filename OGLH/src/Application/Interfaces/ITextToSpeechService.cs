namespace OGLH.Application.Interfaces;

public interface ITextToSpeechService
{
    Task<string> GetSpeechUrlAsync(string text);
}
