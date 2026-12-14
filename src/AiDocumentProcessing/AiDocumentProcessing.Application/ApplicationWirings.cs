using AiDocumentProcessing.Application.Configs;
using AiDocumentProcessing.Application.Services.Concretes;
using AiDocumentProcessing.Application.Services.Interfaces;
using AiDocumentProcessing.Application.Usecases.Concretes;
using AiDocumentProcessing.Application.Usecases.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AiDocumentProcessing.Application;

public static class ApplicationWirings
{
    public static void SetUpApplication(this IServiceCollection services, IConfiguration configuration)
    {
        RegisterConfigurations(services, configuration);
        RegisterServices(services);
        RegisterUseCases(services);
    }

    private static void RegisterConfigurations(IServiceCollection services, IConfiguration configuration)
    {
        services.ConfigAi(configuration);
        services.ConfigChunking(configuration);
        services.ConfigRetrieval(configuration);
    }

    private static void RegisterServices(IServiceCollection services)
    {
        services.AddScoped<IDocumentApplicationService, DocumentApplicationService>();
    }

    private static void RegisterUseCases(IServiceCollection services)
    {
        services.AddScoped<IUploadPdfDocumentUsecase, UploadPdfDocumentUsecase>();
        services.AddScoped<IChatUsecase, ChatUsecase>();
    }
}