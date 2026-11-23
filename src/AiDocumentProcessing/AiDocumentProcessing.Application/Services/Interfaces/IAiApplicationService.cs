using AiDocumentProcessing.Application.Common;
using AiDocumentProcessing.Application.Common.Services;

namespace AiDocumentProcessing.Application.Services.Interfaces;

public interface IAiApplicationService : IApplicationService
{
    Task<string> GetResponseAsync(string prompt);
    Task<float[]> GetEmbeddingsAsync(string input);
}