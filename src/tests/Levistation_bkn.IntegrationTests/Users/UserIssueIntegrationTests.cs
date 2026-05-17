using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
using Levistation_bkn.Application.Features.Users.Commands;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Persistence.Contexts;
using Levistation_bkn.IntegrationTests.Support;

namespace Levistation_bkn.IntegrationTests.Users;

public class UserIssueIntegrationTests
{
    [Fact]
    public async Task CurrentProjectIssuesEndpoints_WhenCallerIsOwner_CreatesListsUpdatesAndDeletesIssues()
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

        var createProjectResponse = await client.PostAsJsonAsync("/api/tenants/current/projects", new
        {
            name = "Platform",
            description = "Core SaaS backend"
        });
        createProjectResponse.EnsureSuccessStatusCode();
        using var projectPayload = await JsonDocument.ParseAsync(await createProjectResponse.Content.ReadAsStreamAsync());
        var projectId = projectPayload.RootElement.GetProperty("id").GetGuid();

        var createIssueResponse = await client.PostAsJsonAsync($"/api/tenants/current/projects/{projectId}/issues", new
        {
            title = "Broken login",
            description = "Investigate token flow"
        });
        createIssueResponse.EnsureSuccessStatusCode();
        using var issuePayload = await JsonDocument.ParseAsync(await createIssueResponse.Content.ReadAsStreamAsync());
        var issueId = issuePayload.RootElement.GetProperty("id").GetGuid();

        var listResponse = await client.GetAsync($"/api/tenants/current/projects/{projectId}/issues");
        listResponse.EnsureSuccessStatusCode();
        using var listPayload = await JsonDocument.ParseAsync(await listResponse.Content.ReadAsStreamAsync());
        var issue = Assert.Single(listPayload.RootElement.EnumerateArray());
        Assert.Equal("Broken login", issue.GetProperty("title").GetString());

        var updateResponse = await client.PutAsJsonAsync($"/api/tenants/current/projects/{projectId}/issues/{issueId}", new
        {
            title = "Broken login flow",
            description = "Investigate refresh token flow",
            status = IssueStatus.InProgress
        });
        Assert.Equal(System.Net.HttpStatusCode.NoContent, updateResponse.StatusCode);

        var updatedListResponse = await client.GetAsync($"/api/tenants/current/projects/{projectId}/issues");
        updatedListResponse.EnsureSuccessStatusCode();
        using var updatedPayload = await JsonDocument.ParseAsync(await updatedListResponse.Content.ReadAsStreamAsync());
        var updatedIssue = Assert.Single(updatedPayload.RootElement.EnumerateArray());
        Assert.Equal("Broken login flow", updatedIssue.GetProperty("title").GetString());
        Assert.Equal((int)IssueStatus.InProgress, updatedIssue.GetProperty("status").GetInt32());

        var deleteResponse = await client.DeleteAsync($"/api/tenants/current/projects/{projectId}/issues/{issueId}");
        Assert.Equal(System.Net.HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task CurrentProjectIssuesEndpoints_WhenCallerIsMember_CannotDeleteIssues()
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
        using var ownerPayload = await JsonDocument.ParseAsync(await ownerLogin.Content.ReadAsStreamAsync());
        var ownerToken = ownerPayload.RootElement.GetProperty("accessToken").GetString();

        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", ownerToken);
        client.DefaultRequestHeaders.Add("X-Tenant-Id", ownerRegistration.TenantId.ToString());

        var createProjectResponse = await client.PostAsJsonAsync("/api/tenants/current/projects", new
        {
            name = "Platform",
            description = "Core SaaS backend"
        });
        createProjectResponse.EnsureSuccessStatusCode();
        using var projectPayload = await JsonDocument.ParseAsync(await createProjectResponse.Content.ReadAsStreamAsync());
        var projectId = projectPayload.RootElement.GetProperty("id").GetGuid();

        var createIssueResponse = await client.PostAsJsonAsync($"/api/tenants/current/projects/{projectId}/issues", new
        {
            title = "Broken login",
            description = "Investigate token flow"
        });
        createIssueResponse.EnsureSuccessStatusCode();
        using var issuePayload = await JsonDocument.ParseAsync(await createIssueResponse.Content.ReadAsStreamAsync());
        var issueId = issuePayload.RootElement.GetProperty("id").GetGuid();

        client.DefaultRequestHeaders.Authorization = null;
        client.DefaultRequestHeaders.Remove("X-Tenant-Id");

        var memberLogin = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "member@example.com",
            password = "secret123"
        });
        memberLogin.EnsureSuccessStatusCode();
        using var memberPayload = await JsonDocument.ParseAsync(await memberLogin.Content.ReadAsStreamAsync());
        var memberToken = memberPayload.RootElement.GetProperty("accessToken").GetString();

        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", memberToken);
        client.DefaultRequestHeaders.Add("X-Tenant-Id", ownerRegistration.TenantId.ToString());

        var deleteResponse = await client.DeleteAsync($"/api/tenants/current/projects/{projectId}/issues/{issueId}");
        Assert.Equal(System.Net.HttpStatusCode.Forbidden, deleteResponse.StatusCode);
    }
}

