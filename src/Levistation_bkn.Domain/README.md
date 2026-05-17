# Levistation_bkn.Domain

## Rol
`Levistation_bkn.Domain` contiene reglas de negocio puras: entidades, enums, invariantes y contratos.

Flujo de dependencias permitido:

```text
API -> Application -> Domain
```

`Domain` no depende de ninguna otra capa.

## Que incluye hoy
- Entidades: `User`, `RefreshToken`, `Tenant`, `TenantMembership`, `Project`, `Issue`.
- Enums: `UserRole`, `TenantRole`, `IssueStatus`.
- Repositorios (contratos): `IUserRepository`, `ITenantRepository`, `ITenantMembershipRepository`, `IProjectRepository`, `IIssueRepository`, `IRefreshTokenRepository`.
- Frontera transaccional: `IUnitOfWork`.

## Reglas clave
- `User` es global (sin `TenantId`).
- `TenantMembership` define acceso contextual (`User + Tenant + Role`).
- `Project` e `Issue` son tenant-scoped (`TenantId`).
- Las entidades protegen invariantes en constructor/metodos y usan setters privados.
- Timestamps en UTC (`DateTime.UtcNow`).

## No permitido en Domain
- EF Core, `DbContext`, SQL.
- ASP.NET Core, `HttpContext`, controllers.
- JWT, hashing o servicios tecnicos.

## Checklist rapido
- Sin dependencias tecnicas nuevas.
- Invariantes en dominio, no en controlador.
- Contratos async con `CancellationToken`.
- Si una entidad es tenant-scoped, incluye `TenantId`.

