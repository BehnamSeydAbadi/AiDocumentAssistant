using AiDocumentProcessing.Application.Common;
using AiDocumentProcessing.Application.Common.Services;

namespace AiDocumentProcessing.Application.Services.Interfaces;

public interface IAiApplicationService : IApplicationService
{
    Task<string> GetResponseAsync(string prompt);
    Task<string> GetResponseAsync(PromptDto dto);
    Task<float[]> GetEmbeddingsAsync(string input);
}

public class PromptDto
{
    public required string UserPrompt { get; set; }
    public required string SystemPrompt { get; set; }
}