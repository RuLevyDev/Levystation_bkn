using System;
using System.Security.Cryptography;
using MediatR;
using Microsoft.Extensions.Options;
using Levistation_bkn.Application.Configurations;
using Levistation_bkn.Application.Features.Tenants.Models;
using Levistation_bkn.Application.Features.Users.Commands;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.Application.Features.Users.Handlers;

/// <summary>
/// Handler encargado de autenticar usuarios,
/// generar tokens JWT y emitir refresh tokens.
/// </summary>
public class AuthenticateUserHandler
    : IRequestHandler<AuthenticateUserCommand, AuthenticationResult>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly ITenantMembershipRepository _tenantMembershipRepository;
    private readonly ITenantRepository _tenantRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly RefreshTokenOptions _refreshTokenOptions;

    /// <summary>
    /// Inicializa una nueva instancia del handler de autenticaciÃ³n.
    /// </summary>
    /// <param name="userRepository">
    /// Repositorio utilizado para obtener usuarios.
    /// </param>
    /// <param name="passwordHasher">
    /// Servicio utilizado para verificar hashes de contraseÃ±a.
    /// </param>
    /// <param name="jwtTokenGenerator">
    /// Servicio encargado de generar access tokens JWT.
    /// </param>
    /// <param name="refreshTokenRepository">
    /// Repositorio utilizado para persistir refresh tokens.
    /// </param>
    /// <param name="tenantMembershipRepository">
    /// Repositorio utilizado para obtener membresÃ­as tenant del usuario.
    /// </param>
    /// <param name="tenantRepository">
    /// Repositorio utilizado para obtener tenants asociados al usuario.
    /// </param>
    /// <param name="unitOfWork">
    /// Unidad de trabajo utilizada para persistir cambios de forma transaccional.
    /// </param>
    /// <param name="refreshTokenOptions">
    /// ConfiguraciÃ³n utilizada para controlar expiraciÃ³n de refresh tokens.
    /// </param>
    public AuthenticateUserHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator,
        IRefreshTokenRepository refreshTokenRepository,
        ITenantMembershipRepository tenantMembershipRepository,
        ITenantRepository tenantRepository,
        IUnitOfWork unitOfWork,
        IOptions<RefreshTokenOptions> refreshTokenOptions)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _refreshTokenRepository = refreshTokenRepository;
        _tenantMembershipRepository = tenantMembershipRepository;
        _tenantRepository = tenantRepository;
        _unitOfWork = unitOfWork;
        _refreshTokenOptions = refreshTokenOptions.Value;
    }

    /// <summary>
    /// Ejecuta el caso de uso de autenticaciÃ³n de usuarios.
    /// </summary>
    /// <param name="command">
    /// Comando que contiene las credenciales del usuario.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// Resultado de autenticaciÃ³n con access token,
    /// refresh token y tenants asociados al usuario.
    /// </returns>
    /// <exception cref="UnauthorizedAccessException">
    /// Se produce cuando las credenciales proporcionadas son invÃ¡lidas.
    /// </exception>
    public async Task<AuthenticationResult> Handle(
        AuthenticateUserCommand command,
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(
            command.Email,
            cancellationToken);

        if (user is null || !_passwordHasher.Verify(command.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        var accessToken = _jwtTokenGenerator.GenerateToken(user);

        var refreshToken = new RefreshToken(
            user.Id,
            GenerateRefreshToken(),
            _refreshTokenOptions.ExpireMinutes);

        await _refreshTokenRepository.AddAsync(
            refreshToken,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var tenants = await GetUserTenantsAsync(
            user.Id,
            cancellationToken);

        return new AuthenticationResult(
            accessToken,
            refreshToken.Token,
            tenants);
    }

    /// <summary>
    /// Genera un refresh token criptogrÃ¡ficamente seguro.
    /// </summary>
    /// <returns>
    /// Cadena codificada en Base64 utilizada como refresh token.
    /// </returns>
    private static string GenerateRefreshToken()
    {
        return Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64));
    }

    /// <summary>
    /// Obtiene los tenants activos asociados al usuario autenticado.
    /// </summary>
    /// <param name="userId">
    /// Identificador del usuario autenticado.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// ColecciÃ³n resumida de tenants asociados al usuario.
    /// </returns>
    private async Task<IReadOnlyList<TenantSummary>> GetUserTenantsAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var memberships = await _tenantMembershipRepository.GetByUserIdAsync(
            userId,
            cancellationToken);

        var activeMemberships = memberships
            .Where(membership => membership.IsActive)
            .ToList();

        var tenants = await _tenantRepository.GetByIdsAsync(
            activeMemberships
                .Select(membership => membership.TenantId)
                .Distinct()
                .ToArray(),
            cancellationToken);

        return activeMemberships
            .Join(
                tenants.Where(tenant => tenant.IsActive),
                membership => membership.TenantId,
                tenant => tenant.Id,
                (membership, tenant) => new TenantSummary(
                    tenant.Id,
                    tenant.Name,
                    tenant.Slug,
                    membership.Role,
                    tenant.IsActive))
            .OrderBy(summary => summary.Name)
            .ToList();
    }
}
