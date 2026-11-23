namespace AiDocumentProcessing.Application.Common.Usecases;

public interface IWriteUsecase<in TRequest> : IUsecase
{
    Task ExecuteAsync(TRequest request);
}