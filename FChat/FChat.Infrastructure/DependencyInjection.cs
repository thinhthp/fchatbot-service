using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using FChat.Application.Abstractions.Auth;
using FChat.Application.Abstractions.Mailing;
using FChat.Domain.Entities.Identity;
using FChat.Infrastructure.Services;
using FChat.Infrastructure.Persistence;
using FChat.Infrastructure.Persistence.Repositories;
using FChat.Application.Abstractions.Persistence;
using FChat.Application.Abstractions.Outbox;
using FChat.Infrastructure.Outbox;
using FChat.Infrastructure.Outbox.Consumers.Mailing;

namespace FChat.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(configuration);

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' was not found.");
            }

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(connectionString,
                                  o => o.UseVector()));

            services.AddIdentityCore<ApplicationUser>(options =>
                {
                    options.User.RequireUniqueEmail = true;
                    options.Password.RequiredLength = 8;
                    options.SignIn.RequireConfirmedEmail = true;
                })
                .AddRoles<ApplicationRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddTokenProvider<DataProtectorTokenProvider<ApplicationUser>>(TokenOptions.DefaultProvider);

            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IEmailSender, SmtpEmailSender>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IOutboxWriter, OutboxWriter>();
            services.AddKeyedScoped<IOutboxConsumer, EmailRequestedConsumer>(EmailRequestedConsumer.EventName);
            services.AddHostedService<OutboxProcessor>();

            return services;
        }
    }
}
