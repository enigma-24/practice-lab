namespace PracticeLab.Api.Domain;

public sealed class Membership : ITenantScoped
{
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;
    public Guid UserId { get; set; }
    public AppUser User { get; set; } = null!;
    public MembershipRole Role { get; set; }
}
