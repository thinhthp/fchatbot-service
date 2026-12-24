namespace FChat.Application.Abstractions.Auth;

public interface IAuthService
{
    Task<AuthOperationResult> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<AuthOperationResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<AuthOperationResult> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default);
    Task<AuthOperationResult> ConfirmEmailAsync(Guid userId, string token);
    Task<AuthOperationResult> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default);
    Task<AuthOperationResult> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default);
}
