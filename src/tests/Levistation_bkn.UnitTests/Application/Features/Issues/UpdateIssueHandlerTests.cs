using Levistation_bkn.Application.Exceptions;
using Levistation_bkn.Application.Features.Issues.Commands;
using Levistation_bkn.Application.Features.Issues.Handlers;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.UnitTests.Application.Features.Issues;

public class UpdateIssueHandlerTests
{
    [Fact]
    public async Task Handle_WhenIssueExists_UpdatesFields()
    {
        var tenantId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        var issue = new Issue(tenantId, projectId, "Broken login", "Old");
        var handler = new UpdateIssueHandler(
            new StubCurrentTenantService(tenantId),
            new InMemoryIssueRepository(issue),
            new AllowTenantAuthorizationService(),
            new SpyUnitOfWork());

        await handler.Handle(new UpdateIssueCommand(projectId, issue.Id, "Broken login flow", "New", IssueStatus.InProgress), CancellationToken.None);

        Assert.Equal("Broken login flow", issue.Title);
        Assert.Equal("New", issue.Description);
        Assert.Equal(IssueStatus.InProgress, issue.Status);
    }

    [Fact]
    public async Task Handle_WhenIssueDoesNotExist_ThrowsNotFoundException()
    {
        var tenantId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        var handler = new UpdateIssueHandler(
            new StubCurrentTenantService(tenantId),
            new InMemoryIssueRepository(),
            new AllowTenantAuthorizationService(),
            new SpyUnitOfWork());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new UpdateIssueCommand(projectId, Guid.NewGuid(), "Broken", "New", IssueStatus.Open), CancellationToken.None));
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
        private readonly List<Issue> _issues;

        public InMemoryIssueRepository(params Issue[] issues)
        {
            _issues = issues.ToList();
        }

        public Task<Issue> AddAsync(Issue issue, CancellationToken cancellationToken)
        {
            _issues.Add(issue);
            return Task.FromResult(issue);
        }

        public Task<Issue?> GetByIdAsync(Guid tenantId, Guid projectId, Guid issueId, CancellationToken cancellationToken)
        {
            return Task.FromResult(_issues.FirstOrDefault(issue =>
                issue.TenantId == tenantId && issue.ProjectId == projectId && issue.Id == issueId));
        }

        public Task<IReadOnlyList<Issue>> GetByProjectIdAsync(Guid tenantId, Guid projectId, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<Issue>>(_issues.Where(issue => issue.TenantId == tenantId && issue.ProjectId == projectId).ToList());
        }

        public void Remove(Issue issue)
        {
            _issues.Remove(issue);
        }
    }

    private sealed class SpyUnitOfWork : IUnitOfWork
    {
        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}

