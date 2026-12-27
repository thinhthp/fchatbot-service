using System.Text.Json;
using FChat.Application.Abstractions.Mailing;
using FChat.Application.Abstractions.Outbox;
using FChat.Application.Abstractions.Outbox.Contracts.Mailing;
using FChat.Domain.Entities;

namespace FChat.Infrastructure.Outbox.Consumers.Mailing;

public sealed class EmailRequestedConsumer : IOutboxConsumer
{
    public const string EventName = EmailRequested.EventType;

    private readonly IEmailSender _emailSender;

    public EmailRequestedConsumer(IEmailSender emailSender)
    {
        _emailSender = emailSender;
    }

    public string EventType => EventName;

    public async Task ConsumeAsync(OutboxMessage message, CancellationToken cancellationToken)
    {
        var request = JsonSerializer.Deserialize<EmailRequested>(message.Payload)
            ?? throw new InvalidOperationException("The email outbox payload is invalid.");

        if (string.IsNullOrWhiteSpace(request.Recipient)
            || string.IsNullOrWhiteSpace(request.Subject)
            || string.IsNullOrWhiteSpace(request.Body))
        {
            throw new InvalidOperationException("The email outbox payload must contain recipient, subject, and body.");
        }

        await _emailSender.SendAsync(request.Recipient, request.Subject, request.Body, cancellationToken);
    }
}
