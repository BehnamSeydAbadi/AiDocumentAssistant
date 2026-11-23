using AiDocumentProcessing.Application.Usecases;

namespace AiDocumentProcessing.Application.Common.Usecases;

public interface IReadUsecase<in TRequest, TResult> : IUsecase
{
    Task<TResult> ExecuteAsync(TRequest request);
}