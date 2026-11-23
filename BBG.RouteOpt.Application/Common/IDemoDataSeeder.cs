namespace BBG.RouteOpt.Application.Common;

/// <summary>
/// Development ve Test ortamları için ilişkisel olarak tutarlı demo verileri tohumlayan servis arayüzü.
/// </summary>
public interface IDemoDataSeeder
{
    /// <summary>
    /// Eksik olan sistem rollerini, demo kullanıcıları, depoları, toplama noktalarını, ürünleri ve siparişleri idempotent şekilde oluşturur.
    /// </summary>
    Task SeedAsync(CancellationToken cancellationToken = default);
}
