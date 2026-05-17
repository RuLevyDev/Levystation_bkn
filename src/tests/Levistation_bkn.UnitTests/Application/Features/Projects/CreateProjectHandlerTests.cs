using Levistation_bkn.Application.Features.Projects.Commands;
using Levistation_bkn.Application.Features.Projects.Handlers;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.UnitTests.Application.Features.Projects;

public class CreateProjectHandlerTests
{
    [Fact]
    public async Task Handle_WhenCallerIsAdmin_CreatesProjectForCurrentTenant()
    {
        var tenantId = Guid.NewGuid();
        var repository = new InMemoryProjectRepository();
        var unitOfWork = new SpyUnitOfWork();
        var handler = new CreateProjectHandler(
            new StubCurrentTenantService(tenantId),
            repository,
            new AllowTenantAuthorizationService(),
            unitOfWork);

        var projectId = await handler.Handle(new CreateProjectCommand("Platform", "Backend SaaS"), CancellationToken.None);

        var project = Assert.Single(repository.Projects);
        Assert.Equal(projectId, project.Id);
        Assert.Equal(tenantId, project.TenantId);
        Assert.Equal("Platform", project.Name);
        Assert.True(unitOfWork.SaveChangesCalled);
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
        public Task EnsureMinimumRoleAsync(TenantRole requiredRole, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }

    private sealed class InMemoryProjectRepository : IProjectRepository
    {
        public List<Project> Projects { get; } = new();

        public Task<Project> AddAsync(Project project, CancellationToken cancellationToken)
        {
            Projects.Add(project);
            return Task.FromResult(project);
        }

        public Task<Project?> GetByIdAsync(Guid tenantId, Guid projectId, CancellationToken cancellationToken)
        {
            return Task.FromResult(Projects.FirstOrDefault(project => project.TenantId == tenantId && project.Id == projectId));
        }

        public Task<IReadOnlyList<Project>> GetByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<Project>>(Projects.Where(project => project.TenantId == tenantId).ToList());
        }

        public void Remove(Project project)
        {
            Projects.Remove(project);
        }
    }

    private sealed class SpyUnitOfWork : IUnitOfWork
    {
        public bool SaveChangesCalled { get; private set; }

        public Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            SaveChangesCalled = true;
            return Task.CompletedTask;
        }
    }
}

