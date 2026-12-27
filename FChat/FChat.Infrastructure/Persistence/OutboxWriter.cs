using FChat.Application.Abstractions.Outbox;
using FChat.Domain.Entities;

namespace FChat.Infrastructure.Persistence;

public sealed class OutboxWriter : IOutboxWriter
{
    private readonly ApplicationDbContext _context;

    public OutboxWriter(ApplicationDbContext context)
    {
        _context = context;
    }

    public void Enqueue(OutboxMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);

        if (string.IsNullOrWhiteSpace(message.EventType))
            throw new ArgumentException("An event type is required.", nameof(message));

        if (string.IsNullOrWhiteSpace(message.Payload))
            throw new ArgumentException("An event payload is required.", nameof(message));

        var now = DateTimeOffset.UtcNow;
        if (message.OccurredOnUtc == default)
            message.OccurredOnUtc = now; // created time

        message.AvailableOnUtc ??= now; // if null then now (delay time)

        _context.OutboxMessages.Add(message);
    }
}
