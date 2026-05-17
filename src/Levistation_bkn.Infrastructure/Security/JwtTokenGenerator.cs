using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;

namespace Levistation_bkn.Infrastructure.Security;

/// <summary>
/// ImplementaciÃ³n de <see cref="IJwtTokenGenerator"/>
/// basada en JSON Web Tokens (JWT).
/// </summary>
/// <remarks>
/// Este servicio es responsable de generar
/// access tokens firmados para autenticaciÃ³n.
///
/// La implementaciÃ³n pertenece a Infrastructure
/// porque depende de:
///
/// <list type="bullet">
/// <item>
/// <description>Microsoft.IdentityModel.Tokens</description>
/// </item>
/// <item>
/// <description>JWT serialization</description>
/// </item>
/// <item>
/// <description>configuraciÃ³n externa</description>
/// </item>
/// </list>
///
/// Application Ãºnicamente conoce el contrato:
///
/// <see cref="IJwtTokenGenerator"/>
///
/// El JWT generado representa identidad,
/// NO contexto tenant.
///
/// El tenant activo se resuelve por request
/// mediante:
///
/// <c>X-Tenant-Id</c>
/// </remarks>
public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly IConfiguration _configuration;

    /// <summary>
    /// Inicializa una nueva instancia del generador JWT.
    /// </summary>
    /// <param name="configuration">
    /// ConfiguraciÃ³n utilizada para resolver
    /// los parÃ¡metros JWT.
    /// </param>
    public JwtTokenGenerator(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    /// <summary>
    /// Genera un access token JWT firmado
    /// para el usuario especificado.
    /// </summary>
    /// <param name="user">
    /// Usuario autenticado para el cual
    /// se emitirÃ¡ el token.
    /// </param>
    /// <returns>
    /// JWT serializado listo para ser enviado al cliente.
    /// </returns>
    /// <remarks>
    /// El token generado incluye claims bÃ¡sicos:
    ///
    /// <list type="bullet">
    /// <item>
    /// <description>identificador del usuario</description>
    /// </item>
    /// <item>
    /// <description>email</description>
    /// </item>
    /// <item>
    /// <description>nombre</description>
    /// </item>
    /// <item>
    /// <description>rol global</description>
    /// </item>
    /// </list>
    ///
    /// El tenant NO se incluye en el token,
    /// ya que un usuario puede operar sobre mÃºltiples tenants.
    /// </remarks>
    public string GenerateToken(User user)
    {
        var jwtSettings = _configuration.GetSection("Jwt");

        // Clave simÃ©trica utilizada para firmar el token.
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings["Key"]!));

        // Credenciales de firma usando HMAC SHA256.
        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        // Claims de identidad incluidos en el token.
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim("name", user.Name),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        // ConstrucciÃ³n del JWT firmado.
        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                int.Parse(jwtSettings["ExpireMinutes"]!)),
            signingCredentials: credentials);

        // SerializaciÃ³n final del token.
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
