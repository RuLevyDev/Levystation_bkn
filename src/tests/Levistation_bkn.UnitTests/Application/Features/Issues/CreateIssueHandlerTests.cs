using Levistation_bkn.Application.Features.Issues.Commands;
using Levistation_bkn.Application.Features.Issues.Handlers;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.UnitTests.Application.Features.Issues;

public class CreateIssueHandlerTests
{
    [Fact]
    public async Task Handle_WhenCallerIsMember_CreatesIssueForCurrentProject()
    {
        var tenantId = Guid.NewGuid();
        var project = new Project(tenantId, "Platform");
        var issueRepository = new InMemoryIssueRepository();
        var handler = new CreateIssueHandler(
            new StubCurrentTenantService(tenantId),
            new InMemoryProjectRepository(project),
            issueRepository,
            new AllowTenantAuthorizationService(),
            new SpyUnitOfWork());

        var issueId = await handler.Handle(new CreateIssueCommand(project.Id, "Broken login", "Investigate token flow"), CancellationToken.None);

        var issue = Assert.Single(issueRepository.Issues);
        Assert.Equal(issueId, issue.Id);
        Assert.Equal(project.Id, issue.ProjectId);
        Assert.Equal("Broken login", issue.Title);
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

    private sealed class InMemoryProjectRepository : IProjectRepository
    {
        private readonly List<Project> _projects;

        public InMemoryProjectRepository(params Project[] projects)
        {
            _projects = projects.ToList();
        }

        public Task<Project> AddAsync(Project project, CancellationToken cancellationToken)
        {
            _projects.Add(project);
            return Task.FromResult(project);
        }

        public Task<Project?> GetByIdAsync(Guid tenantId, Guid projectId, CancellationToken cancellationToken)
        {
            return Task.FromResult(_projects.FirstOrDefault(project => project.TenantId == tenantId && project.Id == projectId));
        }

        public Task<IReadOnlyList<Project>> GetByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<Project>>(_projects.Where(project => project.TenantId == tenantId).ToList());
        }

        public void Remove(Project project)
        {
            _projects.Remove(project);
        }
    }

    private sealed class InMemoryIssueRepository : IIssueRepository
    {
        public List<Issue> Issues { get; } = new();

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

