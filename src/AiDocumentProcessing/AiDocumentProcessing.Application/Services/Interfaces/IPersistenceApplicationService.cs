using AiDocumentProcessing.Application.Common.Services;

namespace AiDocumentProcessing.Application.Services.Interfaces;

public interface IPersistenceApplicationService : IApplicationService
{
    Task PersistAsync(Collection collection);
}

public class Collection
{
    public required string Name { get; set; }
    public long Size { get; set; }
    public List<Point> Points { get; set; } = [];


    public class Point
    {
        public required Guid Id { get; set; }
        public required float[] Vectors { get; set; } = [];
        public List<Payload> Payloads { get; set; } = [];


        public record Payload(string Key, object Value);
    }
}