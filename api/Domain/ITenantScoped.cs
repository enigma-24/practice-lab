namespace PracticeLab.Api.Domain;

public interface ITenantScoped
{
    Guid TenantId { get; set; }
}
