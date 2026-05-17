using FluentValidation;
using Levistation_bkn.Application.Features.Issues.Commands;

namespace Levistation_bkn.Application.Features.Issues.Validators;

/// <summary>
/// Validador encargado de definir las reglas
/// de validaciÃ³n para la creaciÃ³n de incidencias.
/// </summary>
public class CreateIssueCommandValidator : AbstractValidator<CreateIssueCommand>
{
    /// <summary>
    /// Inicializa una nueva instancia del validador
    /// de creaciÃ³n de incidencias.
    /// </summary>
    public CreateIssueCommandValidator()
    {
        RuleFor(command => command.ProjectId)
            .NotEmpty();

        RuleFor(command => command.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(command => command.Description)
            .MaximumLength(2000);
    }
}
