using AiDocumentProcessing.Application.Services.Interfaces;
using AiDocumentProcessing.Application.Usecases.Interfaces;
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
            async ([FromServices] IUploadPdfDocumentUsecase uploadPdfDocumentUsecase, IFormFile file) =>
            {
                await uploadPdfDocumentUsecase.ExecuteAsync(new UploadPdfDocumentRequest
                {
                    FileStream = file.OpenReadStream()
                });
                return Results.Ok();
            }).DisableAntiforgery();
    }
}