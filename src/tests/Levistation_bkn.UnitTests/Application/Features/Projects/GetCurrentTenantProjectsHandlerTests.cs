using Levistation_bkn.Application.Features.Projects.Handlers;
using Levistation_bkn.Application.Features.Projects.Queries;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.UnitTests.Application.Features.Projects;

public class GetCurrentTenantProjectsHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsProjectsForCurrentTenant()
    {
        var tenantId = Guid.NewGuid();
        var otherTenantId = Guid.NewGuid();
        var handler = new GetCurrentTenantProjectsHandler(
            new StubCurrentTenantService(tenantId),
            new InMemoryProjectRepository(
                new Project(tenantId, "API"),
                new Project(otherTenantId, "Other")));

        var result = await handler.Handle(new GetCurrentTenantProjectsQuery(), CancellationToken.None);

        var project = Assert.Single(result);
        Assert.Equal("API", project.Name);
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
}

