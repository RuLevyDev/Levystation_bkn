using Levistation_bkn.Infrastructure.Security;

namespace Levistation_bkn.ImplementationTests.Infrastructure.Security;

public class BCryptPasswordHasherImplementationTests
{
    [Fact]
    public void Hash_And_Verify_UseRealBCryptImplementation()
    {
        var hasher = new BCryptPasswordHasher();

        var hash = hasher.Hash("secret123");

        Assert.NotEqual("secret123", hash);
        Assert.True(hasher.Verify("secret123", hash));
        Assert.False(hasher.Verify("wrong-password", hash));
    }
}

