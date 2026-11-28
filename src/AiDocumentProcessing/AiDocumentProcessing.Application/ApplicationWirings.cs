using AiDocumentProcessing.Application.Services.Concretes;
using AiDocumentProcessing.Application.Services.Interfaces;
using AiDocumentProcessing.Application.Usecases.Concretes;
using AiDocumentProcessing.Application.Usecases.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace AiDocumentProcessing.Application;

public static class ApplicationWirings
{
    public static void SetUpApplication(this IServiceCollection services)
    {
        RegisterServices(services);
        RegisterUseCases(services);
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