using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Levistation_bkn.Application.Exceptions;

namespace Levistation_bkn.API.Exceptions;

/// <summary>
/// Traduce excepciones de aplicacion a respuestas HTTP ProblemDetails consistentes.
/// </summary>
/// <remarks>
/// Mapeos actuales relevantes:
/// <list type="bullet">
/// <item><description><c>ValidationException</c> -> 400</description></item>
/// <item><description><c>ArgumentException</c> -> 400</description></item>
/// <item><description><c>UnauthorizedAccessException</c> -> 401</description></item>
/// <item><description><c>ForbiddenAccessException</c> -> 403</description></item>
/// <item><description><c>NotFoundException</c> -> 404</description></item>
/// <item><description><c>InvalidOperationException</c> -> 409</description></item>
/// <item><description>cualquier otro error -> 500</description></item>
/// </list>
/// </remarks>
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        // Un solo punto de salida para errores no controlados por endpoint.
        _logger.LogError(
            exception,
            "Unhandled exception. TraceId: {TraceId}",
            httpContext.TraceIdentifier);

        var problemDetails = exception switch
        {
            ValidationException validationException => CreateValidationProblem(httpContext, validationException),
            ArgumentException argumentException => CreateProblem(
                httpContext,
                StatusCodes.Status400BadRequest,
                "Invalid request",
                argumentException.Message),
            UnauthorizedAccessException => CreateProblem(
                httpContext,
                StatusCodes.Status401Unauthorized,
                "Unauthorized",
                "You are not authorized to perform this action."),
            ForbiddenAccessException forbiddenAccessException => CreateProblem(
                httpContext,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                forbiddenAccessException.Message),
            NotFoundException notFoundException => CreateProblem(
                httpContext,
                StatusCodes.Status404NotFound,
                "Not found",
                notFoundException.Message),
            InvalidOperationException invalidOperationException => CreateProblem(
                httpContext,
                StatusCodes.Status409Conflict,
                "Conflict",
                invalidOperationException.Message),

            _ => CreateProblem(
                httpContext,
                StatusCodes.Status500InternalServerError,
                "Server error",
                "An unexpected error occurred.")
        };

        httpContext.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;
        httpContext.Response.ContentType = "application/problem+json";

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }

    /// <summary>
    /// Crea un <see cref="ProblemDetails"/> estÃ¡ndar para errores no de validaciÃ³n.
    /// </summary>
    private static ProblemDetails CreateProblem(
        HttpContext httpContext,
        int statusCode,
        string title,
        string detail)
    {
        return new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };
    }

    /// <summary>
    /// Crea un <see cref="ValidationProblemDetails"/> agrupando errores por propiedad.
    /// </summary>
    private static ValidationProblemDetails CreateValidationProblem(
        HttpContext httpContext,
        ValidationException exception)
    {
        var errors = exception.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).Distinct().ToArray());

        return new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Validation failed",
            Detail = "One or more validation errors occurred.",
            Instance = httpContext.Request.Path
        };
    }
}

