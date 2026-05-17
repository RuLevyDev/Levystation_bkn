using System;

namespace Levistation_bkn.Domain.Entities;

/// <summary>
/// Representa una organizaciÃ³n o cuenta principal dentro de la plataforma multi-tenant.
/// </summary>
public class Tenant
{
    /// <summary>
    /// Identificador Ãºnico del tenant.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Nombre visible del tenant.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Slug Ãºnico utilizado para identificar el tenant de forma amigable.
    /// </summary>
    public string Slug { get; private set; }

    /// <summary>
    /// Fecha UTC de creaciÃ³n del tenant.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Indica si el tenant se encuentra activo.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Constructor requerido por Entity Framework Core.
    /// </summary>
    private Tenant()
    {
        Name = default!;
        Slug = default!;
    }

    /// <summary>
    /// Crea un nuevo tenant activo.
    /// </summary>
    /// <param name="name">Nombre visible del tenant.</param>
    /// <param name="slug">
    /// Slug Ãºnico utilizado para identificar el tenant.
    /// </param>
    /// <exception cref="ArgumentException">
    /// Se produce cuando <paramref name="name"/> o <paramref name="slug"/> estÃ¡n vacÃ­os.
    /// </exception>
    public Tenant(string name, string slug)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Tenant name cannot be empty.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(slug))
        {
            throw new ArgumentException("Tenant slug cannot be empty.", nameof(slug));
        }

        Id = Guid.NewGuid();
        Name = name.Trim();
        Slug = slug.Trim().ToLowerInvariant();
        CreatedAt = DateTime.UtcNow;
        IsActive = true;
    }

    /// <summary>
    /// Cambia el nombre visible del tenant.
    /// </summary>
    /// <param name="name">Nuevo nombre del tenant.</param>
    /// <exception cref="ArgumentException">
    /// Se produce cuando <paramref name="name"/> estÃ¡ vacÃ­o.
    /// </exception>
    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Tenant name cannot be empty.", nameof(name));
        }

        Name = name.Trim();
    }

    /// <summary>
    /// Cambia el slug identificador del tenant.
    /// </summary>
    /// <param name="slug">Nuevo slug del tenant.</param>
    /// <exception cref="ArgumentException">
    /// Se produce cuando <paramref name="slug"/> estÃ¡ vacÃ­o.
    /// </exception>
    public void ChangeSlug(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            throw new ArgumentException("Tenant slug cannot be empty.", nameof(slug));
        }

        Slug = slug.Trim().ToLowerInvariant();
    }

    /// <summary>
    /// Activa el tenant.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
    }

    /// <summary>
    /// Desactiva el tenant.
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
    }
}
