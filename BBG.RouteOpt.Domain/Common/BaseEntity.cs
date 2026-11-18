namespace BBG.RouteOpt.Domain.Common;

/// <summary>
/// Tüm domain entity'leri için temel sınıf.
/// Ortak kimlik (Guid) ve denetim (audit) alanlarını yönetir.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
