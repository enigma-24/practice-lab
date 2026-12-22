using PracticeLab.Api.Tenancy;

namespace PracticeLab.Api.Tests.Tenancy;

public sealed class TenantSlugTests
{
    [Fact]
    public void Normalize_TrimsAndLowercases()
    {
        string normalized = TenantSlug.Normalize("  Downtown-Massage  ");

        Assert.Equal("downtown-massage", normalized);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Normalize_EmptyOrWhitespace_Throws(string slug)
    {
        Assert.Throws<ArgumentException>(() => TenantSlug.Normalize(slug));
    }
}