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

public class UserIssueEndToEndTests
{
    [Fact]
    public async Task CurrentProjectIssuesEndpoints_CreateUpdateAndDeleteIssueWithinTenant()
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
        client.DefaultRequestHeaders.Add("X-Tenant-Id", tenantId.ToString());

        var createProjectResponse = await client.PostAsJsonAsync("/api/tenants/current/projects", new
        {
            name = "Platform",
            description = "Core SaaS backend"
        });
        createProjectResponse.EnsureSuccessStatusCode();
        var projectPayload = await ReadJsonAsync(createProjectResponse);
        var projectId = projectPayload.RootElement.GetProperty("id").GetGuid();

        var createIssueResponse = await client.PostAsJsonAsync($"/api/tenants/current/projects/{projectId}/issues", new
        {
            title = "Broken login",
            description = "Investigate token flow"
        });
        createIssueResponse.EnsureSuccessStatusCode();
        var issuePayload = await ReadJsonAsync(createIssueResponse);
        var issueId = issuePayload.RootElement.GetProperty("id").GetGuid();

        var listResponse = await client.GetAsync($"/api/tenants/current/projects/{projectId}/issues");
        listResponse.EnsureSuccessStatusCode();
        var listPayload = await ReadJsonAsync(listResponse);
        Assert.Single(listPayload.RootElement.EnumerateArray());

        var updateResponse = await client.PutAsJsonAsync($"/api/tenants/current/projects/{projectId}/issues/{issueId}", new
        {
            title = "Broken login flow",
            description = "Investigate refresh token flow",
            status = IssueStatus.InProgress
        });
        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

        var updatedListResponse = await client.GetAsync($"/api/tenants/current/projects/{projectId}/issues");
        updatedListResponse.EnsureSuccessStatusCode();
        var updatedPayload = await ReadJsonAsync(updatedListResponse);
        var issue = Assert.Single(updatedPayload.RootElement.EnumerateArray());
        Assert.Equal("Broken login flow", issue.GetProperty("title").GetString());
        Assert.Equal((int)IssueStatus.InProgress, issue.GetProperty("status").GetInt32());

        var deleteResponse = await client.DeleteAsync($"/api/tenants/current/projects/{projectId}/issues/{issueId}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task CurrentProjectIssuesEndpoints_MemberCannotDeleteIssue()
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

        var createProjectResponse = await client.PostAsJsonAsync("/api/tenants/current/projects", new
        {
            name = "Platform",
            description = "Core SaaS backend"
        });
        createProjectResponse.EnsureSuccessStatusCode();
        var projectPayload = await ReadJsonAsync(createProjectResponse);
        var projectId = projectPayload.RootElement.GetProperty("id").GetGuid();

        var createIssueResponse = await client.PostAsJsonAsync($"/api/tenants/current/projects/{projectId}/issues", new
        {
            title = "Broken login",
            description = "Investigate token flow"
        });
        createIssueResponse.EnsureSuccessStatusCode();
        var issuePayload = await ReadJsonAsync(createIssueResponse);
        var issueId = issuePayload.RootElement.GetProperty("id").GetGuid();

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

        var deleteResponse = await client.DeleteAsync($"/api/tenants/current/projects/{projectId}/issues/{issueId}");
        Assert.Equal(HttpStatusCode.Forbidden, deleteResponse.StatusCode);
    }

    private static async Task<JsonDocument> ReadJsonAsync(HttpResponseMessage response)
    {
        var stream = await response.Content.ReadAsStreamAsync();
        return await JsonDocument.ParseAsync(stream);
    }
}

