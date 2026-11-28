using AiDocumentProcessing.Application.Common.Services;

namespace AiDocumentProcessing.Application.Services.Interfaces;

public interface IPersistenceApplicationService : IApplicationService
{
    Task PersistAsync(Collection collection);
    Task<QueryResult[]> QueryAsync(string collectionName, float[] promptEmbeddings);
}

/// <summary>
/// A named container for related points, such as the pages of your PDFs.
/// It defines how vectors are stored and compared. You choose which
/// collection to write to or search, so unrelated data can stay separate.
/// </summary>
public class Collection
{
    public required string Name { get; set; }

    /// <summary>
    /// Size is the number of numbers in one embedding vector.
    /// Set it to the length your embedding model returns.
    /// Qdrant expects that length for both stored vectors and search vectors.
    /// </summary>
    public long Size { get; set; }

    public List<Point> Points { get; set; } = [];

    /// <summary>
    /// A record in a collection with an ID, one or more vectors, and optional
    /// payload. In this app, one point represents one non-empty PDF page.
    /// Qdrant searches by the page's vector and returns the matching point.
    /// </summary>
    public class Point
    {
        /// <summary>
        /// A unique identifier within the collection: an unsigned 64-bit integer
        /// (ulong) or a UUID (Guid in .NET). It lets you fetch, update, or delete
        /// a specific point. Reusing the same ID on upsert replaces the existing
        /// point, so stable IDs help avoid duplicates when re-indexing.
        /// </summary>
        public required Guid Id { get; set; }
        public required float[] Vectors { get; set; } = [];
        public List<Payload> Payloads { get; set; } = [];


        /// <summary>
        /// Optional JSON-like key/value data attached to a point. Store the page
        /// text here so you can pass it to the chat model, the filename and page
        /// number so you can cite the source, and the document ID so you can filter
        /// searches to a specific document. Payload is not part of the vector.
        /// </summary>
        public record Payload(string Key, object Value);
    }
}


public class QueryResult
{
    public required string Text { get; set; }
    public required string FileName { get; set; }
    public required int PageNumber { get; set; }
    public required float Score { get; set; }
}