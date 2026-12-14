using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AiDocumentProcessing.Application.Configs;

public class RetrievalConfiguration
{
    public required float Threshold { get; set; }
    public required int TopK { get; set; }
}

internal static class RetrievalConfigurator
{
    public static void ConfigRetrieval(this IServiceCollection services, IConfiguration configuration)
    {
        var configurationSection = configuration.GetSection(nameof(RetrievalConfiguration));
        var aiConfiguration = configurationSection.Get<RetrievalConfiguration>()!;
        services.AddSingleton(aiConfiguration);
    }
}