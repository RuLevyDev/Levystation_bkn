namespace Levistation_bkn.Domain.Entities;

/// <summary>
/// Define los roles disponibles de un usuario dentro de un tenant.
/// </summary>
public enum TenantRole
{
    /// <summary>
    /// Rol con control total sobre el tenant y sus recursos.
    /// </summary>
    Owner,

    /// <summary>
    /// Rol con capacidades administrativas dentro del tenant.
    /// </summary>
    Admin,

    /// <summary>
    /// Rol base con acceso limitado segÃºn las reglas de negocio.
    /// </summary>
    Member
}
