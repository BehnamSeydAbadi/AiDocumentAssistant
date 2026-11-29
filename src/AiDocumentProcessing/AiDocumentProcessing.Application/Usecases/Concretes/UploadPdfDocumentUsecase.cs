using AiDocumentProcessing.Application.Services.Interfaces;
using AiDocumentProcessing.Application.Usecases.Interfaces;

namespace AiDocumentProcessing.Application.Usecases.Concretes;

internal class UploadPdfDocumentUsecase(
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

        var firstPageContent = pdfContents[0];
        var firstPageEmbeddings = await aiApplicationService.GetEmbeddingsAsync(firstPageContent.TextContent);
        var pdfDocument = new PdfDocument
        {
            FileName = request.FileName,
            EmbeddingSize = firstPageEmbeddings.Length,
            Pages =
            [
                new Page
                {
                    Embeddings = firstPageEmbeddings,
                    TextContent = firstPageContent.TextContent,
                    PageNumber = firstPageContent.PageNumber
                }
            ]
        };

        for (var index = 1; index < pdfContents.Length; index++)
        {
            var pdfContent = pdfContents[index];
            var embeddings = await aiApplicationService.GetEmbeddingsAsync(pdfContent.TextContent);

            pdfDocument.Pages.Add(new Page
            {
                Embeddings = embeddings,
                TextContent = pdfContent.TextContent,
                PageNumber = pdfContent.PageNumber
            });
        }

        await persistenceApplicationService.PersistAsync(pdfDocument);
    }
}