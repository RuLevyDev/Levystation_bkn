using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
using Levistation_bkn.Application.Features.Tenants.Queries;
using Levistation_bkn.Application.Features.Users.Commands;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Persistence.Contexts;
using Levistation_bkn.IntegrationTests.Support;

namespace Levistation_bkn.IntegrationTests.Users;

public class UserAuthenticationIntegrationTests
{
    [Fact]
    public async Task CreateUserCommand_ThroughMediator_UsesValidationHashingAndPersistence()
    {
        await using var factory = new TestApiFactory();
        factory.CreateClient();
        await factory.ResetDatabaseAsync();

        using var scope = factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var dbContext = scope.ServiceProvider.GetRequiredService<Levistation_bknDbContext>();
        var command = new CreateUserCommand("Ruben", "ruben@example.com", "secret123");

        var userId = await mediator.Send(command);

        var persistedUser = await dbContext.Users.FindAsync(userId);
        Assert.NotNull(persistedUser);
        Assert.Equal("ruben@example.com", persistedUser.Email);
        Assert.NotEqual("secret123", persistedUser.PasswordHash);
        Assert.Equal(UserRole.User, persistedUser.Role);
    }

    [Fact]
    public async Task CreateUserCommand_WithInvalidPayload_StopsAtValidationBehavior()
    {
        await using var factory = new TestApiFactory();
        factory.CreateClient();
        await factory.ResetDatabaseAsync();

        using var scope = factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var command = new CreateUserCommand("", "not-an-email", "123");

        await Assert.ThrowsAsync<ValidationException>(() => mediator.Send(command));
    }

    [Fact]
    public async Task RegisterUserCommand_CreatesUserTenantAndOwnerMembership()
    {
        await using var factory = new TestApiFactory();
        factory.CreateClient();
        await factory.ResetDatabaseAsync();

        using var scope = factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var dbContext = scope.ServiceProvider.GetRequiredService<Levistation_bknDbContext>();

        var result = await mediator.Send(new RegisterUserCommand("Ruben", "ruben@example.com", "secret123", "Acme"));

        Assert.NotEqual(Guid.Empty, result.UserId);
        Assert.NotEqual(Guid.Empty, result.TenantId);
        Assert.Equal("acme", result.TenantSlug);
        Assert.Single(dbContext.Users);
        Assert.Single(dbContext.Tenants);
        var membership = Assert.Single(dbContext.TenantMemberships);
        Assert.Equal(result.UserId, membership.UserId);
        Assert.Equal(result.TenantId, membership.TenantId);
        Assert.Equal(TenantRole.Owner, membership.Role);
    }

    [Fact]
    public async Task LoginCommand_AfterRegistration_ReturnsJwtRefreshTokenAndUserTenants()
    {
        await using var factory = new TestApiFactory();
        factory.CreateClient();
        await factory.ResetDatabaseAsync();

        using var scope = factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var dbContext = scope.ServiceProvider.GetRequiredService<Levistation_bknDbContext>();

        await mediator.Send(new RegisterUserCommand("Ruben", "ruben@example.com", "secret123", "Acme"));

        var result = await mediator.Send(new AuthenticateUserCommand("ruben@example.com", "secret123"));

        Assert.False(string.IsNullOrWhiteSpace(result.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(result.RefreshToken));
        Assert.Contains(dbContext.RefreshTokens, token => token.Token == result.RefreshToken);
        var tenant = Assert.Single(result.Tenants);
        Assert.Equal("Acme", tenant.Name);
        Assert.Equal(TenantRole.Owner, tenant.Role);
    }

    [Fact]
    public async Task GetUserTenantsQuery_AfterRegistration_ReturnsOwnedTenant()
    {
        await using var factory = new TestApiFactory();
        factory.CreateClient();
        await factory.ResetDatabaseAsync();

        using var scope = factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var registration = await mediator.Send(new RegisterUserCommand("Ruben", "ruben@example.com", "secret123", "Acme"));

        var result = await mediator.Send(new GetUserTenantsQuery(registration.UserId));

        var tenant = Assert.Single(result);
        Assert.Equal(registration.TenantId, tenant.TenantId);
        Assert.Equal("Acme", tenant.Name);
    }

    [Fact]
    public async Task GetCurrentTenantQuery_WithTenantHeaderContext_ReturnsTenantSummary()
    {
        await using var factory = new TestApiFactory();
        var client = factory.CreateClient();
        await factory.ResetDatabaseAsync();

        using var scope = factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var registration = await mediator.Send(new RegisterUserCommand("Ruben", "ruben@example.com", "secret123", "Acme"));

        var login = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "ruben@example.com",
            password = "secret123"
        });
        login.EnsureSuccessStatusCode();
        using var payload = await JsonDocument.ParseAsync(await login.Content.ReadAsStreamAsync());
        var accessToken = payload.RootElement.GetProperty("accessToken").GetString();

        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
        client.DefaultRequestHeaders.Add("X-Tenant-Id", registration.TenantId.ToString());

        var currentTenantResponse = await client.GetAsync("/api/tenants/current");

        currentTenantResponse.EnsureSuccessStatusCode();
        using var currentTenantPayload = await JsonDocument.ParseAsync(await currentTenantResponse.Content.ReadAsStreamAsync());
        Assert.Equal(registration.TenantId, currentTenantPayload.RootElement.GetProperty("tenantId").GetGuid());
        Assert.Equal("Acme", currentTenantPayload.RootElement.GetProperty("name").GetString());
    }

    [Fact]
    public async Task CurrentTenantMembersEndpoint_WhenCallerIsOwner_ReturnsTenantMembers()
    {
        await using var factory = new TestApiFactory();
        var client = factory.CreateClient();
        await factory.ResetDatabaseAsync();

        using var scope = factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var dbContext = scope.ServiceProvider.GetRequiredService<Levistation_bknDbContext>();

        var ownerRegistration = await mediator.Send(new RegisterUserCommand("Owner", "owner@example.com", "secret123", "Acme"));
        var memberRegistration = await mediator.Send(new RegisterUserCommand("Member", "member@example.com", "secret123", "Beta"));
        dbContext.TenantMemberships.Add(new TenantMembership(ownerRegistration.TenantId, memberRegistration.UserId, TenantRole.Member));
        await dbContext.SaveChangesAsync();

        var login = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "owner@example.com",
            password = "secret123"
        });
        login.EnsureSuccessStatusCode();
        using var payload = await JsonDocument.ParseAsync(await login.Content.ReadAsStreamAsync());
        var accessToken = payload.RootElement.GetProperty("accessToken").GetString();

        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
        client.DefaultRequestHeaders.Add("X-Tenant-Id", ownerRegistration.TenantId.ToString());

        var response = await client.GetAsync("/api/tenants/current/members");

        response.EnsureSuccessStatusCode();
        using var membersPayload = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        Assert.Equal(2, membersPayload.RootElement.GetArrayLength());
    }

    [Fact]
    public async Task CurrentTenantMembersEndpoint_WhenCallerIsMember_ReturnsForbidden()
    {
        await using var factory = new TestApiFactory();
        var client = factory.CreateClient();
        await factory.ResetDatabaseAsync();

        using var scope = factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var dbContext = scope.ServiceProvider.GetRequiredService<Levistation_bknDbContext>();

        var ownerRegistration = await mediator.Send(new RegisterUserCommand("Owner", "owner@example.com", "secret123", "Acme"));
        var memberRegistration = await mediator.Send(new RegisterUserCommand("Member", "member@example.com", "secret123", "Beta"));

        var betaMembership = await dbContext.TenantMemberships
            .FirstAsync(membership => membership.TenantId == memberRegistration.TenantId && membership.UserId == memberRegistration.UserId);
        betaMembership.ChangeRole(TenantRole.Member);

        dbContext.TenantMemberships.Add(new TenantMembership(ownerRegistration.TenantId, memberRegistration.UserId, TenantRole.Member));
        await dbContext.SaveChangesAsync();

        var login = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "member@example.com",
            password = "secret123"
        });
        login.EnsureSuccessStatusCode();
        using var payload = await JsonDocument.ParseAsync(await login.Content.ReadAsStreamAsync());
        var accessToken = payload.RootElement.GetProperty("accessToken").GetString();

        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
        client.DefaultRequestHeaders.Add("X-Tenant-Id", ownerRegistration.TenantId.ToString());

        var response = await client.GetAsync("/api/tenants/current/members");

        Assert.Equal(System.Net.HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CurrentTenantProjectsEndpoints_WhenCallerIsOwner_CreatesAndListsProjects()
    {
        await using var factory = new TestApiFactory();
        var client = factory.CreateClient();
        await factory.ResetDatabaseAsync();

        using var scope = factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var registration = await mediator.Send(new RegisterUserCommand("Owner", "owner@example.com", "secret123", "Acme"));

        var login = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "owner@example.com",
            password = "secret123"
        });
        login.EnsureSuccessStatusCode();
        using var loginPayload = await JsonDocument.ParseAsync(await login.Content.ReadAsStreamAsync());
        var accessToken = loginPayload.RootElement.GetProperty("accessToken").GetString();

        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
        client.DefaultRequestHeaders.Add("X-Tenant-Id", registration.TenantId.ToString());

        var createResponse = await client.PostAsJsonAsync("/api/tenants/current/projects", new
        {
            name = "Platform",
            description = "Core SaaS backend"
        });
        createResponse.EnsureSuccessStatusCode();

        var listResponse = await client.GetAsync("/api/tenants/current/projects");
        listResponse.EnsureSuccessStatusCode();
        using var listPayload = await JsonDocument.ParseAsync(await listResponse.Content.ReadAsStreamAsync());
        var project = Assert.Single(listPayload.RootElement.EnumerateArray());
        Assert.Equal("Platform", project.GetProperty("name").GetString());
    }

    [Fact]
    public async Task CurrentTenantProjectsEndpoints_WhenCallerIsOwner_UpdatesAndDeletesProjects()
    {
        await using var factory = new TestApiFactory();
        var client = factory.CreateClient();
        await factory.ResetDatabaseAsync();

        using var scope = factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var registration = await mediator.Send(new RegisterUserCommand("Owner", "owner@example.com", "secret123", "Acme"));

        var login = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "owner@example.com",
            password = "secret123"
        });
        login.EnsureSuccessStatusCode();
        using var loginPayload = await JsonDocument.ParseAsync(await login.Content.ReadAsStreamAsync());
        var accessToken = loginPayload.RootElement.GetProperty("accessToken").GetString();

        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
        client.DefaultRequestHeaders.Add("X-Tenant-Id", registration.TenantId.ToString());

        var createResponse = await client.PostAsJsonAsync("/api/tenants/current/projects", new
        {
            name = "Platform",
            description = "Core SaaS backend"
        });
        createResponse.EnsureSuccessStatusCode();
        using var createPayload = await JsonDocument.ParseAsync(await createResponse.Content.ReadAsStreamAsync());
        var projectId = createPayload.RootElement.GetProperty("id").GetGuid();

        var updateResponse = await client.PutAsJsonAsync($"/api/tenants/current/projects/{projectId}", new
        {
            name = "Platform V2",
            description = "Updated backend"
        });
        Assert.Equal(System.Net.HttpStatusCode.NoContent, updateResponse.StatusCode);

        var listResponse = await client.GetAsync("/api/tenants/current/projects");
        listResponse.EnsureSuccessStatusCode();
        using var listPayload = await JsonDocument.ParseAsync(await listResponse.Content.ReadAsStreamAsync());
        var project = Assert.Single(listPayload.RootElement.EnumerateArray());
        Assert.Equal("Platform V2", project.GetProperty("name").GetString());
        Assert.Equal("Updated backend", project.GetProperty("description").GetString());

        var deleteResponse = await client.DeleteAsync($"/api/tenants/current/projects/{projectId}");
        Assert.Equal(System.Net.HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var finalListResponse = await client.GetAsync("/api/tenants/current/projects");
        finalListResponse.EnsureSuccessStatusCode();
        using var finalListPayload = await JsonDocument.ParseAsync(await finalListResponse.Content.ReadAsStreamAsync());
        Assert.Empty(finalListPayload.RootElement.EnumerateArray());
    }

    [Fact]
    public async Task CurrentTenantProjectsEndpoints_WhenCallerIsMember_CannotUpdateOrDeleteProjects()
    {
        await using var factory = new TestApiFactory();
        var client = factory.CreateClient();
        await factory.ResetDatabaseAsync();

        using var scope = factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var dbContext = scope.ServiceProvider.GetRequiredService<Levistation_bknDbContext>();

        var ownerRegistration = await mediator.Send(new RegisterUserCommand("Owner", "owner@example.com", "secret123", "Acme"));
        var memberRegistration = await mediator.Send(new RegisterUserCommand("Member", "member@example.com", "secret123", "Beta"));

        var betaMembership = await dbContext.TenantMemberships
            .FirstAsync(membership => membership.TenantId == memberRegistration.TenantId && membership.UserId == memberRegistration.UserId);
        betaMembership.ChangeRole(TenantRole.Member);

        dbContext.TenantMemberships.Add(new TenantMembership(ownerRegistration.TenantId, memberRegistration.UserId, TenantRole.Member));
        await dbContext.SaveChangesAsync();

        var ownerLogin = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "owner@example.com",
            password = "secret123"
        });
        ownerLogin.EnsureSuccessStatusCode();
        using var ownerLoginPayload = await JsonDocument.ParseAsync(await ownerLogin.Content.ReadAsStreamAsync());
        var ownerAccessToken = ownerLoginPayload.RootElement.GetProperty("accessToken").GetString();

        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", ownerAccessToken);
        client.DefaultRequestHeaders.Add("X-Tenant-Id", ownerRegistration.TenantId.ToString());

        var createResponse = await client.PostAsJsonAsync("/api/tenants/current/projects", new
        {
            name = "Platform",
            description = "Core SaaS backend"
        });
        createResponse.EnsureSuccessStatusCode();
        using var createPayload = await JsonDocument.ParseAsync(await createResponse.Content.ReadAsStreamAsync());
        var projectId = createPayload.RootElement.GetProperty("id").GetGuid();

        client.DefaultRequestHeaders.Authorization = null;
        client.DefaultRequestHeaders.Remove("X-Tenant-Id");

        var memberLogin = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "member@example.com",
            password = "secret123"
        });
        memberLogin.EnsureSuccessStatusCode();
        using var memberLoginPayload = await JsonDocument.ParseAsync(await memberLogin.Content.ReadAsStreamAsync());
        var memberAccessToken = memberLoginPayload.RootElement.GetProperty("accessToken").GetString();

        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", memberAccessToken);
        client.DefaultRequestHeaders.Add("X-Tenant-Id", ownerRegistration.TenantId.ToString());

        var updateResponse = await client.PutAsJsonAsync($"/api/tenants/current/projects/{projectId}", new
        {
            name = "Platform V2",
            description = "Updated backend"
        });
        Assert.Equal(System.Net.HttpStatusCode.Forbidden, updateResponse.StatusCode);

        var deleteResponse = await client.DeleteAsync($"/api/tenants/current/projects/{projectId}");
        Assert.Equal(System.Net.HttpStatusCode.Forbidden, deleteResponse.StatusCode);
    }
}

