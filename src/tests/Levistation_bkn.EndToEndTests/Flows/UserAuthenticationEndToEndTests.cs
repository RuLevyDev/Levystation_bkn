using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Levistation_bkn.Application.Features.Users.Commands;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Persistence.Contexts;
using Levistation_bkn.EndToEndTests.Support;

namespace Levistation_bkn.EndToEndTests.Flows;

public class UserAuthenticationEndToEndTests
{
    [Fact]
    public async Task RegisterLoginAndRefresh_ThroughHttp_CompletesAuthenticationFlow()
    {
        await using var factory = new TestApiFactory();
        var client = factory.CreateClient();
        await factory.ResetDatabaseAsync();

        var registerResponse = await client.PostAsJsonAsync("/api/auth/register", new
        {
            name = "Ruben",
            email = "ruben@example.com",
            password = "secret123",
            tenantName = "Acme"
        });

        registerResponse.EnsureSuccessStatusCode();
        var registerPayload = await ReadJsonAsync(registerResponse);
        var registeredUserId = registerPayload.RootElement.GetProperty("userId").GetGuid();
        var registeredTenantId = registerPayload.RootElement.GetProperty("tenantId").GetGuid();
        Assert.NotEqual(Guid.Empty, registeredUserId);
        Assert.NotEqual(Guid.Empty, registeredTenantId);

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "ruben@example.com",
            password = "secret123"
        });

        loginResponse.EnsureSuccessStatusCode();
        var loginPayload = await ReadJsonAsync(loginResponse);
        var accessToken = loginPayload.RootElement.GetProperty("accessToken").GetString();
        var refreshToken = loginPayload.RootElement.GetProperty("refreshToken").GetString();
        Assert.False(string.IsNullOrWhiteSpace(accessToken));
        Assert.False(string.IsNullOrWhiteSpace(refreshToken));
        var loginTenants = loginPayload.RootElement.GetProperty("tenants");
        Assert.Equal(1, loginTenants.GetArrayLength());
        Assert.Equal(registeredTenantId, loginTenants[0].GetProperty("tenantId").GetGuid());

        var refreshResponse = await client.PostAsJsonAsync("/api/auth/refresh", new
        {
            token = refreshToken
        });

        refreshResponse.EnsureSuccessStatusCode();
        var refreshPayload = await ReadJsonAsync(refreshResponse);
        Assert.False(string.IsNullOrWhiteSpace(refreshPayload.RootElement.GetProperty("accessToken").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(refreshPayload.RootElement.GetProperty("refreshToken").GetString()));
        Assert.NotEqual(refreshToken, refreshPayload.RootElement.GetProperty("refreshToken").GetString());
        Assert.Equal(1, refreshPayload.RootElement.GetProperty("tenants").GetArrayLength());

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        var tenantsResponse = await client.GetAsync("/api/tenants");
        tenantsResponse.EnsureSuccessStatusCode();
        var tenantsPayload = await ReadJsonAsync(tenantsResponse);
        Assert.Equal(1, tenantsPayload.RootElement.GetArrayLength());
        Assert.Equal("Acme", tenantsPayload.RootElement[0].GetProperty("name").GetString());

        client.DefaultRequestHeaders.Add("X-Tenant-Id", registeredTenantId.ToString());
        var currentTenantResponse = await client.GetAsync("/api/tenants/current");
        currentTenantResponse.EnsureSuccessStatusCode();
        var currentTenantPayload = await ReadJsonAsync(currentTenantResponse);
        Assert.Equal(registeredTenantId, currentTenantPayload.RootElement.GetProperty("tenantId").GetGuid());
        Assert.Equal("Acme", currentTenantPayload.RootElement.GetProperty("name").GetString());
    }

    [Fact]
    public async Task CurrentTenantEndpoint_WithoutHeader_ReturnsBadRequest()
    {
        await using var factory = new TestApiFactory();
        var client = factory.CreateClient();
        await factory.ResetDatabaseAsync();

        await client.PostAsJsonAsync("/api/auth/register", new
        {
            name = "Ruben",
            email = "ruben@example.com",
            password = "secret123",
            tenantName = "Acme"
        });

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "ruben@example.com",
            password = "secret123"
        });
        loginResponse.EnsureSuccessStatusCode();
        var loginPayload = await ReadJsonAsync(loginResponse);
        var accessToken = loginPayload.RootElement.GetProperty("accessToken").GetString();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        var currentTenantResponse = await client.GetAsync("/api/tenants/current");

        Assert.Equal(HttpStatusCode.BadRequest, currentTenantResponse.StatusCode);
    }

    [Fact]
    public async Task CurrentTenantEndpoint_WithForeignTenant_ReturnsForbidden()
    {
        await using var factory = new TestApiFactory();
        var client = factory.CreateClient();
        await factory.ResetDatabaseAsync();

        var firstRegister = await client.PostAsJsonAsync("/api/auth/register", new
        {
            name = "Ruben",
            email = "ruben@example.com",
            password = "secret123",
            tenantName = "Acme"
        });
        firstRegister.EnsureSuccessStatusCode();

        var secondRegister = await client.PostAsJsonAsync("/api/auth/register", new
        {
            name = "Ana",
            email = "ana@example.com",
            password = "secret123",
            tenantName = "Beta"
        });
        secondRegister.EnsureSuccessStatusCode();
        var secondRegisterPayload = await ReadJsonAsync(secondRegister);
        var foreignTenantId = secondRegisterPayload.RootElement.GetProperty("tenantId").GetGuid();

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "ruben@example.com",
            password = "secret123"
        });
        loginResponse.EnsureSuccessStatusCode();
        var loginPayload = await ReadJsonAsync(loginResponse);
        var accessToken = loginPayload.RootElement.GetProperty("accessToken").GetString();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        client.DefaultRequestHeaders.Add("X-Tenant-Id", foreignTenantId.ToString());
        var currentTenantResponse = await client.GetAsync("/api/tenants/current");

        Assert.Equal(HttpStatusCode.Forbidden, currentTenantResponse.StatusCode);
    }

    [Fact]
    public async Task CurrentTenantMembersEndpoint_EnforcesTenantRoleAuthorization()
    {
        await using var factory = new TestApiFactory();
        var client = factory.CreateClient();
        await factory.ResetDatabaseAsync();

        var ownerRegister = await client.PostAsJsonAsync("/api/auth/register", new
        {
            name = "Owner",
            email = "owner@example.com",
            password = "secret123",
            tenantName = "Acme"
        });
        ownerRegister.EnsureSuccessStatusCode();
        var ownerPayload = await ReadJsonAsync(ownerRegister);
        var tenantId = ownerPayload.RootElement.GetProperty("tenantId").GetGuid();

        var memberRegister = await client.PostAsJsonAsync("/api/auth/register", new
        {
            name = "Member",
            email = "member@example.com",
            password = "secret123",
            tenantName = "Beta"
        });
        memberRegister.EnsureSuccessStatusCode();
        var memberPayload = await ReadJsonAsync(memberRegister);
        var memberUserId = memberPayload.RootElement.GetProperty("userId").GetGuid();

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<Levistation_bknDbContext>();
            dbContext.TenantMemberships.Add(new TenantMembership(tenantId, memberUserId, TenantRole.Member));
            await dbContext.SaveChangesAsync();
        }

        var ownerLogin = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "owner@example.com",
            password = "secret123"
        });
        ownerLogin.EnsureSuccessStatusCode();
        var ownerLoginPayload = await ReadJsonAsync(ownerLogin);
        var ownerToken = ownerLoginPayload.RootElement.GetProperty("accessToken").GetString();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", ownerToken);
        client.DefaultRequestHeaders.Remove("X-Tenant-Id");
        client.DefaultRequestHeaders.Add("X-Tenant-Id", tenantId.ToString());
        var ownerMembersResponse = await client.GetAsync("/api/tenants/current/members");
        ownerMembersResponse.EnsureSuccessStatusCode();

        var memberLogin = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "member@example.com",
            password = "secret123"
        });
        memberLogin.EnsureSuccessStatusCode();
        var memberLoginPayload = await ReadJsonAsync(memberLogin);
        var memberToken = memberLoginPayload.RootElement.GetProperty("accessToken").GetString();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", memberToken);
        client.DefaultRequestHeaders.Remove("X-Tenant-Id");
        client.DefaultRequestHeaders.Add("X-Tenant-Id", tenantId.ToString());
        var memberMembersResponse = await client.GetAsync("/api/tenants/current/members");

        Assert.Equal(HttpStatusCode.Forbidden, memberMembersResponse.StatusCode);
    }

    [Fact]
    public async Task CurrentTenantProjectsEndpoints_CreateAndListProjectsWithinTenant()
    {
        await using var factory = new TestApiFactory();
        var client = factory.CreateClient();
        await factory.ResetDatabaseAsync();

        var registerResponse = await client.PostAsJsonAsync("/api/auth/register", new
        {
            name = "Owner",
            email = "owner@example.com",
            password = "secret123",
            tenantName = "Acme"
        });
        registerResponse.EnsureSuccessStatusCode();
        var registerPayload = await ReadJsonAsync(registerResponse);
        var tenantId = registerPayload.RootElement.GetProperty("tenantId").GetGuid();

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "owner@example.com",
            password = "secret123"
        });
        loginResponse.EnsureSuccessStatusCode();
        var loginPayload = await ReadJsonAsync(loginResponse);
        var accessToken = loginPayload.RootElement.GetProperty("accessToken").GetString();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        client.DefaultRequestHeaders.Remove("X-Tenant-Id");
        client.DefaultRequestHeaders.Add("X-Tenant-Id", tenantId.ToString());

        var createResponse = await client.PostAsJsonAsync("/api/tenants/current/projects", new
        {
            name = "Platform",
            description = "Core SaaS backend"
        });
        createResponse.EnsureSuccessStatusCode();

        var listResponse = await client.GetAsync("/api/tenants/current/projects");
        listResponse.EnsureSuccessStatusCode();
        var listPayload = await ReadJsonAsync(listResponse);
        var project = Assert.Single(listPayload.RootElement.EnumerateArray());
        Assert.Equal("Platform", project.GetProperty("name").GetString());
    }

    [Fact]
    public async Task CurrentTenantProjectsEndpoints_UpdateAndDeleteProjectWithinTenant()
    {
        await using var factory = new TestApiFactory();
        var client = factory.CreateClient();
        await factory.ResetDatabaseAsync();

        var registerResponse = await client.PostAsJsonAsync("/api/auth/register", new
        {
            name = "Owner",
            email = "owner@example.com",
            password = "secret123",
            tenantName = "Acme"
        });
        registerResponse.EnsureSuccessStatusCode();
        var registerPayload = await ReadJsonAsync(registerResponse);
        var tenantId = registerPayload.RootElement.GetProperty("tenantId").GetGuid();

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "owner@example.com",
            password = "secret123"
        });
        loginResponse.EnsureSuccessStatusCode();
        var loginPayload = await ReadJsonAsync(loginResponse);
        var accessToken = loginPayload.RootElement.GetProperty("accessToken").GetString();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        client.DefaultRequestHeaders.Remove("X-Tenant-Id");
        client.DefaultRequestHeaders.Add("X-Tenant-Id", tenantId.ToString());

        var createResponse = await client.PostAsJsonAsync("/api/tenants/current/projects", new
        {
            name = "Platform",
            description = "Core SaaS backend"
        });
        createResponse.EnsureSuccessStatusCode();
        var createPayload = await ReadJsonAsync(createResponse);
        var projectId = createPayload.RootElement.GetProperty("id").GetGuid();

        var updateResponse = await client.PutAsJsonAsync($"/api/tenants/current/projects/{projectId}", new
        {
            name = "Platform V2",
            description = "Updated backend"
        });
        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

        var listResponse = await client.GetAsync("/api/tenants/current/projects");
        listResponse.EnsureSuccessStatusCode();
        var listPayload = await ReadJsonAsync(listResponse);
        var project = Assert.Single(listPayload.RootElement.EnumerateArray());
        Assert.Equal("Platform V2", project.GetProperty("name").GetString());

        var deleteResponse = await client.DeleteAsync($"/api/tenants/current/projects/{projectId}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var finalListResponse = await client.GetAsync("/api/tenants/current/projects");
        finalListResponse.EnsureSuccessStatusCode();
        var finalListPayload = await ReadJsonAsync(finalListResponse);
        Assert.Empty(finalListPayload.RootElement.EnumerateArray());
    }

    [Fact]
    public async Task CurrentTenantProjectsEndpoints_MemberCannotUpdateOrDeleteProject()
    {
        await using var factory = new TestApiFactory();
        var client = factory.CreateClient();
        await factory.ResetDatabaseAsync();

        var ownerRegister = await client.PostAsJsonAsync("/api/auth/register", new
        {
            name = "Owner",
            email = "owner@example.com",
            password = "secret123",
            tenantName = "Acme"
        });
        ownerRegister.EnsureSuccessStatusCode();
        var ownerPayload = await ReadJsonAsync(ownerRegister);
        var tenantId = ownerPayload.RootElement.GetProperty("tenantId").GetGuid();

        var memberRegister = await client.PostAsJsonAsync("/api/auth/register", new
        {
            name = "Member",
            email = "member@example.com",
            password = "secret123",
            tenantName = "Beta"
        });
        memberRegister.EnsureSuccessStatusCode();
        var memberPayload = await ReadJsonAsync(memberRegister);
        var memberUserId = memberPayload.RootElement.GetProperty("userId").GetGuid();

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<Levistation_bknDbContext>();
            var memberOwnMembership = await dbContext.TenantMemberships
                .FirstAsync(membership => membership.UserId == memberUserId && membership.TenantId != tenantId);
            memberOwnMembership.ChangeRole(TenantRole.Member);
            dbContext.TenantMemberships.Add(new TenantMembership(tenantId, memberUserId, TenantRole.Member));
            await dbContext.SaveChangesAsync();
        }

        var ownerLogin = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "owner@example.com",
            password = "secret123"
        });
        ownerLogin.EnsureSuccessStatusCode();
        var ownerLoginPayload = await ReadJsonAsync(ownerLogin);
        var ownerToken = ownerLoginPayload.RootElement.GetProperty("accessToken").GetString();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", ownerToken);
        client.DefaultRequestHeaders.Remove("X-Tenant-Id");
        client.DefaultRequestHeaders.Add("X-Tenant-Id", tenantId.ToString());

        var createResponse = await client.PostAsJsonAsync("/api/tenants/current/projects", new
        {
            name = "Platform",
            description = "Core SaaS backend"
        });
        createResponse.EnsureSuccessStatusCode();
        var createPayload = await ReadJsonAsync(createResponse);
        var projectId = createPayload.RootElement.GetProperty("id").GetGuid();

        var memberLogin = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "member@example.com",
            password = "secret123"
        });
        memberLogin.EnsureSuccessStatusCode();
        var memberLoginPayload = await ReadJsonAsync(memberLogin);
        var memberToken = memberLoginPayload.RootElement.GetProperty("accessToken").GetString();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", memberToken);
        client.DefaultRequestHeaders.Remove("X-Tenant-Id");
        client.DefaultRequestHeaders.Add("X-Tenant-Id", tenantId.ToString());

        var updateResponse = await client.PutAsJsonAsync($"/api/tenants/current/projects/{projectId}", new
        {
            name = "Platform V2",
            description = "Updated backend"
        });
        Assert.Equal(HttpStatusCode.Forbidden, updateResponse.StatusCode);

        var deleteResponse = await client.DeleteAsync($"/api/tenants/current/projects/{projectId}");
        Assert.Equal(HttpStatusCode.Forbidden, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task AdminEndpoint_RequiresAdminJwt()
    {
        await using var factory = new TestApiFactory();
        var client = factory.CreateClient();
        await factory.ResetDatabaseAsync();

        var anonymousResponse = await client.GetAsync("/api/users/admin");
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousResponse.StatusCode);

        using var scope = factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        await mediator.Send(new CreateUserCommand("Admin", "admin@example.com", "secret123", UserRole.Admin));

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "admin@example.com",
            password = "secret123"
        });
        loginResponse.EnsureSuccessStatusCode();
        var loginPayload = await ReadJsonAsync(loginResponse);
        var accessToken = loginPayload.RootElement.GetProperty("accessToken").GetString();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        var adminResponse = await client.GetAsync("/api/users/admin");

        adminResponse.EnsureSuccessStatusCode();
        var adminPayload = await ReadJsonAsync(adminResponse);
        Assert.Equal(
            "This endpoint is restricted to administrators.",
            adminPayload.RootElement.GetProperty("message").GetString());
    }

    private static async Task<JsonDocument> ReadJsonAsync(HttpResponseMessage response)
    {
        var stream = await response.Content.ReadAsStreamAsync();
        return await JsonDocument.ParseAsync(stream);
    }
}

