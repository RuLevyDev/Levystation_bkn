using Levistation_bkn.Domain.Entities;

namespace Levistation_bkn.UnitTests.Domain.Entities;

public class RefreshTokenTests
{
    [Fact]
    public void Constructor_WithValidValues_CreatesActiveToken()
    {
        var userId = Guid.NewGuid();
        var before = DateTime.UtcNow;

        var refreshToken = new RefreshToken(userId, "token-value", 30);

        Assert.NotEqual(Guid.Empty, refreshToken.Id);
        Assert.Equal(userId, refreshToken.UserId);
        Assert.Equal("token-value", refreshToken.Token);
        Assert.True(refreshToken.CreatedAt >= before);
        Assert.True(refreshToken.ExpiresAt >= refreshToken.CreatedAt.AddMinutes(30).AddSeconds(-1));
        Assert.False(refreshToken.IsExpired);
        Assert.False(refreshToken.IsRevoked);
        Assert.True(refreshToken.IsActive);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WithNonPositiveExpiration_ThrowsArgumentOutOfRangeException(int expireMinutes)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new RefreshToken(Guid.NewGuid(), "token-value", expireMinutes));

        Assert.Equal("expireMinutes", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithNullToken_ThrowsArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new RefreshToken(Guid.NewGuid(), null!, 30));

        Assert.Equal("token", exception.ParamName);
    }

    [Fact]
    public void Revoke_MarksTokenAsRevokedAndInactive()
    {
        var refreshToken = new RefreshToken(Guid.NewGuid(), "token-value", 30);

        refreshToken.Revoke();

        Assert.True(refreshToken.IsRevoked);
        Assert.False(refreshToken.IsActive);
        Assert.NotNull(refreshToken.RevokedAt);
    }
}

