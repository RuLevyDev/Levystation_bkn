using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Levistation_bkn.Abstractions.Execution;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Persistence.Contexts;

namespace Levistation_bkn.ImplementationTests.Persistence.Contexts;

public class Levistation_bknDbContextIssueQueryFilterTests
{
    [Fact]
    public async Task IssuesQueryFilter_WhenTenantContextExists_ReturnsOnlyCurrentTenantIssues()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var currentTenant = new Tenant("Acme", "acme");
        var otherTenant = new Tenant("Beta", "beta");
        var currentProject = new Project(currentTenant.Id, "Platform");
        var otherProject = new Project(otherTenant.Id, "Backoffice");
        var context = database.CreateContext(new StubTenantExecutionContext(currentTenant.Id));

        context.Tenants.Add(currentTenant);
        context.Tenants.Add(otherTenant);
        context.Projects.Add(currentProject);
        context.Projects.Add(otherProject);
        context.Issues.Add(new Issue(currentTenant.Id, currentProject.Id, "Broken login"));
        context.Issues.Add(new Issue(otherTenant.Id, otherProject.Id, "Other issue"));
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var issues = await context.Issues
            .OrderBy(issue => issue.Title)
            .ToListAsync();

        var issue = Assert.Single(issues);
        Assert.Equal("Broken login", issue.Title);
    }

    private sealed class StubTenantExecutionContext : ITenantExecutionContext
    {
        public StubTenantExecutionContext(Guid? tenantId)
        {
            TenantId = tenantId;
        }

        public Guid? TenantId { get; }
    }

    private sealed class SqliteTestDatabase : IAsyncDisposable
    {
        private readonly SqliteConnection _connection;

        private SqliteTestDatabase(SqliteConnection connection)
        {
            _connection = connection;
        }

        public static async Task<SqliteTestDatabase> CreateAsync()
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            return new SqliteTestDatabase(connection);
        }

        public Levistation_bknDbContext CreateContext(ITenantExecutionContext tenantExecutionContext)
        {
            var options = new DbContextOptionsBuilder<Levistation_bknDbContext>()
                .UseSqlite(_connection)
                .Options;

            var context = new Levistation_bknDbContext(options, tenantExecutionContext);
            context.Database.EnsureCreated();
            return context;
        }

        public async ValueTask DisposeAsync()
        {
            await _connection.DisposeAsync();
        }
    }
}

