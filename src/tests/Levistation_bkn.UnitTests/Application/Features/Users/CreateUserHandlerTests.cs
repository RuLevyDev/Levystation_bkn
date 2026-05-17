using Levistation_bkn.Application.Features.Users.Commands;
using Levistation_bkn.Application.Features.Users.Handlers;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.UnitTests.Application.Features.Users;

public class CreateUserHandlerTests
{
    [Fact]
    public async Task Handle_WithNewEmail_HashesPasswordAndPersistsUser()
    {
        var repository = new InMemoryUserRepository();
        var passwordHasher = new StubPasswordHasher();
        var unitOfWork = new SpyUnitOfWork();
        var handler = new CreateUserHandler(repository, passwordHasher, unitOfWork);
        var command = new CreateUserCommand("Ruben", "ruben@example.com", "plain-password", UserRole.Admin);

        var userId = await handler.Handle(command, CancellationToken.None);

        var savedUser = Assert.Single(repository.Users);
        Assert.Equal(userId, savedUser.Id);
        Assert.Equal("Ruben", savedUser.Name);
        Assert.Equal("ruben@example.com", savedUser.Email);
        Assert.Equal("hashed:plain-password", savedUser.PasswordHash);
        Assert.Equal(UserRole.Admin, savedUser.Role);
        Assert.True(unitOfWork.SaveChangesCalled);
    }

    [Fact]
    public async Task Handle_WhenEmailAlreadyExists_ThrowsInvalidOperationException()
    {
        var repository = new InMemoryUserRepository();
        await repository.AddAsync(new User("Existing", "ruben@example.com", "hash"), CancellationToken.None);
        var handler = new CreateUserHandler(repository, new StubPasswordHasher(), new SpyUnitOfWork());
        var command = new CreateUserCommand("Ruben", "ruben@example.com", "plain-password");

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(command, CancellationToken.None));

        Assert.Contains("same email", exception.Message);
        Assert.Single(repository.Users);
    }

    private sealed class StubPasswordHasher : IPasswordHasher
    {
        public string Hash(string password)
        {
            return $"hashed:{password}";
        }

        public bool Verify(string password, string passwordHash)
        {
            return passwordHash == Hash(password);
        }
    }

    private sealed class InMemoryUserRepository : IUserRepository
    {
        public List<User> Users { get; } = new();

        public Task<User> AddAsync(User user, CancellationToken cancellationToken)
        {
            Users.Add(user);
            return Task.FromResult(user);
        }

        public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return Task.FromResult(Users.SingleOrDefault(user => user.Id == id));
        }

        public Task<IReadOnlyList<User>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<User>>(Users.Where(user => ids.Contains(user.Id)).ToList());
        }

        public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
        {
            return Task.FromResult(Users.SingleOrDefault(user => user.Email == email));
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

