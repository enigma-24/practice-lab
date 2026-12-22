using Microsoft.AspNetCore.Identity;

namespace PracticeLab.Api.Domain;

public sealed class AppUser : IdentityUser<Guid>
{
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
