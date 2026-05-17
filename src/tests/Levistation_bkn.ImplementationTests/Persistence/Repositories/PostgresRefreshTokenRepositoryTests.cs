using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Persistence.Contexts;
using Levistation_bkn.Persistence.Repositories;

namespace Levistation_bkn.ImplementationTests.Persistence.Repositories;

public class PostgresRefreshTokenRepositoryTests
{
    [Fact]
    public async Task AddAsync_PersistsRefreshToken()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new PostgresRefreshTokenRepository(database.Context);
        var refreshToken = new RefreshToken(Guid.NewGuid(), "refresh-token", 60);

        var savedToken = await repository.AddAsync(refreshToken, CancellationToken.None);
        await database.Context.SaveChangesAsync();

        Assert.Equal(refreshToken.Id, savedToken.Id);
        var persistedToken = await database.Context.RefreshTokens.SingleAsync();
        Assert.Equal("refresh-token", persistedToken.Token);
        Assert.True(persistedToken.IsActive);
    }

    [Fact]
    public async Task GetByTokenAsync_WhenTokenExists_ReturnsRefreshToken()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var refreshToken = new RefreshToken(Guid.NewGuid(), "refresh-token", 60);
        database.Context.RefreshTokens.Add(refreshToken);
        await database.Context.SaveChangesAsync();
        database.Context.ChangeTracker.Clear();
        var repository = new PostgresRefreshTokenRepository(database.Context);

        var result = await repository.GetByTokenAsync("refresh-token", CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(refreshToken.Id, result.Id);
    }

    [Fact]
    public async Task UpdateAsync_PersistsRevokedToken()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var refreshToken = new RefreshToken(Guid.NewGuid(), "refresh-token", 60);
        database.Context.RefreshTokens.Add(refreshToken);
        await database.Context.SaveChangesAsync();
        var repository = new PostgresRefreshTokenRepository(database.Context);

        refreshToken.Revoke();
        await repository.UpdateAsync(refreshToken, CancellationToken.None);
        await database.Context.SaveChangesAsync();
        database.Context.ChangeTracker.Clear();

        var persistedToken = await database.Context.RefreshTokens.SingleAsync();
        Assert.True(persistedToken.IsRevoked);
        Assert.False(persistedToken.IsActive);
    }

    private sealed class SqliteTestDatabase : IAsyncDisposable
    {
        private readonly SqliteConnection _connection;

        private SqliteTestDatabase(SqliteConnection connection, Levistation_bknDbContext context)
        {
            _connection = connection;
            Context = context;
        }

        public Levistation_bknDbContext Context { get; }

        public static async Task<SqliteTestDatabase> CreateAsync()
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<Levistation_bknDbContext>()
                .UseSqlite(connection)
                .Options;

            var context = new Levistation_bknDbContext(options);
            await context.Database.EnsureCreatedAsync();

            return new SqliteTestDatabase(connection, context);
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }
}

