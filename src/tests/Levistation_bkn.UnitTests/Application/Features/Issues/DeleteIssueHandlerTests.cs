using Levistation_bkn.Application.Exceptions;
using Levistation_bkn.Application.Features.Issues.Commands;
using Levistation_bkn.Application.Features.Issues.Handlers;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.UnitTests.Application.Features.Issues;

public class DeleteIssueHandlerTests
{
    [Fact]
    public async Task Handle_WhenIssueExists_RemovesIssue()
    {
        var tenantId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        var issue = new Issue(tenantId, projectId, "Broken login", "Old");
        var repository = new InMemoryIssueRepository(issue);
        var handler = new DeleteIssueHandler(
            new StubCurrentTenantService(tenantId),
            repository,
            new AllowTenantAuthorizationService(),
            new SpyUnitOfWork());

        await handler.Handle(new DeleteIssueCommand(projectId, issue.Id), CancellationToken.None);

        Assert.Empty(repository.Issues);
    }

    [Fact]
    public async Task Handle_WhenIssueDoesNotExist_ThrowsNotFoundException()
    {
        var tenantId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        var handler = new DeleteIssueHandler(
            new StubCurrentTenantService(tenantId),
            new InMemoryIssueRepository(),
            new AllowTenantAuthorizationService(),
            new SpyUnitOfWork());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new DeleteIssueCommand(projectId, Guid.NewGuid()), CancellationToken.None));
    }

    private sealed class StubCurrentTenantService : ICurrentTenantService
    {
        public StubCurrentTenantService(Guid? tenantId)
        {
            TenantId = tenantId;
        }

        public Guid? TenantId { get; }
    }

    private sealed class AllowTenantAuthorizationService : ITenantAuthorizationService
    {
        public Task EnsureMinimumRoleAsync(TenantRole requiredRole, CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class InMemoryIssueRepository : IIssueRepository
    {
        public List<Issue> Issues { get; } = new();

        public InMemoryIssueRepository(params Issue[] issues)
        {
            Issues.AddRange(issues);
        }

        public Task<Issue> AddAsync(Issue issue, CancellationToken cancellationToken)
        {
            Issues.Add(issue);
            return Task.FromResult(issue);
        }

        public Task<Issue?> GetByIdAsync(Guid tenantId, Guid projectId, Guid issueId, CancellationToken cancellationToken)
        {
            return Task.FromResult(Issues.FirstOrDefault(issue =>
                issue.TenantId == tenantId && issue.ProjectId == projectId && issue.Id == issueId));
        }

        public Task<IReadOnlyList<Issue>> GetByProjectIdAsync(Guid tenantId, Guid projectId, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<Issue>>(Issues.Where(issue => issue.TenantId == tenantId && issue.ProjectId == projectId).ToList());
        }

        public void Remove(Issue issue)
        {
            Issues.Remove(issue);
        }
    }

    private sealed class SpyUnitOfWork : IUnitOfWork
    {
        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}

