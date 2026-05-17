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
/// Handler encargado de renovar la autenticaciÃ³n
/// mediante un refresh token vÃ¡lido.
/// </summary>
public class RefreshTokenHandler
    : IRequestHandler<RefreshTokenCommand, AuthenticationResult>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly ITenantMembershipRepository _tenantMembershipRepository;
    private readonly ITenantRepository _tenantRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly RefreshTokenOptions _refreshTokenOptions;

    /// <summary>
    /// Inicializa una nueva instancia del handler de renovaciÃ³n de tokens.
    /// </summary>
    /// <param name="refreshTokenRepository">
    /// Repositorio utilizado para obtener, revocar y persistir refresh tokens.
    /// </param>
    /// <param name="userRepository">
    /// Repositorio utilizado para obtener el usuario asociado al refresh token.
    /// </param>
    /// <param name="jwtTokenGenerator">
    /// Servicio encargado de generar access tokens JWT.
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
    public RefreshTokenHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IUserRepository userRepository,
        IJwtTokenGenerator jwtTokenGenerator,
        ITenantMembershipRepository tenantMembershipRepository,
        ITenantRepository tenantRepository,
        IUnitOfWork unitOfWork,
        IOptions<RefreshTokenOptions> refreshTokenOptions)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
        _tenantMembershipRepository = tenantMembershipRepository;
        _tenantRepository = tenantRepository;
        _unitOfWork = unitOfWork;
        _refreshTokenOptions = refreshTokenOptions.Value;
    }

    /// <summary>
    /// Ejecuta el caso de uso de renovaciÃ³n de autenticaciÃ³n.
    /// </summary>
    /// <param name="command">
    /// Comando que contiene el refresh token recibido.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// Resultado de autenticaciÃ³n con nuevo access token,
    /// nuevo refresh token y tenants asociados al usuario.
    /// </returns>
    /// <exception cref="UnauthorizedAccessException">
    /// Se produce cuando el refresh token no existe, expirÃ³ o fue revocado.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Se produce cuando el usuario asociado al refresh token no existe.
    /// </exception>
    public async Task<AuthenticationResult> Handle(
        RefreshTokenCommand command,
        CancellationToken cancellationToken)
    {
        var existingToken = await _refreshTokenRepository.GetByTokenAsync(
            command.Token,
            cancellationToken);

        if (existingToken is null || !existingToken.IsActive)
        {
            throw new UnauthorizedAccessException(
                "Refresh token is invalid or expired.");
        }

        var user = await _userRepository.GetByIdAsync(
            existingToken.UserId,
            cancellationToken);

        if (user is null)
        {
            throw new InvalidOperationException(
                "User for refresh token not found.");
        }

        existingToken.Revoke();

        await _refreshTokenRepository.UpdateAsync(
            existingToken,
            cancellationToken);

        var newRefreshToken = new RefreshToken(
            user.Id,
            GenerateRefreshToken(),
            _refreshTokenOptions.ExpireMinutes);

        await _refreshTokenRepository.AddAsync(
            newRefreshToken,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var accessToken = _jwtTokenGenerator.GenerateToken(user);

        var tenants = await GetUserTenantsAsync(
            user.Id,
            cancellationToken);

        return new AuthenticationResult(
            accessToken,
            newRefreshToken.Token,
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
