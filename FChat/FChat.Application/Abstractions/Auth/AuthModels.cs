namespace FChat.Application.Abstractions.Auth;

public sealed record RegisterRequest(string Email, string Password, string? UserName);

public sealed record LoginRequest(string Email, string Password);

public sealed record RefreshTokenRequest(string RefreshToken);

public sealed record ConfirmEmailRequest(Guid UserId, string Token);

public sealed record ForgotPasswordRequest(string Email);

public sealed record ResetPasswordRequest(Guid UserId, string Token, string NewPassword);

public sealed record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTimeOffset AccessTokenExpiresAt,
    string UserId,
    string Email,
    IReadOnlyCollection<string> Roles);

public sealed record AuthOperationResult(bool Succeeded, string? Error = null, AuthResponse? Response = null, string? Message = null)
{
    public static AuthOperationResult Success(AuthResponse response) => new(true, Response: response);
    public static AuthOperationResult Success(string message) => new(true, Message: message);
    public static AuthOperationResult Failure(string error) => new(false, error);
}
