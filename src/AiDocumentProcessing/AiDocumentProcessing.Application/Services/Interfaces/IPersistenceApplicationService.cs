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
    public List<Page> Pages { get; set; } = [];
}

public class Page
{
    public required float[] Embeddings { get; set; }
    public required string TextContent { get; set; }
    public required int PageNumber { get; set; }
}

public class QueryResult
{
    public required string Text { get; set; }
    public required string FileName { get; set; }
    public required int PageNumber { get; set; }
    public required float Score { get; set; }
}