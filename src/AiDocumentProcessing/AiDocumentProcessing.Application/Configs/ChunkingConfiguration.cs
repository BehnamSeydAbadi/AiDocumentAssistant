using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AiDocumentProcessing.Application.Configs;

public class ChunkingConfiguration
{
    public int ChunkSize { get; set; }
    public int Overlap { get; set; }
}

internal static class ChunkingConfigurator
{
    public static void ConfigChunking(this IServiceCollection services, IConfiguration configuration)
    {
        var configurationSection = configuration.GetSection(nameof(ChunkingConfiguration));
        var chunkingConfiguration = configurationSection.Get<ChunkingConfiguration>()!;
        services.AddSingleton(chunkingConfiguration);
    }
}