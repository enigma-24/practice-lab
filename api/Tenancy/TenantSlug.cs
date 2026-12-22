namespace PracticeLab.Api.Tenancy;

public static class TenantSlug
{
    public static string Normalize(string slug)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        return slug.Trim().ToLowerInvariant();
    }
}