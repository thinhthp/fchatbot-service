using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using FChat.Infrastructure.Configuration.Options;
using Microsoft.Extensions.Options;

namespace FChat.API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApiServices(this IServiceCollection services)
        {
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme) // add the scheme
                .AddJwtBearer();                                               // add the handler for the scheme
            services.AddOptions<JwtBearerOptions>()
                .Configure<IOptions<JwtOptions>>((jwtBearerOptions, jwtOptions) =>
                {
                    var options = jwtOptions.Value;
                    if (string.IsNullOrWhiteSpace(options.Secret) || options.Secret.Length < 32 ||
                        string.IsNullOrWhiteSpace(options.Issuer))
                        throw new InvalidOperationException("JwtSettings:Secret (at least 32 characters) must be configured.");

                    jwtBearerOptions.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true, ValidateAudience = false, ValidateIssuerSigningKey = true,
                        ValidateLifetime = true, ValidIssuer = options.Issuer,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Secret)),
                        ClockSkew = TimeSpan.FromSeconds(30)
                    };
                });
            services.AddAuthorization(); // add authorization services ([Authorize])
            return services;
        }
    }
}
