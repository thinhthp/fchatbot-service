namespace FChat.Application.Abstractions.Outbox.Contracts.Mailing;

public sealed record EmailRequested(string Recipient, string Subject, string Body)
{
    public const string EventType = "mailing.email-requested.v1";
}
