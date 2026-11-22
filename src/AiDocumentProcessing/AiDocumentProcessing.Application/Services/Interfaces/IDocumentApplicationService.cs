using AiDocumentProcessing.Application.Common;

namespace AiDocumentProcessing.Application.Services.Interfaces;

public interface IDocumentApplicationService : IApplicationService
{
    Task ProcessAsync(Stream stream);
}