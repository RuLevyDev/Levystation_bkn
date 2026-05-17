using Microsoft.Extensions.DependencyInjection;
using Levistation_bkn.Abstractions.Execution;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Infrastructure.Security;

namespace Levistation_bkn.Infrastructure.DependencyInjection;

/// <summary>
/// Contiene las extensiones de registro de dependencias
/// para la capa de infraestructura.
/// </summary>
/// <remarks>
/// Esta capa registra implementaciones tÃ©cnicas concretas
/// utilizadas por Application, como:
/// <list type="bullet">
/// <item>
/// <description>resoluciÃ³n de usuario actual</description>
/// </item>
/// <item>
/// <description>resoluciÃ³n de tenant actual</description>
/// </item>
/// <item>
/// <description>autorizaciÃ³n contextual multi-tenant</description>
/// </item>
/// <item>
/// <description>hashing de contraseÃ±as</description>
/// </item>
/// <item>
/// <description>generaciÃ³n de JWT</description>
/// </item>
/// </list>
///
/// Infrastructure implementa contratos definidos en:
/// <list type="bullet">
/// <item>
/// <description>Application</description>
/// </item>
/// <item>
/// <description>Abstractions</description>
/// </item>
/// </list>
///
/// pero no debe contener lÃ³gica de negocio de alto nivel.
/// </remarks>
public static class InfrastructureDependencyInjection
{
    /// <summary>
    /// Registra los servicios de infraestructura
    /// necesarios para el funcionamiento de la aplicaciÃ³n.
    /// </summary>
    /// <param name="services">
    /// ColecciÃ³n de servicios utilizada por el contenedor DI.
    /// </param>
    /// <returns>
    /// La misma colecciÃ³n de servicios para chaining.
    /// </returns>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services)
    {
        // Permite acceder al contexto HTTP actual.
        services.AddHttpContextAccessor();

        // Resuelve informaciÃ³n del usuario autenticado actual.
        services.AddScoped<ICurrentUserService, HttpCurrentUserService>();

        // Resuelve el tenant activo desde el contexto HTTP.
        services.AddScoped<ICurrentTenantService, HttpCurrentTenantService>();

        // Expone el contexto tenant compartido
        // entre Infrastructure y Persistence.
        services.AddScoped<ITenantExecutionContext, CurrentTenantExecutionContext>();

        // Servicio encargado de validar autorizaciÃ³n
        // contextual dentro del tenant activo.
        services.AddScoped<ITenantAuthorizationService, TenantAuthorizationService>();

        // ImplementaciÃ³n concreta de hashing de contraseÃ±as.
        services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();

        // Generador de JWT reutilizable y stateless.
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        return services;
    }
}
