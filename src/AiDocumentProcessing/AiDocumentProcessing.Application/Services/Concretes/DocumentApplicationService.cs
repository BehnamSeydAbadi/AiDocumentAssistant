using AiDocumentProcessing.Application.Services.Interfaces;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace AiDocumentProcessing.Application.Services.Concretes;

internal class DocumentApplicationService : IDocumentApplicationService
{
    public async Task ProcessAsync(Stream stream)
    {
        await Task.CompletedTask;
        
        using var pdf = PdfDocument.Open(stream);

        foreach (var page in pdf.GetPages())
        {
            var text = ContentOrderTextExtractor.GetText(page).Trim();

            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine($"Page {page.Number}: no text extracted.");
                continue;
            }

            Console.WriteLine($"Page {page.Number}: {text}");
        }
    }
}