using AiDocumentProcessing.Application.Common;
using AiDocumentProcessing.Application.Common.Services;

namespace AiDocumentProcessing.Application.Services.Interfaces;

public interface IDocumentApplicationService : IApplicationService
{
    PdfContent[] ExtractPdfContent(Stream stream);
    public Chunk[] SplitToChunks(PdfContent[] pdfContents);
}

public class PdfContent
{
    public required string TextContent { get; set; }
    public required int PageNumber { get; set; }
}

public sealed record Chunk(string Text, int StartPage, int EndPage);