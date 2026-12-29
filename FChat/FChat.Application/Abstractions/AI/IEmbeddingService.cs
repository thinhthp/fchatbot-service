namespace FChat.Application.Abstractions.AI;

public interface IEmbeddingService
{
    Task<float[]?> CreateEmbeddingAsync(
        string text,
        string taskType = "RETRIEVAL_DOCUMENT",
        CancellationToken cancellationToken = default);
}
