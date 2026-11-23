using AiDocumentProcessing.Application.Services;
using AiDocumentProcessing.Application.Services.Interfaces;
using AiDocumentProcessing.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Qdrant.Client;

namespace AiDocumentProcessing.Infrastructure;

public static class InfrastructureWirings
{
    public static void SetUpInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.ConfigAi(configuration);

        services.AddScoped<IAiApplicationService, AiApplicationService>();
        
        ConfigQdrantClient(services, configuration);
    }

    private static void ConfigQdrantClient(IServiceCollection services, IConfiguration configuration)
    {
        var configurationSection = configuration.GetSection(nameof(QdrantConfiguration));
        var qdrantConfiguration = configurationSection.Get<QdrantConfiguration>()!;
        services.AddSingleton(new QdrantClient(qdrantConfiguration.Host, qdrantConfiguration.Port, qdrantConfiguration.Https)); 
    }
}