using Levistation_bkn.Application.Features.Issues.Handlers;
using Levistation_bkn.Application.Features.Issues.Queries;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.UnitTests.Application.Features.Issues;

public class GetCurrentProjectIssuesHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsIssuesForCurrentProject()
    {
        var tenantId = Guid.NewGuid();
        var project = new Project(tenantId, "Platform");
        var otherProject = new Project(tenantId, "Backoffice");
        var handler = new GetCurrentProjectIssuesHandler(
            new StubCurrentTenantService(tenantId),
            new InMemoryProjectRepository(project, otherProject),
            new InMemoryIssueRepository(
                new Issue(tenantId, project.Id, "Broken login"),
                new Issue(tenantId, otherProject.Id, "Other issue")));

        var result = await handler.Handle(new GetCurrentProjectIssuesQuery(project.Id), CancellationToken.None);

        var issue = Assert.Single(result);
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
}

