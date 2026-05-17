using FluentValidation;
using Levistation_bkn.Application.Features.Projects.Commands;

namespace Levistation_bkn.Application.Features.Projects.Validators;

/// <summary>
/// Validador encargado de definir las reglas
/// de validaciÃ³n para la creaciÃ³n de proyectos.
/// </summary>
public class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommand>
{
    /// <summary>
    /// Inicializa una nueva instancia del validador
    /// de creaciÃ³n de proyectos.
    /// </summary>
    public CreateProjectCommandValidator()
    {
        RuleFor(command => command.Name)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(120);

        RuleFor(command => command.Description)
            .MaximumLength(1000);
    }
}
