using AiDocumentProcessing.Application.Services.Interfaces;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace AiDocumentProcessing.Application.Services.Concretes;

internal class DocumentApplicationService : IDocumentApplicationService
{
    public PdfContent[] ExtractPdfContent(Stream stream)
    {
        var pdfContents = new List<PdfContent>();

        using var pdf = PdfDocument.Open(stream);

        foreach (var page in pdf.GetPages())
        {
            var text = ContentOrderTextExtractor.GetText(page).Trim();

            if (string.IsNullOrWhiteSpace(text))
            {
                // TODO: Log the empty page
                continue;
            }

            pdfContents.Add(new PdfContent
            {
                TextContent = text,
                PageNumber = page.Number
            });
        }

        return pdfContents.ToArray();
    }
}