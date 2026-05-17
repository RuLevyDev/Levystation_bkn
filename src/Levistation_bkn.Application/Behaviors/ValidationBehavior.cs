using FluentValidation;
using MediatR;

namespace Levistation_bkn.Application.Behaviors;

/// <summary>
/// Behavior de MediatR encargado de ejecutar automÃ¡ticamente
/// las validaciones FluentValidation asociadas a una request.
/// </summary>
/// <typeparam name="TRequest">
/// Tipo de request procesada por el pipeline.
/// </typeparam>
/// <typeparam name="TResponse">
/// Tipo de respuesta devuelta por el handler.
/// </typeparam>
public class ValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    /// <summary>
    /// Inicializa una nueva instancia del behavior de validaciÃ³n.
    /// </summary>
    /// <param name="validators">
    /// ColecciÃ³n de validadores asociados al tipo de request actual.
    /// </param>
    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    /// <summary>
    /// Ejecuta todos los validadores registrados para la request actual
    /// antes de continuar con el siguiente elemento del pipeline.
    /// </summary>
    /// <param name="request">
    /// Request actual procesada por MediatR.
    /// </param>
    /// <param name="next">
    /// Delegado que representa el siguiente elemento del pipeline.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// La respuesta generada por el handler correspondiente.
    /// </returns>
    /// <exception cref="ValidationException">
    /// Se produce cuando una o mÃ¡s validaciones fallan.
    /// </exception>
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);

            var validationResults = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .ToList();

            if (failures.Any())
            {
                throw new ValidationException(failures);
            }
        }

        return await next();
    }
}
