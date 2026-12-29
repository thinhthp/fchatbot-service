using System.Net;
using System.Net.Mail;
using FChat.Application.Abstractions.Mailing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using FChat.Infrastructure.Configuration.Options;

namespace FChat.Infrastructure.Services;

public sealed class SmtpEmailSender : IEmailSender
{
    private readonly SmtpOptions _options;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IOptions<SmtpOptions> options, ILogger<SmtpEmailSender> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken = default)
    {
        var host = _options.Host;
        var from = _options.FromEmail;
        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from))
            throw new InvalidOperationException("Smtp:Host and Smtp:From must be configured.");

        using var message = new MailMessage(from, recipient, subject, body);
        using var client = new SmtpClient(host, _options.Port)
        {
            EnableSsl = _options.EnableSsl
        };
        var username = _options.UserName;
        var password = _options.Password;
        if (!string.IsNullOrWhiteSpace(username)) client.Credentials = new NetworkCredential(username, password);
        cancellationToken.ThrowIfCancellationRequested();
        await client.SendMailAsync(message);
        _logger.LogInformation("Authentication email sent to {Recipient}", recipient);
    }
}
