using AiDocumentProcessing.Application.Common;

namespace AiDocumentProcessing.Application.Services.Interfaces;

public interface IAiApplicationService : IApplicationService
{
    Task<string> GetResponseAsync(string prompt);
    Task<float[]> GetEmbeddingsAsync(string input);
}