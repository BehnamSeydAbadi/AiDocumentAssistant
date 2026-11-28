using AiDocumentProcessing.Application.Services.Interfaces;
using AiDocumentProcessing.Application.Usecases.Concretes;
using AiDocumentProcessing.Application.Usecases.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AiDocumentProcessing.Api.Endpoints;

public class AiEndpoints
{
    public static void Map(WebApplication app)
    {
        app.MapGet("/ai/chat",
            async ([FromServices] IChatUsecase chatUsecase, [FromQuery] string prompt) =>
            {
                var response = await chatUsecase.ExecuteAsync(new ChatRequest
                {
                    Prompt = prompt
                });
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