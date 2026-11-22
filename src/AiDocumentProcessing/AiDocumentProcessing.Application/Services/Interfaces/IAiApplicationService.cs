using AiDocumentProcessing.Application.Common;

namespace AiDocumentProcessing.Application.Services.Interfaces;

public interface IAiApplicationService : IApplicationService
{
    Task<string> GetResponse(string prompt);
}