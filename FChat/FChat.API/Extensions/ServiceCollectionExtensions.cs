using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace FChat.API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
        {
            var key = configuration["JwtSettings:Secret"];
            var issuer = configuration["JwtSettings:Issuer"] ?? "FChat";
            if (string.IsNullOrWhiteSpace(key) || key.Length < 32 || string.IsNullOrWhiteSpace(issuer))
                throw new InvalidOperationException("JwtSettings:Secret (at least 32 characters) must be configured.");

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme) // add the scheme
                .AddJwtBearer(options => options.TokenValidationParameters = new TokenValidationParameters // add the handler for the scheme
                {
                    ValidateIssuer = true, ValidateAudience = false, ValidateIssuerSigningKey = true,
                    ValidateLifetime = true, ValidIssuer = issuer,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                    ClockSkew = TimeSpan.FromSeconds(30)
                });
            services.AddAuthorization(); // add authorization services ([Authorize])
            return services;
        }
    }
}
