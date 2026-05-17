# Levistation_bkn.API

## Que es esta capa
`Levistation_bkn.API` es la puerta de entrada HTTP del sistema.

Su responsabilidad es exponer endpoints REST, componer dependencias y configurar middleware transversal.

No contiene reglas de negocio profundas. Esas viven en `Application` y `Domain`.

## Rol en la arquitectura
Flujo principal:

```text
API -> Application -> Domain
```

ComposiciÃ³n tÃ©cnica:

```text
API -> Infrastructure
API -> Persistence
```

Esta capa usa `AddApplication()`, `AddInfrastructure()` y `AddPersistence()` para componer el sistema.

## Estructura actual
```text
Levistation_bkn.API
â”œâ”€â”€ Controllers
â”‚   â”œâ”€â”€ AuthController.cs
â”‚   â”œâ”€â”€ TenantsController.cs
â”‚   â””â”€â”€ UsersController.cs
â”œâ”€â”€ Exceptions
â”‚   â””â”€â”€ GlobalExceptionHandler.cs
â”œâ”€â”€ Program.cs
â”œâ”€â”€ appsettings.json
â””â”€â”€ Levistation_bkn.API.http
```

## Responsabilidades principales
- Traducir HTTP a comandos/queries de MediatR.
- Aplicar autenticaciÃ³n, autorizaciÃ³n, CORS y rate limiting.
- Uniformar errores con `ProblemDetails`.
- Mantener controladores delgados y sin lÃ³gica de negocio.

## Seguridad y multi-tenant
- JWT representa identidad global del usuario.
- El tenant activo se resuelve por header `X-Tenant-Id`.
- La validaciÃ³n de acceso tenant y rol mÃ­nimo se ejecuta en `Application` (`TenantAccessBehavior` + `ITenantAuthorizationService`).
- La API no debe resolver reglas de permisos por ifs en controladores.

## Endpoints actuales
### Auth (`/api/auth`)
- `POST /register`
- `POST /login`
- `POST /refresh`

### Tenants (`/api/tenants`)
- `GET /`
- `GET /current`
- `GET /current/members`
- `GET /current/projects`
- `POST /current/projects`
- `PUT /current/projects/{projectId}`
- `DELETE /current/projects/{projectId}`
- `GET /current/projects/{projectId}/issues`
- `POST /current/projects/{projectId}/issues`
- `PUT /current/projects/{projectId}/issues/{issueId}`
- `DELETE /current/projects/{projectId}/issues/{issueId}`

### Users (`/api/users`)
- `GET /admin` (policy `AdminOnly`)
- `POST /admin` (policy `AdminOnly`)

## Program.cs: composiciÃ³n y pipeline
`Program.cs` registra:
- Controllers.
- `GlobalExceptionHandler`.
- `Authentication` JWT.
- `Authorization` con policy `AdminOnly`.
- CORS abierta (`DefaultCorsPolicy`).
- Rate limiter fijo.
- OpenAPI/Swagger.

Orden de middleware actual:
1. `UseExceptionHandler`
2. `UseHttpsRedirection`
3. `UseCors`
4. `UseRateLimiter`
5. `UseAuthentication`
6. `UseAuthorization`
7. `MapControllers`

## Manejo de errores
`GlobalExceptionHandler` centraliza mapeos de excepciones a HTTP:
- `ValidationException` y `ArgumentException` -> `400`
- `UnauthorizedAccessException` -> `401`
- `ForbiddenAccessException` -> `403`
- `NotFoundException` -> `404`
- `InvalidOperationException` -> `409`
- Error no controlado -> `500`

## Convenciones de esta capa
- Todos los endpoints asÃ­ncronos reciben `CancellationToken`.
- Controladores no usan repositorios ni `DbContext`.
- Controladores no crean lÃ³gica de negocio.
- Respuestas HTTP coherentes y predecibles.
- Toda excepciÃ³n funcional debe salir por el handler global.

## No permitido en API
- Reglas de negocio de dominio.
- Acceso directo a persistencia.
- Duplicar validaciones que ya estÃ¡n en `Application`.
- Resolver permisos tenant en controladores.

## Checklist rapido para cambios en API
- Â¿El endpoint delega a MediatR?
- Â¿El endpoint tenant-scoped respeta `X-Tenant-Id`?
- Â¿Se propaga `CancellationToken`?
- Â¿Los cÃ³digos HTTP son coherentes con el contrato?
- Â¿Los errores pasan por `GlobalExceptionHandler`?

