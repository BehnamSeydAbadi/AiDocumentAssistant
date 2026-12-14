namespace AiDocumentProcessing.Infrastructure.Configs;

public class QdrantConfiguration
{
    public required string Host { get; set; }
    public required int Port { get; set; }
    public required bool Https { get; set; }
}