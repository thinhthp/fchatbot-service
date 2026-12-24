using Microsoft.AspNetCore.Mvc;
using FChat.Application.Abstractions.Auth;

namespace FChat.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public Task<AuthOperationResult> Register(RegisterRequest request, CancellationToken cancellationToken) => _authService.RegisterAsync(request, cancellationToken);

        [HttpPost("login")]
        public Task<AuthOperationResult> Login(LoginRequest request, CancellationToken cancellationToken) => _authService.LoginAsync(request, cancellationToken);

        [HttpPost("refresh")]
        public Task<AuthOperationResult> Refresh(RefreshTokenRequest request, CancellationToken cancellationToken) => _authService.RefreshAsync(request, cancellationToken);

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] Guid userId, [FromQuery] string token)
        {
            var result = await _authService.ConfirmEmailAsync(userId, token);
            return Redirect(result.Message!);
        }

        [HttpPost("forgot-password")]
        public Task<AuthOperationResult> ForgotPassword(ForgotPasswordRequest request, CancellationToken cancellationToken) => _authService.ForgotPasswordAsync(request, cancellationToken);

        [HttpPost("reset-password")]
        public Task<AuthOperationResult> ResetPassword(ResetPasswordRequest request, CancellationToken cancellationToken) => _authService.ResetPasswordAsync(request, cancellationToken);
    }
}
