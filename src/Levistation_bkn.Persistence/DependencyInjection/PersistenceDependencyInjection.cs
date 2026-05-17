using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Levistation_bkn.Domain.Repositories;
using Levistation_bkn.Persistence.Contexts;
using Levistation_bkn.Persistence.Repositories;

namespace Levistation_bkn.Persistence.DependencyInjection;

/// <summary>
/// Contiene las extensiones de registro de dependencias
/// relacionadas con la capa de persistencia.
/// </summary>
/// <remarks>
/// Esta capa es responsable de:
/// <list type="bullet">
/// <item>
/// <description>configuraciÃ³n de Entity Framework Core</description>
/// </item>
/// <item>
/// <description>registro del DbContext principal</description>
/// </item>
/// <item>
/// <description>implementaciones concretas de repositorios</description>
/// </item>
/// <item>
/// <description>unidad de trabajo basada en DbContext</description>
/// </item>
/// </list>
///
/// Persistence implementa contratos definidos en:
///
/// <list type="bullet">
/// <item>
/// <description>Domain</description>
/// </item>
/// <item>
/// <description>Abstractions</description>
/// </item>
/// </list>
///
/// pero no debe contener lÃ³gica de negocio.
/// </remarks>
public static class PersistenceDependencyInjection
{
    /// <summary>
    /// Registra los servicios de persistencia
    /// necesarios para la aplicaciÃ³n.
    /// </summary>
    /// <param name="services">
    /// ColecciÃ³n de servicios del contenedor DI.
    /// </param>
    /// <param name="configuration">
    /// ConfiguraciÃ³n utilizada para resolver
    /// la cadena de conexiÃ³n.
    /// </param>
    /// <returns>
    /// La misma colecciÃ³n de servicios para chaining.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Se produce cuando la cadena de conexiÃ³n
    /// <c>DefaultConnection</c> no estÃ¡ configurada.
    /// </exception>
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Obtiene la cadena de conexiÃ³n principal.
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured.");

        // Registro del DbContext principal utilizando PostgreSQL.
        services.AddDbContext<Levistation_bknDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Registro explÃ­cito de la unidad de trabajo
        // utilizando el mismo ciclo de vida del DbContext.
        services.AddScoped<IUnitOfWork>(provider =>
            provider.GetRequiredService<Levistation_bknDbContext>());

        // Repositorio de usuarios globales.
        services.AddScoped<IUserRepository, PostgresUserRepository>();

        // Repositorio de refresh tokens.
        services.AddScoped<IRefreshTokenRepository, PostgresRefreshTokenRepository>();

        // Repositorio de tenants.
        services.AddScoped<ITenantRepository, PostgresTenantRepository>();

        // Repositorio de memberships tenant.
        services.AddScoped<ITenantMembershipRepository, PostgresTenantMembershipRepository>();

        // Repositorio de proyectos tenant-scoped.
        services.AddScoped<IProjectRepository, PostgresProjectRepository>();

        // Repositorio de incidencias tenant-scoped.
        services.AddScoped<IIssueRepository, PostgresIssueRepository>();

        return services;
    }
}
