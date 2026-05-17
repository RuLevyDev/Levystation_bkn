namespace Levistation_bkn.Domain.Entities;

/// <summary>
/// Representa una incidencia asociada a un proyecto dentro de un tenant.
/// </summary>
public class Issue
{
    /// <summary>
    /// Identificador Ãºnico de la incidencia.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Identificador del tenant al que pertenece la incidencia.
    /// </summary>
    public Guid TenantId { get; private set; }

    /// <summary>
    /// Identificador del proyecto al que pertenece la incidencia.
    /// </summary>
    public Guid ProjectId { get; private set; }

    /// <summary>
    /// TÃ­tulo descriptivo de la incidencia.
    /// </summary>
    public string Title { get; private set; }

    /// <summary>
    /// DescripciÃ³n opcional de la incidencia.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Estado actual de la incidencia.
    /// </summary>
    public IssueStatus Status { get; private set; }

    /// <summary>
    /// Fecha UTC en la que se creÃ³ la incidencia.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Constructor requerido por Entity Framework Core.
    /// </summary>
    private Issue()
    {
        Title = default!;
    }

    /// <summary>
    /// Crea una nueva incidencia dentro de un proyecto y tenant concretos.
    /// </summary>
    /// <param name="tenantId">Identificador del tenant propietario.</param>
    /// <param name="projectId">Identificador del proyecto asociado.</param>
    /// <param name="title">TÃ­tulo de la incidencia.</param>
    /// <param name="description">DescripciÃ³n opcional de la incidencia.</param>
    /// <exception cref="ArgumentException">
    /// Se produce cuando <paramref name="tenantId"/> o <paramref name="projectId"/> estÃ¡n vacÃ­os,
    /// o cuando <paramref name="title"/> estÃ¡ vacÃ­o.
    /// </exception>
    public Issue(Guid tenantId, Guid projectId, string title, string? description = null)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("Tenant id cannot be empty.", nameof(tenantId));
        }

        if (projectId == Guid.Empty)
        {
            throw new ArgumentException("Project id cannot be empty.", nameof(projectId));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Issue title cannot be empty.", nameof(title));
        }

        Id = Guid.NewGuid();
        TenantId = tenantId;
        ProjectId = projectId;
        Title = title.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        Status = IssueStatus.Open;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Cambia el tÃ­tulo de la incidencia.
    /// </summary>
    /// <param name="title">Nuevo tÃ­tulo de la incidencia.</param>
    /// <exception cref="ArgumentException">
    /// Se produce cuando <paramref name="title"/> estÃ¡ vacÃ­o.
    /// </exception>
    public void Rename(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Issue title cannot be empty.", nameof(title));
        }

        Title = title.Trim();
    }

    /// <summary>
    /// Actualiza la descripciÃ³n de la incidencia.
    /// </summary>
    /// <param name="description">Nueva descripciÃ³n opcional. Si estÃ¡ vacÃ­a, se almacena como <see langword="null"/>.</param>
    public void UpdateDescription(string? description)
    {
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }

    /// <summary>
    /// Cambia el estado actual de la incidencia.
    /// </summary>
    /// <param name="status">Nuevo estado de la incidencia.</param>
    public void ChangeStatus(IssueStatus status)
    {
        Status = status;
    }
}
