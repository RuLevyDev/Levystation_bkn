using Levistation_bkn.Application.Exceptions;
using Levistation_bkn.Application.Features.Projects.Commands;
using Levistation_bkn.Application.Features.Projects.Handlers;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.UnitTests.Application.Features.Projects;

public class DeleteProjectHandlerTests
{
    [Fact]
    public async Task Handle_WhenProjectExists_RemovesProject()
    {
        var tenantId = Guid.NewGuid();
        var project = new Project(tenantId, "Platform", "Old");
        var repository = new InMemoryProjectRepository(project);
        var unitOfWork = new SpyUnitOfWork();
        var handler = new DeleteProjectHandler(
            new StubCurrentTenantService(tenantId),
            repository,
            new AllowTenantAuthorizationService(),
            unitOfWork);

        await handler.Handle(new DeleteProjectCommand(project.Id), CancellationToken.None);

        Assert.Empty(repository.Projects);
        Assert.True(unitOfWork.SaveChangesCalled);
    }

    [Fact]
    public async Task Handle_WhenProjectDoesNotExist_ThrowsNotFoundException()
    {
        var tenantId = Guid.NewGuid();
        var handler = new DeleteProjectHandler(
            new StubCurrentTenantService(tenantId),
            new InMemoryProjectRepository(),
            new AllowTenantAuthorizationService(),
            new SpyUnitOfWork());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new DeleteProjectCommand(Guid.NewGuid()), CancellationToken.None));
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

        public InMemoryProjectRepository(params Project[] projects)
        {
            Projects.AddRange(projects);
        }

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

