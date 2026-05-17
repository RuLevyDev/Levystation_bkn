# Levistation_bkn.Persistence

## Rol
`Levistation_bkn.Persistence` contiene acceso a datos con EF Core y PostgreSQL.

## Que incluye hoy
- `Levistation_bknDbContext`.
- Configuracion de modelo y relaciones.
- Migraciones EF Core.
- Repositorios concretos:
  - `PostgresUserRepository`
  - `PostgresRefreshTokenRepository`
  - `PostgresTenantRepository`
  - `PostgresTenantMembershipRepository`
  - `PostgresProjectRepository`
  - `PostgresIssueRepository`

## Dependencias
- Depende de `Domain` y `Levistation_bkn.Abstractions`.
- No depende de `Application`.

## Multi-tenant
- Entidades globales: `User`, `RefreshToken`, `Tenant`, `TenantMembership`.
- Entidades tenant-scoped: `Project`, `Issue`.
- Query filters globales activos en `Project` e `Issue` por `TenantId` usando `ITenantExecutionContext`.
- Los repositorios tenant-scoped mantienen filtro explicito por defensa adicional.

## Migraciones actuales
- `InitialCreate`
- `AddTenantsAndProjects`
- `AddIssues`

## Reglas
- Sin logica de negocio profunda en repositorios.
- Metodos async con `CancellationToken`.
- Indices compuestos orientados a queries tenant-scoped.

## No permitido en Persistence
- Lectura de headers HTTP.
- JWT/autenticacion.
- Casos de uso de `Application`.

