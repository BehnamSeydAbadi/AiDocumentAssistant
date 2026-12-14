using AiDocumentProcessing.Application.Services.Interfaces;
using AiDocumentProcessing.Infrastructure.Common;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace AiDocumentProcessing.Infrastructure.Services;

internal class PersistenceApplicationService(QdrantClient qdrantClient) : IPersistenceApplicationService
{
    public async Task PersistAsync(PdfDocument pdfDocument)
    {
        var collectionName = pdfDocument.FileName;

        // What is a collection?
        // A named container for related points, such as the pages of your PDFs.
        // It defines how vectors are stored and compared. You choose which
        // collection to write to or search, so unrelated data can stay separate.
        var anyCollection = await qdrantClient.CollectionExistsAsync(collectionName);
        if (anyCollection is false)
        {
            await qdrantClient.CreateCollectionAsync(collectionName, new VectorParams
            {
                // What is Size?
                // Size is the number of numbers in one embedding vector.
                // Set it to the length your embedding model returns.
                // Qdrant expects that length for both stored vectors and search vectors.
                Size = (ulong)pdfDocument.EmbeddingSize,
                Distance = Distance.Cosine
            });
        }

        var points = new List<PointStruct>();

        foreach (var page in pdfDocument.Contents)
        {
            // What is Point?
            // A record in a collection with an ID, one or more vectors, and optional
            // payload. In this app, one point represents one non-empty PDF page.
            // Qdrant searches by the page's vector and returns the matching point.
            var pointStruct = new PointStruct
            {
                // About the Id
                // A unique identifier within the collection: an unsigned 64-bit integer
                // (ulong) or a UUID (Guid in .NET). It lets you fetch, update, or delete
                // a specific point. Reusing the same ID on upsert replaces the existing
                // point, so stable IDs help avoid duplicates when re-indexing.
                Id = Guid.NewGuid(),
                Vectors = page.Embeddings,
            };

            // What is Payload?
            // Optional JSON-like key/value data attached to a point. Store the page
            // text here so you can pass it to the chat model, the filename and page
            // number so you can cite the source, and the document ID so you can filter
            // searches to a specific document. Payload is not part of the vector.
            pointStruct.Payload.Add(
                key: PayloadSettings.TextContent,
                value: ToQdrantValue(key: PayloadSettings.TextContent, value: page.TextContent)
            );
            pointStruct.Payload.Add(
                key: PayloadSettings.FileName,
                value: ToQdrantValue(key: PayloadSettings.FileName, value: pdfDocument.FileName)
            );
            pointStruct.Payload.Add(
                key: PayloadSettings.StartPageNumber,
                value: ToQdrantValue(key: PayloadSettings.StartPageNumber, value: page.StartPageNumber)
            );
            pointStruct.Payload.Add(
                key: PayloadSettings.EndPageNumber,
                value: ToQdrantValue(key: PayloadSettings.EndPageNumber, value: page.EndPageNumber)
            );
            points.Add(pointStruct);
        }

        await qdrantClient.UpsertAsync(collectionName, points);
    }

    public async Task<QueryResult[]> QueryAsync(float[] promptEmbeddings)
    {
        var collectionNames = await qdrantClient.ListCollectionsAsync();

        var queryResults = new List<QueryResult>();

        foreach (var collectionName in collectionNames)
        {
            var scoredPoints = await qdrantClient.QueryAsync(collectionName, query: promptEmbeddings);

            queryResults.AddRange(scoredPoints.Select(scoredPoint => new QueryResult
            {
                Text = scoredPoint.Payload[PayloadSettings.TextContent].StringValue,
                FileName = scoredPoint.Payload[PayloadSettings.FileName].StringValue,
                StartPageNumber = (int)scoredPoint.Payload[PayloadSettings.StartPageNumber].IntegerValue,
                EndPageNumber = (int)scoredPoint.Payload[PayloadSettings.EndPageNumber].IntegerValue,
                Score = scoredPoint.Score
            }));
        }

        return queryResults.ToArray();
    }


    private static Value ToQdrantValue(string key, object? value)
    {
        return value switch
        {
            string s => new Value { StringValue = s },
            int i => new Value { IntegerValue = i },
            long l => new Value { IntegerValue = l },
            bool b => new Value { BoolValue = b },
            float f => new Value { DoubleValue = f },
            double d => new Value { DoubleValue = d },
            _ => throw new ArgumentException(
                $"Unsupported payload type for '{key}': {value?.GetType().Name ?? "null"}.")
        };
    }
}