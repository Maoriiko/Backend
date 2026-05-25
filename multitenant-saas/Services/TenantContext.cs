namespace MultiTenantSaas.Services;

public class TenantContext
{
    public string? TenantId { get; private set; }
    public bool IsResolved => TenantId != null;
    public void SetTenant(string tenantId) => TenantId = tenantId;
}
