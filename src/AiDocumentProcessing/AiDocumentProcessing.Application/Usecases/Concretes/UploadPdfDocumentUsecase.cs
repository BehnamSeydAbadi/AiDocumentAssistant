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
        var chunks = documentApplicationService.SplitToChunks(pdfContents);

        var firstChunk = chunks[0];
        var firstChunkEmbeddings = await aiApplicationService.GetEmbeddingsAsync(firstChunk.Text);
        var pdfDocument = new PdfDocument
        {
            FileName = request.FileName,
            EmbeddingSize = firstChunkEmbeddings.Length,
            Contents =
            [
                new Content
                {
                    Embeddings = firstChunkEmbeddings,
                    TextContent = firstChunk.Text,
                    StartPageNumber = firstChunk.StartPage,
                    EndPageNumber = firstChunk.EndPage
                }
            ]
        };

        for (var index = 1; index < chunks.Length; index++)
        {
            var chunk = chunks[index];
            var embeddings = await aiApplicationService.GetEmbeddingsAsync(chunk.Text);

            pdfDocument.Contents.Add(new Content
            {
                Embeddings = embeddings,
                TextContent = chunk.Text,
                StartPageNumber = firstChunk.StartPage,
                EndPageNumber = firstChunk.EndPage
            });
        }

        await persistenceApplicationService.PersistAsync(pdfDocument);
    }
}