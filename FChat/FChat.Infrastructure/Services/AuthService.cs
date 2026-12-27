using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FChat.Application.Abstractions.Auth;
using FChat.Application.Abstractions.Outbox;
using FChat.Application.Abstractions.Outbox.Contracts.Mailing;
using FChat.Domain.Entities;
using FChat.Domain.Entities.Identity;
using FChat.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace FChat.Infrastructure.Services;

public sealed class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly ApplicationDbContext _db;
    private readonly IOutboxWriter _outboxWriter;
    private readonly IConfiguration _configuration; // yes, im not using the options pattern here, sue me
    private readonly ILogger<AuthService> _logger;

    public AuthService(UserManager<ApplicationUser> users, ApplicationDbContext db, IOutboxWriter outboxWriter,
        IConfiguration configuration, ILogger<AuthService> logger)
    {
        _users = users;
        _db = db;
        _outboxWriter = outboxWriter;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<AuthOperationResult> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return AuthOperationResult.Failure("Email and password are required.");

        var email = request.Email.Trim();

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = string.IsNullOrWhiteSpace(request.UserName)
                ? email
                : request.UserName.Trim(),
            Email = email
        };

        var result = await _users.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);
            return AuthOperationResult.Failure(
                string.Join(" ", result.Errors.Select(x => x.Description)));
        }

        var roleResult = await _users.AddToRoleAsync(user, "Student");
        if (!roleResult.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);
            return AuthOperationResult.Failure(
                string.Join(" ", roleResult.Errors.Select(x => x.Description)));
        }

        var token = await _users.GenerateEmailConfirmationTokenAsync(user);
        QueueTokenEmail(user, "Confirm your FChat account", "confirm-email", token);

        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return AuthOperationResult.Success(
            "Registration succeeded. Confirm your email before logging in.");
    }

    public async Task<AuthOperationResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _users.FindByEmailAsync(request.Email.Trim());
        if (user is null || !user.IsActive || !await _users.CheckPasswordAsync(user, request.Password))
            return AuthOperationResult.Failure("Invalid email or password.");
        if (!user.EmailConfirmed)
            return AuthOperationResult.Failure("Please confirm your email before logging in.");

        return await CreateAuthResponseAsync(user, cancellationToken);
    }

    public async Task<AuthOperationResult> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
    {
        var hash = Hash(request.RefreshToken);
        var stored = await _db.RefreshTokens.Include(x => x.User).SingleOrDefaultAsync(x => x.TokenHash == hash, cancellationToken);
        if (stored is null || !stored.IsActive || !stored.User.IsActive)
            return AuthOperationResult.Failure("Invalid or expired refresh token.");

        stored.RevokedAt = DateTimeOffset.UtcNow;
        var response = await CreateAuthResponseAsync(stored.User, cancellationToken);
        stored.ReplacedByTokenId = Guid.Parse(response.Response!.RefreshToken.Split('.')[0]);
        await _db.SaveChangesAsync(cancellationToken);
        return response;
    }

    public async Task<AuthOperationResult> ConfirmEmailAsync(Guid userId, string token)
    {
        var successUrl = _configuration["Smtp:ConfirmEmailRedirectUrl"];
        if (string.IsNullOrWhiteSpace(successUrl))
            throw new InvalidOperationException("Smtp:ConfirmEmailRedirectUrl must be configured.");

        var user = await _users.FindByIdAsync(userId.ToString());
        if (user is null || string.IsNullOrWhiteSpace(token))
            return AuthOperationResult.Failure("Invalid confirmation link.");

        var result = await _users.ConfirmEmailAsync(user, token);
        if (!result.Succeeded)
            return AuthOperationResult.Failure(
                string.Join("; ", result.Errors.Select(e => e.Description)));

        return AuthOperationResult.Success(successUrl);
    }

    public async Task<AuthOperationResult> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _users.FindByEmailAsync(request.Email.Trim());
        if (user is not null && user.EmailConfirmed && user.IsActive)
        {
            var token = await _users.GeneratePasswordResetTokenAsync(user);
            QueueTokenEmail(user, "Reset your FChat password", "reset-password", token);
            await _db.SaveChangesAsync(cancellationToken);
        }
        return AuthOperationResult.Success("If the account exists, password reset instructions have been sent.");
    }

    public async Task<AuthOperationResult> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _users.FindByIdAsync(request.UserId.ToString());
        if (user is null) return AuthOperationResult.Failure("Invalid password reset request.");
        var result = await _users.ResetPasswordAsync(user, request.Token, request.NewPassword);

        if (!result.Succeeded)
            return AuthOperationResult.Failure(
                "Invalid or expired password reset token.");

        var now = DateTimeOffset.UtcNow;

        // Revoke all existing refresh tokens for the user
        await _db.RefreshTokens
            .Where(x => x.UserId == user.Id && x.RevokedAt == null)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.RevokedAt, now),
                cancellationToken);

        return AuthOperationResult.Success("Password reset successfully.");
    }

    private async Task<AuthOperationResult> CreateAuthResponseAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        var roles = await _users.GetRolesAsync(user);
        var key = _configuration["JwtSettings:Secret"];
        var issuer = _configuration["JwtSettings:Issuer"] ?? "FChat";
        if (string.IsNullOrWhiteSpace(key) || key.Length < 32 || string.IsNullOrWhiteSpace(issuer))
            throw new InvalidOperationException("JwtSettings:Secret (at least 32 characters) must be configured.");
        
        // Create a new access token
        var expires = DateTimeOffset.UtcNow.AddMinutes(ParseInt("JwtSettings:AccessTokenMinutes", 15));
        var claims = new List<Claim> { new(JwtRegisteredClaimNames.Sub, user.Id.ToString()), new(ClaimTypes.NameIdentifier, user.Id.ToString()), new(ClaimTypes.Email, user.Email!) };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256);
        var jwt = new JwtSecurityToken(issuer, issuer, claims, expires: expires.UtcDateTime, signingCredentials: credentials);
        var accessToken = new JwtSecurityTokenHandler().WriteToken(jwt);

        // Create a new refresh token
        var refresh = new RefreshToken { Id = Guid.NewGuid(), UserId = user.Id, ExpiresAt = DateTimeOffset.UtcNow.AddDays(ParseInt("JwtSettings:RefreshTokenDays", 30)) };
        var rawRefresh = $"{refresh.Id}.{Convert.ToBase64String(RandomNumberGenerator.GetBytes(48))}";
        refresh.TokenHash = Hash(rawRefresh);
        _db.RefreshTokens.Add(refresh);
        await _db.SaveChangesAsync(cancellationToken);
        return AuthOperationResult.Success(new AuthResponse(accessToken, rawRefresh, expires, user.Id.ToString(), user.Email!, roles.ToArray()));
    }

    private void QueueTokenEmail(ApplicationUser user, string subject, string action, string token)
    {
        var isConfirmEmail = action == "confirm-email";
        var configKey = isConfirmEmail ? "Smtp:ApiBaseUrl" : "Smtp:PasswordResetRedirectUrl";
        var baseUrl = _configuration[configKey]?.TrimEnd('/');

        if (string.IsNullOrWhiteSpace(baseUrl))
            throw new InvalidOperationException($"{configKey} must be configured.");

        var targetUrl = isConfirmEmail ? $"{baseUrl}/api/auth/confirm-email" : baseUrl;
        var url = QueryHelpers.AddQueryString(targetUrl, new Dictionary<string, string?>
        {
            ["userId"] = user.Id.ToString(),
            ["token"] = token
        });

        var payload = JsonSerializer.Serialize(new EmailRequested(
            user.Email!,
            subject,
            $"Use this link to continue: {url}"));

        _outboxWriter.Enqueue(new OutboxMessage
        {
            EventType = EmailRequested.EventType,
            Payload = payload
        });
    }

    private static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));

    private int ParseInt(string key, int fallback) => int.TryParse(_configuration[key], out var value) ? value : fallback;
}
