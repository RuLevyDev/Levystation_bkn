namespace Levistation_bkn.Domain.Entities;

/// <summary>
/// Representa un proyecto perteneciente a un tenant.
/// </summary>
public class Project
{
    /// <summary>
    /// Identificador Ãºnico del proyecto.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Identificador del tenant propietario del proyecto.
    /// </summary>
    public Guid TenantId { get; private set; }

    /// <summary>
    /// Nombre del proyecto.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// DescripciÃ³n opcional del proyecto.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Fecha UTC de creaciÃ³n del proyecto.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Constructor requerido por Entity Framework Core.
    /// </summary>
    private Project()
    {
        Name = default!;
    }

    /// <summary>
    /// Crea un nuevo proyecto asociado a un tenant.
    /// </summary>
    /// <param name="tenantId">Identificador del tenant propietario.</param>
    /// <param name="name">Nombre del proyecto.</param>
    /// <param name="description">DescripciÃ³n opcional del proyecto.</param>
    /// <exception cref="ArgumentException">
    /// Se produce cuando <paramref name="tenantId"/> estÃ¡ vacÃ­o
    /// o cuando <paramref name="name"/> estÃ¡ vacÃ­o.
    /// </exception>
    public Project(Guid tenantId, string name, string? description = null)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("Tenant id cannot be empty.", nameof(tenantId));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Project name cannot be empty.", nameof(name));
        }

        Id = Guid.NewGuid();
        TenantId = tenantId;
        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Cambia el nombre del proyecto.
    /// </summary>
    /// <param name="name">Nuevo nombre del proyecto.</param>
    /// <exception cref="ArgumentException">
    /// Se produce cuando <paramref name="name"/> estÃ¡ vacÃ­o.
    /// </exception>
    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Project name cannot be empty.", nameof(name));
        }

        Name = name.Trim();
    }

    /// <summary>
    /// Actualiza la descripciÃ³n del proyecto.
    /// </summary>
    /// <param name="description">
    /// Nueva descripciÃ³n opcional. Si estÃ¡ vacÃ­a, se almacena como <see langword="null"/>.
    /// </param>
    public void UpdateDescription(string? description)
    {
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }
}
