using AiDocumentProcessing.Application.Common.Services;

namespace AiDocumentProcessing.Application.Services.Interfaces;

public interface IPersistenceApplicationService : IApplicationService
{
    Task PersistAsync(PdfDocument pdfDocument);
    Task<QueryResult[]> QueryAsync(float[] promptEmbeddings);
}


public class PdfDocument
{
    public required string FileName { get; set; }
    public required int EmbeddingSize { get; set; }
    public List<Content> Contents { get; set; } = [];
}

public class Content
{
    public required float[] Embeddings { get; set; }
    public required string TextContent { get; set; }
    public required int StartPageNumber { get; set; }
    public required int EndPageNumber { get; set; }
}

public class QueryResult
{
    public required string Text { get; set; }
    public required string FileName { get; set; }
    public required int StartPageNumber { get; set; }
    public required int EndPageNumber { get; set; }
    public required float Score { get; set; }
}