namespace FChat.Infrastructure.Configuration.Options;

public sealed class SmtpOptions
{
    public const string SectionName = "Smtp";

    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string FromEmail { get; set; } = string.Empty;
    public string? UserName { get; set; }
    public string? Password { get; set; }
    public string ConfirmEmailRedirectUrl { get; set; } = string.Empty;
    public string ApiBaseUrl { get; set; } = string.Empty;
    public string PasswordResetRedirectUrl { get; set; } = string.Empty;
}
