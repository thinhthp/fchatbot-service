using FChat.Domain.Common;

namespace FChat.Domain.Entities;

public sealed class OutboxMessage : BaseEntity
{
    public string EventType { get; set; } = null!;
    public string Payload { get; set; } = null!;
    public DateTimeOffset OccurredOnUtc { get; set; }
    public DateTimeOffset? ProcessedOnUtc { get; set; }
    public DateTimeOffset? AvailableOnUtc { get; set; }
    public int AttemptCount { get; set; }
    public string? LastError { get; set; }
}
