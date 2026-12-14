using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AiDocumentProcessing.Application.Configs;

public class AiConfiguration
{
    public required string BaseUrl { get; set; }
    public required string ApiKey { get; set; }
    public required string ChatModel { get; set; }
    public required string EmbeddingModel { get; set; }
}

internal static class AiConfigurator
{
    public static void ConfigAi(this IServiceCollection services, IConfiguration configuration)
    {
        var configurationSection = configuration.GetSection(nameof(AiConfiguration));
        var aiConfiguration = configurationSection.Get<AiConfiguration>()!;
        services.AddSingleton(aiConfiguration);
    }
}