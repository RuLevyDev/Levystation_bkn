using Levistation_bkn.Application.Exceptions;
using Levistation_bkn.Application.Features.Projects.Commands;
using Levistation_bkn.Application.Features.Projects.Handlers;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.UnitTests.Application.Features.Projects;

public class UpdateProjectHandlerTests
{
    [Fact]
    public async Task Handle_WhenProjectExists_UpdatesNameAndDescription()
    {
        var tenantId = Guid.NewGuid();
        var project = new Project(tenantId, "Platform", "Old");
        var repository = new InMemoryProjectRepository(project);
        var unitOfWork = new SpyUnitOfWork();
        var handler = new UpdateProjectHandler(
            new StubCurrentTenantService(tenantId),
            repository,
            new AllowTenantAuthorizationService(),
            unitOfWork);

        await handler.Handle(new UpdateProjectCommand(project.Id, "Platform V2", "Updated"), CancellationToken.None);

        Assert.Equal("Platform V2", project.Name);
        Assert.Equal("Updated", project.Description);
        Assert.True(unitOfWork.SaveChangesCalled);
    }

    [Fact]
    public async Task Handle_WhenProjectDoesNotExist_ThrowsNotFoundException()
    {
        var tenantId = Guid.NewGuid();
        var handler = new UpdateProjectHandler(
            new StubCurrentTenantService(tenantId),
            new InMemoryProjectRepository(),
            new AllowTenantAuthorizationService(),
            new SpyUnitOfWork());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new UpdateProjectCommand(Guid.NewGuid(), "Platform", "Updated"), CancellationToken.None));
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

