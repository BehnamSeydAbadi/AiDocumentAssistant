using AiDocumentProcessing.Application.Services;
using AiDocumentProcessing.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AiDocumentProcessing.Api.Endpoints;

public class AiEndpoints
{
    public static void Map(WebApplication app)
    {
        app.MapGet("/ai/chat",
            async ([FromServices] IAiApplicationService aiApplicationService, [FromQuery] string prompt) =>
            {
                var response = await aiApplicationService.GetResponseAsync(prompt);
                return Results.Ok(response);
            });

        app.MapPost("/ai/upload-document",
            async ([FromServices] IDocumentApplicationService documentApplicationService, IFormFile file) =>
            {
                await documentApplicationService.ProcessAsync(file.OpenReadStream());
                return Results.Ok();
            }).DisableAntiforgery();
    }
}