using Levistation_bkn.Application.Features.Users.Commands;
using Levistation_bkn.Application.Features.Users.Validators;

namespace Levistation_bkn.UnitTests.Application.Features.Users;

public class RegisterUserCommandValidatorTests
{
    private readonly RegisterUserCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidCommand_ReturnsNoErrors()
    {
        var result = _validator.Validate(new RegisterUserCommand("Ruben", "ruben@example.com", "secret123", "Acme"));
        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("", "ruben@example.com", "secret123")]
    [InlineData("R", "ruben@example.com", "secret123")]
    [InlineData("Ruben", "", "secret123")]
    [InlineData("Ruben", "not-an-email", "secret123")]
    [InlineData("Ruben", "ruben@example.com", "12345")]
    public void Validate_WithInvalidCoreData_ReturnsErrors(string name, string email, string password)
    {
        var result = _validator.Validate(new RegisterUserCommand(name, email, password));
        Assert.False(result.IsValid);
    }
}

