using System.Text;
using AiDocumentProcessing.Application.Configs;
using AiDocumentProcessing.Application.Services.Interfaces;
using Microsoft.ML.Tokenizers;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace AiDocumentProcessing.Application.Services.Concretes;

internal class DocumentApplicationService(
    AiConfiguration aiConfiguration,
    ChunkingConfiguration chunkingConfiguration
) : IDocumentApplicationService
{
    public PdfContent[] ExtractPdfContent(Stream stream)
    {
        // Make sure a valid stream was provided.
        ArgumentNullException.ThrowIfNull(stream);

        var pdfContents = new List<PdfContent>();

        // Open the PDF. The document will be disposed when this method finishes.
        using var pdf = UglyToad.PdfPig.PdfDocument.Open(stream);

        // Extract text from each page separately.
        foreach (var page in pdf.GetPages())
        {
            // Extract text in reading order and remove unnecessary whitespace.
            var text = ContentOrderTextExtractor.GetText(page).Trim();

            // Ignore pages that contain no readable text.
            if (string.IsNullOrWhiteSpace(text))
            {
                // TODO: Log the empty page.
                continue;
            }

            // Keep the page number so we can reference the original PDF later.
            pdfContents.Add(new PdfContent
            {
                TextContent = text,
                PageNumber = page.Number
            });
        }

        return pdfContents.ToArray();
    }


    public Chunk[] SplitToChunks(PdfContent[] pages)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(pages);

            var chunkSize = chunkingConfiguration.ChunkSize;
            var overlap = chunkingConfiguration.Overlap;

            // Validate chunking settings.
            if (chunkSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(chunkingConfiguration.ChunkSize), "Chunk size must be greater than zero.");

            if (overlap < 0 || overlap >= chunkSize)
                throw new ArgumentOutOfRangeException(nameof(chunkingConfiguration.Overlap), "Overlap must be non-negative and smaller than chunk size.");

            // Use the tokenizer associated with the embedding model.
            var tokenizer = TiktokenTokenizer.CreateForModel(
                aiConfiguration.EmbeddingModel);

            // Combine all PDF pages into one document.
            var document = new StringBuilder();

            // Keep track of each page's position in the combined document.
            var pageRanges = new List<(int Start, int End, int PageNumber)>();

            foreach (var page in pages.OrderBy(page => page.PageNumber))
            {
                if (string.IsNullOrWhiteSpace(page.TextContent))
                    continue;

                // Separate page contents to prevent words from merging.
                if (document.Length > 0)
                    document.Append("\n\n");

                var pageStart = document.Length;

                document.Append(page.TextContent);

                pageRanges.Add((
                    pageStart,
                    document.Length,
                    page.PageNumber
                ));
            }

            var fullText = document.ToString();

            if (fullText.Length == 0)
                return [];

            var chunks = new List<Chunk>();

            // Current reading position in the complete document.
            var start = 0;

            while (start < fullText.Length)
            {
                // Skip whitespace before starting a new chunk.
                while (start < fullText.Length && char.IsWhiteSpace(fullText[start]))
                {
                    start++;
                }

                if (start >= fullText.Length)
                    break;

                var remainingText = fullText.AsSpan(start);

                // Find the character position that fits within the token budget.
                var length = tokenizer.GetIndexByTokenCount(
                    remainingText,
                    chunkSize,
                    normalizedText: out _,
                    tokenCount: out _,
                    considerNormalization: false
                );

                if (length <= 0)
                    throw new InvalidOperationException("Could not fit text into a chunk.");

                // Extract the selected text.
                var window = remainingText[..length];

                // Remove unnecessary whitespace from its beginning and end.
                var trimmedWindow = window.Trim();

                if (trimmedWindow.IsEmpty)
                {
                    start += length;
                    continue;
                }

                // Calculate the actual position of the trimmed chunk.
                var leadingWhitespaceLength = window.Length - window.TrimStart().Length;

                var chunkStart = start + leadingWhitespaceLength;
                var chunkEnd = chunkStart + trimmedWindow.Length;

                // Find the PDF pages containing this chunk.
                var firstPage = pageRanges.First(page => page.End > chunkStart);

                var lastPage = pageRanges.Last(page => page.Start < chunkEnd);

                // Save the chunk and its original PDF page numbers.
                chunks.Add(new Chunk(
                    trimmedWindow.ToString(),
                    firstPage.PageNumber,
                    lastPage.PageNumber
                ));

                // Position immediately after the current window.
                var end = start + length;

                if (end >= fullText.Length)
                    break;

                // By default, the next chunk starts where this one ends.
                var nextStart = end;

                if (overlap > 0)
                {
                    // Find where the overlapping tokens begin.
                    var overlapStart = tokenizer.GetIndexByTokenCountFromEnd(
                        text: window,
                        maxTokenCount: overlap,
                        normalizedText: out _,
                        tokenCount: out _,
                        considerNormalization: false
                    );

                    // Keep the overlap only if it still moves forward.
                    if (overlapStart > 0 && overlapStart < length)
                        nextStart = start + overlapStart;
                }

                start = nextStart;
            }

            return chunks.ToArray();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}