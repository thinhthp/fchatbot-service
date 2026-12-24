using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FChat.Infrastructure.Persistence;

/// <summary>
/// This class is used to create an instance of the ApplicationDbContext at design time.
/// </summary>
public sealed class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("FCHAT_DEFAULT_CONNECTION")
            ?? "Host=localhost;Port=5432;Database=fchat_clean;Username=postgres;Password=12345";
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(connectionString, options => options.UseVector())
            .Options;
        return new ApplicationDbContext(options);
    }
}
