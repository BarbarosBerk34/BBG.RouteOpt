using Microsoft.AspNetCore.Identity;

namespace BBG.RouteOpt.Persistence.Identity;

/// <summary>
/// Sistem kullanıcısını temsil eden özelleştirilmiş Identity kullanıcı sınıfı.
/// Primary key tipi Guid olarak yapılandırılmıştır.
/// </summary>
public class AppUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public AppUser()
    {
        Id = Guid.NewGuid();
    }

    public AppUser(string userName, string? email = null, string? fullName = null) : this()
    {
        UserName = userName;
        Email = email;
        FullName = fullName ?? string.Empty;
    }
}
