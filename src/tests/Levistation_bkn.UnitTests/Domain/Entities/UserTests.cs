using Levistation_bkn.Domain.Entities;

namespace Levistation_bkn.UnitTests.Domain.Entities;

public class UserTests
{
    [Fact]
    public void Constructor_WithValidValues_CreatesUserWithDefaults()
    {
        var before = DateTime.UtcNow;

        var user = new User("Ruben", "ruben@example.com", "hashed-password");

        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal("Ruben", user.Name);
        Assert.Equal("ruben@example.com", user.Email);
        Assert.Equal("hashed-password", user.PasswordHash);
        Assert.Equal(UserRole.User, user.Role);
        Assert.True(user.CreatedAt >= before);
        Assert.True(user.CreatedAt <= DateTime.UtcNow);
    }

    [Fact]
    public void Constructor_WithExplicitRole_AssignsRole()
    {
        var user = new User("Admin", "admin@example.com", "hashed-password", UserRole.Admin);

        Assert.Equal(UserRole.Admin, user.Role);
    }

    [Theory]
    [InlineData(null, "email@example.com", "hash", "Name cannot be empty")]
    [InlineData("", "email@example.com", "hash", "Name cannot be empty")]
    [InlineData("Name", null, "hash", "Email cannot be empty")]
    [InlineData("Name", "", "hash", "Email cannot be empty")]
    [InlineData("Name", "email@example.com", null, "Password hash cannot be empty")]
    [InlineData("Name", "email@example.com", "", "Password hash cannot be empty")]
    public void Constructor_WithInvalidRequiredValues_ThrowsArgumentException(
        string? name,
        string? email,
        string? passwordHash,
        string expectedMessage)
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            new User(name!, email!, passwordHash!));

        Assert.Contains(expectedMessage, exception.Message);
    }

    [Fact]
    public void SetRole_ChangesUserRole()
    {
        var user = new User("Ruben", "ruben@example.com", "hashed-password");

        user.SetRole(UserRole.Admin);

        Assert.Equal(UserRole.Admin, user.Role);
    }
}

