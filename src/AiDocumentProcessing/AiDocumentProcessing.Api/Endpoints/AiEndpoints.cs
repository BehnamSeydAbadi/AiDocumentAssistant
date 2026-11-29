using AiDocumentProcessing.Application.Usecases.Concretes;
using AiDocumentProcessing.Application.Usecases.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AiDocumentProcessing.Api.Endpoints;

public static class AiEndpoints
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

        app.MapPost("/ai/upload-document/{fileName}",
            async (
                [FromServices] IUploadPdfDocumentUsecase uploadPdfDocumentUsecase,
                [FromRoute] string fileName,
                IFormFile file
            ) =>
            {
                await uploadPdfDocumentUsecase.ExecuteAsync(new UploadPdfDocumentRequest
                {
                    FileStream = file.OpenReadStream(),
                    FileName = fileName
                });
                return Results.Ok();
            }).DisableAntiforgery();
    }
}