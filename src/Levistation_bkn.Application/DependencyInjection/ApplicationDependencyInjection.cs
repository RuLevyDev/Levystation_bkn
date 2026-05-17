using Microsoft.Extensions.DependencyInjection;
using MediatR;
using System.Reflection;
using FluentValidation;
using Levistation_bkn.Application.Behaviors;

namespace Levistation_bkn.Application.DependencyInjection;

/// <summary>
/// Contiene las extensiones de registro de dependencias
/// para la capa Application.
/// </summary>
public static class ApplicationDependencyInjection
{
    /// <summary>
    /// Registra los servicios, handlers, validadores y behaviors
    /// pertenecientes a la capa Application.
    /// </summary>
    /// <param name="services">
    /// ColecciÃ³n de servicios utilizada por el contenedor de dependencias.
    /// </param>
    /// <returns>
    /// La misma colecciÃ³n de servicios para permitir encadenamiento fluido.
    /// </returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(configuration =>
            configuration.RegisterServicesFromAssembly(assembly));

        services.AddValidatorsFromAssembly(assembly);

        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(ValidationBehavior<,>));

        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(TenantAccessBehavior<,>));

        return services;
    }
}
