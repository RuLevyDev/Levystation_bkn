using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Persistence.Contexts;
using Levistation_bkn.Persistence.Repositories;

namespace Levistation_bkn.ImplementationTests.Persistence.Repositories;

public class PostgresUserRepositoryTests
{
    [Fact]
    public async Task AddAsync_PersistsUser()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new PostgresUserRepository(database.Context);
        var user = new User("Ruben", "ruben@example.com", "password-hash", UserRole.Admin);

        var savedUser = await repository.AddAsync(user, CancellationToken.None);
        await database.Context.SaveChangesAsync();

        Assert.Equal(user.Id, savedUser.Id);
        var persistedUser = await database.Context.Users.SingleAsync();
        Assert.Equal("Ruben", persistedUser.Name);
        Assert.Equal("ruben@example.com", persistedUser.Email);
        Assert.Equal("password-hash", persistedUser.PasswordHash);
        Assert.Equal(UserRole.Admin, persistedUser.Role);
    }

    [Fact]
    public async Task GetByEmailAsync_WhenUserExists_ReturnsUser()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var user = new User("Ruben", "ruben@example.com", "password-hash");
        database.Context.Users.Add(user);
        await database.Context.SaveChangesAsync();
        database.Context.ChangeTracker.Clear();
        var repository = new PostgresUserRepository(database.Context);

        var result = await repository.GetByEmailAsync("ruben@example.com", CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(user.Id, result.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WhenUserDoesNotExist_ReturnsNull()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new PostgresUserRepository(database.Context);

        var result = await repository.GetByIdAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Null(result);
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

