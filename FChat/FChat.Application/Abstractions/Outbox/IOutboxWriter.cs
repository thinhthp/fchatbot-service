using FChat.Domain.Entities;

namespace FChat.Application.Abstractions.Outbox;

public interface IOutboxWriter
{
    void Enqueue(OutboxMessage message);
}
