# Levistation_bkn.Application

## Rol
`Levistation_bkn.Application` orquesta casos de uso con MediatR (commands/queries/handlers), validacion y behaviors.

Depende de `Domain` y contratos propios (`Interfaces`).

## Estructura principal
- `Features/*`: casos de uso por modulo (`Users`, `Tenants`, `Projects`, `Issues`).
- `Behaviors`: `ValidationBehavior`, `TenantAccessBehavior`.
- `Interfaces`: contratos tecnicos (`ICurrentUserService`, `ICurrentTenantService`, `ITenantAuthorizationService`, `IPasswordHasher`, `IJwtTokenGenerator`).
- `Exceptions`: semanticas de aplicacion (`NotFoundException`, `ForbiddenAccessException`).

## Convenciones
- Commands/queries como `record`.
- Handlers sin `DbContext` ni `HttpContext`.
- `CancellationToken` propagado.
- Validacion con FluentValidation.
- Escrituras coordinadas con `IUnitOfWork`.

## Multi-tenant actual
- Requests tenant-scoped implementan `ITenantScopedRequest`.
- `TenantAccessBehavior` valida usuario autenticado, tenant activo y membership activa.
- Autorizacion contextual por rol en `ITenantAuthorizationService`.
- `X-Tenant-Id` define contexto activo por request.

## Estado funcional
- Auth + refresh token.
- Registro crea `User + Tenant + OwnerMembership`.
- Endpoints/casos de uso para tenants actuales.
- CRUD tenant-scoped para `Project` y `Issue`.

## No permitido en Application
- Respuestas HTTP (`IActionResult`).
- Dependencia directa de EF Core o repos concretos.
- Logica de infraestructura (JWT/BCrypt concretos).

