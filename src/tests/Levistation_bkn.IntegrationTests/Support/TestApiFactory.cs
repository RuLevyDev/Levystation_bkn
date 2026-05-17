using System.Data.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Levistation_bkn.Persistence.Contexts;

namespace Levistation_bkn.IntegrationTests.Support;

public sealed class TestApiFactory : WebApplicationFactory<Program>
{
    private SqliteConnection? _connection;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Host=localhost;Database=NotUsedInTests",
                ["Jwt:Issuer"] = "Levistation_bkn.Tests",
                ["Jwt:Audience"] = "Levistation_bkn.Tests.Users",
                ["Jwt:Key"] = "test-secret-key-with-enough-length-for-hmac",
                ["Jwt:ExpireMinutes"] = "60",
                ["RefreshToken:ExpireMinutes"] = "120"
            });
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<Levistation_bknDbContext>>();
            services.RemoveAll<DbConnection>();

            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            services.AddSingleton<DbConnection>(_connection);
            services.AddDbContext<Levistation_bknDbContext>((provider, options) =>
            {
                options.UseSqlite(provider.GetRequiredService<DbConnection>());
            });
        });
    }

    public async Task ResetDatabaseAsync()
    {
        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<Levistation_bknDbContext>();

        await dbContext.Database.EnsureDeletedAsync();
        await dbContext.Database.EnsureCreatedAsync();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection?.Dispose();
        }
    }
}

