namespace OGLH.Application.Interfaces;

public interface IImageGenerationService
{
    Task<string> GenerateSpriteUrlAsync(string prompt);
}
