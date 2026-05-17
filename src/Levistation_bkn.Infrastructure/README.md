# Levistation_bkn.Infrastructure

## Rol
`Levistation_bkn.Infrastructure` implementa detalles tecnicos requeridos por `Application`.

## Que implementa hoy
- Seguridad:
  - `BCryptPasswordHasher`
  - `JwtTokenGenerator`
  - `HttpCurrentUserService`
  - `HttpCurrentTenantService`
  - `TenantAuthorizationService`
  - `CurrentTenantExecutionContext`
- DI centralizada en `DependencyInjection/InfrastructureDependencyInjection.cs`.

## Reglas
- Implementa contratos de `Application`.
- Puede usar ASP.NET Core, claims, `IHttpContextAccessor`, JWT, bcrypt.
- No define reglas de negocio de dominio.

## Multi-tenant
- JWT representa identidad, no tenant activo.
- Tenant activo se resuelve por `X-Tenant-Id`.
- `TenantAuthorizationService` valida membership y rol minimo (`Owner/Admin/Member`).
- `CurrentTenantExecutionContext` adapta contexto para filtros de persistencia via `Levistation_bkn.Abstractions`.

## No permitido en Infrastructure
- Controllers.
- Queries EF/repositorios concretos (eso es `Persistence`).
- Reglas profundas del dominio.

