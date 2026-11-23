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
                pointStruct.Payload.Add(key, (Value)value);

            points.Add(pointStruct);
        }

        await qdrantClient.UpsertAsync(collection.Name, points);
    }
}