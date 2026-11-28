using AiDocumentProcessing.Application.Services.Interfaces;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace AiDocumentProcessing.Infrastructure.Services;

internal class PersistenceApplicationService(QdrantClient qdrantClient) : IPersistenceApplicationService
{
    public async Task PersistAsync(Collection collection)
    {
        var anyCollection = await qdrantClient.CollectionExistsAsync(collection.Name);
        if (anyCollection is false)
        {
            await qdrantClient.CreateCollectionAsync(collection.Name, new VectorParams
            {
                Size = (ulong)collection.Size,
                Distance = Distance.Cosine
            });
        }

        var points = new List<PointStruct>();

        foreach (var point in collection.Points)
        {
            var pointStruct = new PointStruct
            {
                Id = point.Id,
                Vectors = point.Vectors,
            };

            foreach (var (key, value) in point.Payloads)
                pointStruct.Payload.Add(key, value: ToQdrantValue(key, value));

            points.Add(pointStruct);
        }

        await qdrantClient.UpsertAsync(collection.Name, points);
    }

    public async Task<QueryResult[]> QueryAsync(string collectionName, float[] promptEmbeddings)
    {
        var scoredPoints = await qdrantClient.QueryAsync(collectionName, query: promptEmbeddings);

        return scoredPoints.Select(scoredPoint => new QueryResult
        {
            Text = scoredPoint.Payload["text"].StringValue,
            FileName = scoredPoint.Payload["fileName"].StringValue,
            PageNumber = (int)scoredPoint.Payload["pageNumber"].IntegerValue,
            Score = scoredPoint.Score
        }).ToArray();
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