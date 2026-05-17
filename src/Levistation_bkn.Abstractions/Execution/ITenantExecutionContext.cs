namespace Levistation_bkn.Abstractions.Execution;

public interface ITenantExecutionContext
{
    Guid? TenantId { get; }
}

