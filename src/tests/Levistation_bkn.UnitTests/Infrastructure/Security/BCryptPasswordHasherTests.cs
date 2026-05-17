using Levistation_bkn.Infrastructure.Security;

namespace Levistation_bkn.UnitTests.Infrastructure.Security;

public class BCryptPasswordHasherTests
{
    [Fact]
    public void Hash_ReturnsHashDifferentFromPlainPassword()
    {
        var hasher = new BCryptPasswordHasher();

        var hash = hasher.Hash("secret123");

        Assert.NotEqual("secret123", hash);
        Assert.False(string.IsNullOrWhiteSpace(hash));
    }

    [Fact]
    public void Verify_WithCorrectPassword_ReturnsTrue()
    {
        var hasher = new BCryptPasswordHasher();
        var hash = hasher.Hash("secret123");

        var isValid = hasher.Verify("secret123", hash);

        Assert.True(isValid);
    }

    [Fact]
    public void Verify_WithWrongPassword_ReturnsFalse()
    {
        var hasher = new BCryptPasswordHasher();
        var hash = hasher.Hash("secret123");

        var isValid = hasher.Verify("wrong-password", hash);

        Assert.False(isValid);
    }
}

