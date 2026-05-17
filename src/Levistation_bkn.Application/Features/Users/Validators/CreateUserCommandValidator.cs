using FluentValidation;
using Levistation_bkn.Application.Features.Users.Commands;

namespace Levistation_bkn.Application.Features.Users.Validators;

/// <summary>
/// Validador encargado de definir las reglas
/// de validaciÃ³n para la creaciÃ³n de usuarios.
/// </summary>
public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    /// <summary>
    /// Inicializa una nueva instancia del validador
    /// de creaciÃ³n de usuarios.
    /// </summary>
    public CreateUserCommandValidator()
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

        RuleFor(x => x.Role)
            .IsInEnum();
    }
}

