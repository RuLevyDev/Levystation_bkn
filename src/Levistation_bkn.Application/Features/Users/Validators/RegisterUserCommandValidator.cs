using FluentValidation;
using Levistation_bkn.Application.Features.Users.Commands;

namespace Levistation_bkn.Application.Features.Users.Validators;

/// <summary>
/// Validador encargado de definir las reglas
/// de validaciÃ³n para el registro self-service de usuarios.
/// </summary>
public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    /// <summary>
    /// Inicializa una nueva instancia del validador
    /// de registro de usuarios.
    /// </summary>
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(100);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(6);

        RuleFor(x => x.TenantName)
            .MaximumLength(120);
    }
}
