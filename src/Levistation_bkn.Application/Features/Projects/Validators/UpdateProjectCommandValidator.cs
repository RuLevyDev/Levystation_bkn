using FluentValidation;
using Levistation_bkn.Application.Features.Projects.Commands;

namespace Levistation_bkn.Application.Features.Projects.Validators;

/// <summary>
/// Validador encargado de definir las reglas
/// de validaciÃ³n para la actualizaciÃ³n de proyectos.
/// </summary>
public class UpdateProjectCommandValidator : AbstractValidator<UpdateProjectCommand>
{
    /// <summary>
    /// Inicializa una nueva instancia del validador
    /// de actualizaciÃ³n de proyectos.
    /// </summary>
    public UpdateProjectCommandValidator()
    {
        RuleFor(command => command.ProjectId)
            .NotEmpty();

        RuleFor(command => command.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(command => command.Description)
            .MaximumLength(2000);
    }
}
