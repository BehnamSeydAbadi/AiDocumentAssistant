using AiDocumentProcessing.Application.Common;
using AiDocumentProcessing.Application.Common.Services;

namespace AiDocumentProcessing.Application.Services.Interfaces;

public interface IDocumentApplicationService : IApplicationService
{
    PdfContent[] ExtractPdfContent(Stream stream);
}

public class PdfContent
{
    public required string TextContent { get; set; }
    public required int PageNumber { get; set; }
}