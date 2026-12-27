using FChat.Domain.Entities;

namespace FChat.Application.Abstractions.Outbox;

public interface IOutboxConsumer
{
    string EventType { get; }

    Task ConsumeAsync(OutboxMessage message, CancellationToken cancellationToken);
}
