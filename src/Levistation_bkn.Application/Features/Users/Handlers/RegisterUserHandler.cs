using System.Text;
using MediatR;
using Levistation_bkn.Application.Features.Users.Commands;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.Application.Features.Users.Handlers;

/// <summary>
/// Handler encargado de registrar un nuevo usuario
/// y crear su tenant inicial con membresÃ­a de propietario.
/// </summary>
public class RegisterUserHandler
    : IRequestHandler<RegisterUserCommand, RegisterUserResult>
{
    private readonly IUserRepository _userRepository;
    private readonly ITenantRepository _tenantRepository;
    private readonly ITenantMembershipRepository _tenantMembershipRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Inicializa una nueva instancia del handler de registro de usuarios.
    /// </summary>
    /// <param name="userRepository">
    /// Repositorio utilizado para consultar y persistir usuarios.
    /// </param>
    /// <param name="tenantRepository">
    /// Repositorio utilizado para consultar y persistir tenants.
    /// </param>
    /// <param name="tenantMembershipRepository">
    /// Repositorio utilizado para persistir la membresÃ­a inicial del usuario.
    /// </param>
    /// <param name="passwordHasher">
    /// Servicio utilizado para generar el hash seguro de la contraseÃ±a.
    /// </param>
    /// <param name="unitOfWork">
    /// Unidad de trabajo utilizada para persistir cambios de forma transaccional.
    /// </param>
    public RegisterUserHandler(
        IUserRepository userRepository,
        ITenantRepository tenantRepository,
        ITenantMembershipRepository tenantMembershipRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _tenantRepository = tenantRepository;
        _tenantMembershipRepository = tenantMembershipRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Ejecuta el caso de uso de registro self-service.
    /// </summary>
    /// <param name="command">
    /// Comando que contiene los datos del usuario y del tenant inicial.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// Resultado del registro con identificadores del usuario y tenant creados.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Se produce cuando ya existe un usuario con el mismo correo electrÃ³nico.
    /// </exception>
    public async Task<RegisterUserResult> Handle(
        RegisterUserCommand command,
        CancellationToken cancellationToken)
    {
        var existingUser = await _userRepository.GetByEmailAsync(
            command.Email,
            cancellationToken);

        if (existingUser is not null)
        {
            throw new InvalidOperationException(
                "A user with the same email already exists.");
        }

        var user = new User(
            command.Name,
            command.Email,
            _passwordHasher.Hash(command.Password));

        var tenantName = ResolveTenantName(command);
        var tenantSlug = await GenerateUniqueSlugAsync(
            tenantName,
            cancellationToken);

        var tenant = new Tenant(tenantName, tenantSlug);
        var membership = new TenantMembership(
            tenant.Id,
            user.Id,
            TenantRole.Owner);

        await _userRepository.AddAsync(user, cancellationToken);
        await _tenantRepository.AddAsync(tenant, cancellationToken);
        await _tenantMembershipRepository.AddAsync(
            membership,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new RegisterUserResult(
            user.Id,
            tenant.Id,
            tenant.Name,
            tenant.Slug);
    }

    /// <summary>
    /// Resuelve el nombre del tenant inicial a partir del comando de registro.
    /// </summary>
    /// <param name="command">
    /// Comando de registro recibido.
    /// </param>
    /// <returns>
    /// Nombre explÃ­cito del tenant o un nombre generado a partir del usuario.
    /// </returns>
    private static string ResolveTenantName(RegisterUserCommand command)
    {
        return string.IsNullOrWhiteSpace(command.TenantName)
            ? $"{command.Name.Trim()} Organization"
            : command.TenantName.Trim();
    }

    /// <summary>
    /// Genera un slug Ãºnico para el tenant.
    /// </summary>
    /// <param name="tenantName">
    /// Nombre del tenant utilizado como base para generar el slug.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// Slug Ãºnico disponible para el tenant.
    /// </returns>
    private async Task<string> GenerateUniqueSlugAsync(
        string tenantName,
        CancellationToken cancellationToken)
    {
        var baseSlug = Slugify(tenantName);
        var candidate = baseSlug;
        var suffix = 1;

        while (await _tenantRepository.GetBySlugAsync(
            candidate,
            cancellationToken) is not null)
        {
            candidate = $"{baseSlug}-{suffix}";
            suffix++;
        }

        return candidate;
    }

    /// <summary>
    /// Convierte un texto libre en un slug normalizado.
    /// </summary>
    /// <param name="value">
    /// Valor original utilizado para construir el slug.
    /// </param>
    /// <returns>
    /// Slug normalizado en minÃºsculas y separado por guiones.
    /// </returns>
    private static string Slugify(string value)
    {
        var builder = new StringBuilder();
        var previousWasDash = false;

        foreach (var character in value.Trim().ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(character))
            {
                builder.Append(character);
                previousWasDash = false;
                continue;
            }

            if (previousWasDash)
            {
                continue;
            }

            builder.Append('-');
            previousWasDash = true;
        }

        var slug = builder.ToString().Trim('-');

        return string.IsNullOrWhiteSpace(slug)
            ? "tenant"
            : slug;
    }
}
