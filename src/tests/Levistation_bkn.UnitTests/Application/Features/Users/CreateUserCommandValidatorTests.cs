using Levistation_bkn.Application.Features.Users.Commands;
using Levistation_bkn.Application.Features.Users.Validators;
using Levistation_bkn.Domain.Entities;

namespace Levistation_bkn.UnitTests.Application.Features.Users;

public class CreateUserCommandValidatorTests
{
    private readonly CreateUserCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidCommand_ReturnsNoErrors()
    {
        var command = new CreateUserCommand(
            "Ruben",
            "ruben@example.com",
            "secret123",
            UserRole.Admin);

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("", "ruben@example.com", "secret123")]
    [InlineData("R", "ruben@example.com", "secret123")]
    [InlineData("Ruben", "", "secret123")]
    [InlineData("Ruben", "not-an-email", "secret123")]
    [InlineData("Ruben", "ruben@example.com", "12345")]
    public void Validate_WithInvalidCommand_ReturnsErrors(string name, string email, string password)
    {
        var command = new CreateUserCommand(name, email, password);

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_WithInvalidRole_ReturnsError()
    {
        var command = new CreateUserCommand(
            "Ruben",
            "ruben@example.com",
            "secret123",
            (UserRole)999);

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateUserCommand.Role));
    }
}

