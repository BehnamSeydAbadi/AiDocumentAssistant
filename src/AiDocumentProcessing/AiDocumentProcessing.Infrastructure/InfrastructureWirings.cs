using AiDocumentProcessing.Application.Configs;
using AiDocumentProcessing.Application.Services;
using AiDocumentProcessing.Application.Services.Interfaces;
using AiDocumentProcessing.Infrastructure.Configs;
using AiDocumentProcessing.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Qdrant.Client;

namespace AiDocumentProcessing.Infrastructure;

public static class InfrastructureWirings
{
    public static void SetUpInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IAiApplicationService, AiApplicationService>();
        services.AddScoped<IPersistenceApplicationService, PersistenceApplicationService>();
        
        ConfigQdrantClient(services, configuration);
    }

    private static void ConfigQdrantClient(IServiceCollection services, IConfiguration configuration)
    {
        /*
         * AddSingleton tells ASP.NET Core to create one client for the lifetime of your app and reuse it across requests.
         * The client uses a gRPC channel that can handle concurrent calls, so a PDF upload and a document search can share the same client.
         * Creating a new client per request would needlessly recreate the channel.
         * Only the client is shared, not your request data. Your document service can still be scoped.
         */
        
        var configurationSection = configuration.GetSection(nameof(QdrantConfiguration));
        var qdrantConfiguration = configurationSection.Get<QdrantConfiguration>()!;
        var qdrantClient = new QdrantClient(qdrantConfiguration.Host, qdrantConfiguration.Port, qdrantConfiguration.Https);
        var task = qdrantClient.CollectionExistsAsync("TestCollection");
        task.Wait();
        services.AddSingleton(qdrantClient); 
    }
}