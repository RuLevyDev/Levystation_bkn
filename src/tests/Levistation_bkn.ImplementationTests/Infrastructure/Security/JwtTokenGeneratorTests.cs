using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Infrastructure.Security;

namespace Levistation_bkn.ImplementationTests.Infrastructure.Security;

public class JwtTokenGeneratorTests
{
    [Fact]
    public void GenerateToken_CreatesValidSignedJwtWithUserClaims()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Issuer"] = "Levistation_bkn.Tests",
                ["Jwt:Audience"] = "Levistation_bkn.Tests.Users",
                ["Jwt:Key"] = "test-secret-key-with-enough-length-for-hmac",
                ["Jwt:ExpireMinutes"] = "60"
            })
            .Build();
        var generator = new JwtTokenGenerator(configuration);
        var user = new User("Ruben", "ruben@example.com", "password-hash", UserRole.Admin);

        var token = generator.GenerateToken(user);

        var principal = ValidateToken(token);
        Assert.Equal(user.Id.ToString(), principal.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        Assert.Equal("ruben@example.com", principal.FindFirst(ClaimTypes.Email)?.Value);
        Assert.Equal("Ruben", principal.FindFirst("name")?.Value);
        Assert.Equal(UserRole.Admin.ToString(), principal.FindFirst(ClaimTypes.Role)?.Value);
    }

    private static ClaimsPrincipal ValidateToken(string token)
    {
        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "Levistation_bkn.Tests",
            ValidAudience = "Levistation_bkn.Tests.Users",
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("test-secret-key-with-enough-length-for-hmac"))
        };

        return new JwtSecurityTokenHandler()
            .ValidateToken(token, validationParameters, out _);
    }
}

