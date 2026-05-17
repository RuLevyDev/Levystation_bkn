using Microsoft.EntityFrameworkCore;
using Levistation_bkn.Abstractions.Execution;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.Persistence.Contexts;

/// <summary>
/// DbContext principal de la aplicaciÃ³n.
/// </summary>
/// <remarks>
/// Este contexto contiene la configuraciÃ³n de persistencia
/// de las entidades del dominio mediante Entity Framework Core.
///
/// TambiÃ©n implementa <see cref="IUnitOfWork"/> para actuar como
/// frontera transaccional de los casos de uso de Application.
///
/// La resoluciÃ³n del tenant activo se obtiene mediante
/// <see cref="ITenantExecutionContext"/> para aplicar filtros globales
/// sobre entidades tenant-scoped sin hacer que Persistence dependa de Application.
/// </remarks>
public sealed class Levistation_bknDbContext : DbContext, IUnitOfWork
{
    private readonly ITenantExecutionContext _tenantExecutionContext;

    /// <summary>
    /// Inicializa una nueva instancia del contexto sin tenant activo.
    /// </summary>
    /// <param name="options">
    /// Opciones de configuraciÃ³n de Entity Framework Core.
    /// </param>
    /// <remarks>
    /// Este constructor se utiliza principalmente en escenarios donde
    /// no existe contexto tenant disponible, como diseÃ±o, migraciones
    /// o pruebas especÃ­ficas.
    /// </remarks>
    public Levistation_bknDbContext(DbContextOptions<Levistation_bknDbContext> options)
        : this(options, NullTenantExecutionContext.Instance)
    {
    }

    /// <summary>
    /// Inicializa una nueva instancia del contexto con acceso
    /// al tenant activo de la ejecuciÃ³n actual.
    /// </summary>
    /// <param name="options">
    /// Opciones de configuraciÃ³n de Entity Framework Core.
    /// </param>
    /// <param name="tenantExecutionContext">
    /// Contexto de ejecuciÃ³n utilizado para resolver el tenant activo.
    /// </param>
    public Levistation_bknDbContext(
        DbContextOptions<Levistation_bknDbContext> options,
        ITenantExecutionContext tenantExecutionContext)
        : base(options)
    {
        _tenantExecutionContext = tenantExecutionContext;
    }

    /// <summary>
    /// Conjunto de usuarios globales registrados en la plataforma.
    /// </summary>
    public DbSet<User> Users { get; set; } = null!;

    /// <summary>
    /// Conjunto de refresh tokens emitidos para usuarios autenticados.
    /// </summary>
    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;

    /// <summary>
    /// Conjunto de tenants u organizaciones registrados en la plataforma.
    /// </summary>
    public DbSet<Tenant> Tenants { get; set; } = null!;

    /// <summary>
    /// Conjunto de membresÃ­as que relacionan usuarios con tenants.
    /// </summary>
    public DbSet<TenantMembership> TenantMemberships { get; set; } = null!;

    /// <summary>
    /// Conjunto de proyectos tenant-scoped.
    /// </summary>
    public DbSet<Project> Projects { get; set; } = null!;

    /// <summary>
    /// Conjunto de incidencias tenant-scoped asociadas a proyectos.
    /// </summary>
    public DbSet<Issue> Issues { get; set; } = null!;

    /// <summary>
    /// Configura el modelo relacional, restricciones, Ã­ndices,
    /// relaciones y filtros globales de las entidades.
    /// </summary>
    /// <param name="modelBuilder">
    /// Constructor del modelo de Entity Framework Core.
    /// </param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Name).IsRequired();
            entity.Property(u => u.Email).IsRequired();
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.Role).IsRequired();
            entity.Property(u => u.CreatedAt).IsRequired();
            entity.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("RefreshTokens");
            entity.HasKey(rt => rt.Id);
            entity.Property(rt => rt.UserId).IsRequired();
            entity.Property(rt => rt.Token).IsRequired();
            entity.Property(rt => rt.ExpiresAt).IsRequired();
            entity.Property(rt => rt.CreatedAt).IsRequired();

            entity.HasIndex(rt => rt.Token).IsUnique();
        });

        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.ToTable("Tenants");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Name).IsRequired();
            entity.Property(t => t.Slug).IsRequired();
            entity.Property(t => t.CreatedAt).IsRequired();
            entity.Property(t => t.IsActive).IsRequired();

            entity.HasIndex(t => t.Slug).IsUnique();
        });

        modelBuilder.Entity<TenantMembership>(entity =>
        {
            entity.ToTable("TenantMemberships");
            entity.HasKey(tm => tm.Id);
            entity.Property(tm => tm.TenantId).IsRequired();
            entity.Property(tm => tm.UserId).IsRequired();
            entity.Property(tm => tm.Role).IsRequired();
            entity.Property(tm => tm.CreatedAt).IsRequired();
            entity.Property(tm => tm.IsActive).IsRequired();

            entity.HasIndex(tm => new { tm.TenantId, tm.UserId }).IsUnique();

            entity.HasOne<Tenant>()
                .WithMany()
                .HasForeignKey(tm => tm.TenantId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(tm => tm.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.ToTable("Projects");
            entity.HasKey(project => project.Id);
            entity.Property(project => project.TenantId).IsRequired();
            entity.Property(project => project.Name).IsRequired();
            entity.Property(project => project.CreatedAt).IsRequired();

            entity.HasQueryFilter(project =>
                !_tenantExecutionContext.TenantId.HasValue ||
                project.TenantId == _tenantExecutionContext.TenantId.Value);

            entity.HasIndex(project => new { project.TenantId, project.CreatedAt });

            entity.HasOne<Tenant>()
                .WithMany()
                .HasForeignKey(project => project.TenantId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Issue>(entity =>
        {
            entity.ToTable("Issues");
            entity.HasKey(issue => issue.Id);
            entity.Property(issue => issue.TenantId).IsRequired();
            entity.Property(issue => issue.ProjectId).IsRequired();
            entity.Property(issue => issue.Title).IsRequired();
            entity.Property(issue => issue.Status).IsRequired();
            entity.Property(issue => issue.CreatedAt).IsRequired();

            entity.HasQueryFilter(issue =>
                !_tenantExecutionContext.TenantId.HasValue ||
                issue.TenantId == _tenantExecutionContext.TenantId.Value);

            entity.HasIndex(issue => new { issue.TenantId, issue.ProjectId, issue.CreatedAt });
            entity.HasIndex(issue => new { issue.TenantId, issue.ProjectId, issue.Status });

            entity.HasOne<Project>()
                .WithMany()
                .HasForeignKey(issue => issue.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne<Tenant>()
                .WithMany()
                .HasForeignKey(issue => issue.TenantId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    /// <summary>
    /// Persiste los cambios pendientes como implementaciÃ³n explÃ­cita
    /// de la unidad de trabajo del dominio.
    /// </summary>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// Una tarea que representa la operaciÃ³n de persistencia.
    /// </returns>
    Task IUnitOfWork.SaveChangesAsync(CancellationToken cancellationToken) =>
        base.SaveChangesAsync(cancellationToken);

    /// <summary>
    /// Contexto tenant nulo utilizado cuando no existe tenant activo.
    /// </summary>
    /// <remarks>
    /// Este contexto evita acoplar migraciones, diseÃ±o o pruebas
    /// a un tenant HTTP real. Cuando no hay tenant activo, los filtros
    /// globales no restringen por tenant.
    /// </remarks>
    private sealed class NullTenantExecutionContext : ITenantExecutionContext
    {
        /// <summary>
        /// Instancia singleton del contexto tenant nulo.
        /// </summary>
        public static ITenantExecutionContext Instance { get; } =
            new NullTenantExecutionContext();

        /// <summary>
        /// No existe tenant activo en este contexto.
        /// </summary>
        public Guid? TenantId => null;
    }
}
