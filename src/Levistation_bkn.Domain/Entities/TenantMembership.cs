using System;

namespace Levistation_bkn.Domain.Entities;

/// <summary>
/// Representa la membresÃ­a de un usuario dentro de un tenant.
/// </summary>
public class TenantMembership
{
    /// <summary>
    /// Identificador Ãºnico de la membresÃ­a.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Identificador del tenant asociado.
    /// </summary>
    public Guid TenantId { get; private set; }

    /// <summary>
    /// Identificador del usuario asociado.
    /// </summary>
    public Guid UserId { get; private set; }

    /// <summary>
    /// Rol del usuario dentro del tenant.
    /// </summary>
    public TenantRole Role { get; private set; }

    /// <summary>
    /// Fecha UTC de creaciÃ³n de la membresÃ­a.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Indica si la membresÃ­a se encuentra activa.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Constructor requerido por Entity Framework Core.
    /// </summary>
    private TenantMembership()
    {
    }

    /// <summary>
    /// Crea una nueva membresÃ­a activa para un usuario dentro de un tenant.
    /// </summary>
    /// <param name="tenantId">Identificador del tenant.</param>
    /// <param name="userId">Identificador del usuario.</param>
    /// <param name="role">Rol inicial del usuario dentro del tenant.</param>
    /// <exception cref="ArgumentException">
    /// Se produce cuando <paramref name="tenantId"/> o <paramref name="userId"/> estÃ¡n vacÃ­os.
    /// </exception>
    public TenantMembership(Guid tenantId, Guid userId, TenantRole role)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("Tenant id cannot be empty.", nameof(tenantId));
        }

        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User id cannot be empty.", nameof(userId));
        }

        Id = Guid.NewGuid();
        TenantId = tenantId;
        UserId = userId;
        Role = role;
        CreatedAt = DateTime.UtcNow;
        IsActive = true;
    }

    /// <summary>
    /// Cambia el rol del usuario dentro del tenant.
    /// </summary>
    /// <param name="role">Nuevo rol asignado.</param>
    public void ChangeRole(TenantRole role)
    {
        Role = role;
    }

    /// <summary>
    /// Activa la membresÃ­a.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
    }

    /// <summary>
    /// Desactiva la membresÃ­a.
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
    }
}
