using AiDocumentProcessing.Application.Services;
using AiDocumentProcessing.Application.Services.Concretes;
using AiDocumentProcessing.Application.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AiDocumentProcessing.Application;

public static class ApplicationWirings
{
    public static void SetUpApplication(this IServiceCollection services)
    {
        services.AddScoped<IDocumentApplicationService, DocumentApplicationService>();
    }
}