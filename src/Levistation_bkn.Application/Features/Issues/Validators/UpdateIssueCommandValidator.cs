using FluentValidation;
using Levistation_bkn.Application.Features.Issues.Commands;

namespace Levistation_bkn.Application.Features.Issues.Validators;

/// <summary>
/// Validador encargado de definir las reglas
/// de validaciÃ³n para la actualizaciÃ³n de incidencias.
/// </summary>
public class UpdateIssueCommandValidator : AbstractValidator<UpdateIssueCommand>
{
    /// <summary>
    /// Inicializa una nueva instancia del validador
    /// de actualizaciÃ³n de incidencias.
    /// </summary>
    public UpdateIssueCommandValidator()
    {
        RuleFor(command => command.ProjectId)
            .NotEmpty();

        RuleFor(command => command.IssueId)
            .NotEmpty();

        RuleFor(command => command.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(command => command.Description)
            .MaximumLength(2000);
    }
}
