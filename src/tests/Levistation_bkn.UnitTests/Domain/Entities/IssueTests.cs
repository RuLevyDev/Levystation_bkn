using Levistation_bkn.Domain.Entities;

namespace Levistation_bkn.UnitTests.Domain.Entities;

public class IssueTests
{
    [Fact]
    public void Constructor_WithValidData_CreatesIssue()
    {
        var tenantId = Guid.NewGuid();
        var projectId = Guid.NewGuid();

        var issue = new Issue(tenantId, projectId, "Broken login", "Investigate token flow");

        Assert.Equal(tenantId, issue.TenantId);
        Assert.Equal(projectId, issue.ProjectId);
        Assert.Equal("Broken login", issue.Title);
        Assert.Equal(IssueStatus.Open, issue.Status);
        Assert.NotEqual(Guid.Empty, issue.Id);
    }

    [Fact]
    public void Constructor_WithEmptyTitle_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Issue(Guid.NewGuid(), Guid.NewGuid(), "", null));
    }
}

