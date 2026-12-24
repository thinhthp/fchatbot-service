using System.Net;
using System.Net.Mail;
using FChat.Application.Abstractions.Mailing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace FChat.Infrastructure.Services;

public sealed class SmtpEmailSender : IEmailSender
{
    private readonly IConfiguration _configuration; // yes, im not using the options pattern here, sue me
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IConfiguration configuration, ILogger<SmtpEmailSender> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken = default)
    {
        var host = _configuration["Smtp:Host"];
        var from = _configuration["Smtp:FromEmail"];
        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from))
            throw new InvalidOperationException("Smtp:Host and Smtp:From must be configured.");

        using var message = new MailMessage(from, recipient, subject, body);
        using var client = new SmtpClient(host, int.TryParse(_configuration["Smtp:Port"], out var port) ? port : 587)
        {
            EnableSsl = !bool.TryParse(_configuration["Smtp:EnableSsl"], out var ssl) || ssl
        };
        var username = _configuration["Smtp:UserName"];
        var password = _configuration["Smtp:Password"];
        if (!string.IsNullOrWhiteSpace(username)) client.Credentials = new NetworkCredential(username, password);
        cancellationToken.ThrowIfCancellationRequested();
        await client.SendMailAsync(message);
        _logger.LogInformation("Authentication email sent to {Recipient}", recipient);
    }
}
