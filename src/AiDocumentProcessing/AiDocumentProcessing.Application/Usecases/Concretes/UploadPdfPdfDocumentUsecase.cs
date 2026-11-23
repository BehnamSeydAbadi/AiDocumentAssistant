using AiDocumentProcessing.Application.Services.Interfaces;
using AiDocumentProcessing.Application.Usecases.Interfaces;

namespace AiDocumentProcessing.Application.Usecases.Concretes;

internal class UploadPdfPdfDocumentUsecase(
    IPersistenceApplicationService persistenceApplicationService,
    IDocumentApplicationService documentApplicationService,
    IAiApplicationService aiApplicationService
) : IUploadPdfDocumentUsecase
{
    public async Task ExecuteAsync(UploadPdfDocumentRequest request)
    {
        //TODO: Validate the stream is a PDF file
        //TODO: Ordinary stream validations

        var pdfContents = documentApplicationService.ExtractPdfContent(request.FileStream);
        var fileName = "test.pdf";
        var collection = new Collection
        {
            Name = fileName,
        };

        foreach (var pdfContent in pdfContents)
        {
            var embeddings = await aiApplicationService.GetEmbeddingsAsync(pdfContent.TextContent);
            collection.Size = embeddings.Length;
            collection.Points.Add(new Collection.Point
            {
                Id = Guid.NewGuid(),
                Vectors = embeddings,
                Payloads =
                [
                    new Collection.Point.Payload("text", pdfContent.TextContent),
                    new Collection.Point.Payload("fileName", fileName),
                    new Collection.Point.Payload("pageNumber", pdfContent.PageNumber)
                ]
            });
        }

        await persistenceApplicationService.PersistAsync(collection);
    }
}