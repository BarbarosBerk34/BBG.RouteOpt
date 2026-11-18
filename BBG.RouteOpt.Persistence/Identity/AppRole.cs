using Microsoft.AspNetCore.Identity;

namespace BBG.RouteOpt.Persistence.Identity;

/// <summary>
/// Sistem rolünü temsil eden özelleştirilmiş Identity rol sınıfı.
/// Primary key tipi Guid olarak yapılandırılmıştır.
/// </summary>
public class AppRole : IdentityRole<Guid>
{
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public AppRole()
    {
        Id = Guid.NewGuid();
    }

    public AppRole(string roleName, string? description = null) : base(roleName)
    {
        Id = Guid.NewGuid();
        Description = description;
    }
}
