using Levistation_bkn.Domain.Entities;

namespace Levistation_bkn.UnitTests.Domain.Entities;

public class ProjectTests
{
    [Fact]
    public void Constructor_WithValidData_CreatesProject()
    {
        var tenantId = Guid.NewGuid();

        var project = new Project(tenantId, "Core API", "Main backend project");

        Assert.Equal(tenantId, project.TenantId);
        Assert.Equal("Core API", project.Name);
        Assert.Equal("Main backend project", project.Description);
        Assert.NotEqual(Guid.Empty, project.Id);
    }

    [Fact]
    public void Constructor_WithEmptyName_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Project(Guid.NewGuid(), "", null));
    }
}

