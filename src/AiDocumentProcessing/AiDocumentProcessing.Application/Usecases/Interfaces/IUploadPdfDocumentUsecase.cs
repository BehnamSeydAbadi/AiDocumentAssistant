using AiDocumentProcessing.Application.Common.Usecases;
using AiDocumentProcessing.Application.Usecases.Concretes;

namespace AiDocumentProcessing.Application.Usecases.Interfaces;

public interface IUploadPdfDocumentUsecase : IWriteUsecase<UploadPdfDocumentRequest>;

public class UploadPdfDocumentRequest
{
    public required Stream FileStream { get; set; }
    public required string FileName { get; set; }
}