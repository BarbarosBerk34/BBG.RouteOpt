using BBG.RouteOpt.Domain.Common;
using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Domain.Entities;

/// <summary>
/// Depo siparişini ve toplama yaşam döngüsünü temsil eder.
/// Yaşam döngüsü invariant'ları ve toplama kuralları (BR-019, BR-020) entity düzeyinde doğrulanır.
/// </summary>
public class Order : BaseEntity
{
    public Guid WarehouseId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public OrderStatus Status { get; protected set; } = OrderStatus.Ready;
    public int Priority { get; set; } = 1;
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    public DateTime? PickingStartedAt { get; protected set; }
    public DateTime? PickingCompletedAt { get; protected set; }

    /// <summary>
    /// Sipariş toplamasını tamamlayan kullanıcının kimliği (Identity bağımsız Guid).
    /// </summary>
    public Guid? CompletedByUserId { get; protected set; }

    /// <summary>
    /// Eş zamanlı toplama işlemlerinde (concurrency) çakışmaları önlemek için veri tabanı satır sürüm damgası.
    /// </summary>
    public byte[]? RowVersion { get; set; }

    public string? Notes { get; set; }

    // Navigation properties
    public Warehouse Warehouse { get; set; } = null!;
    public ICollection<OrderLine> OrderLines { get; set; } = new List<OrderLine>();
    public ICollection<OptimizationRun> OptimizationRuns { get; set; } = new List<OptimizationRun>();

    // Parameterless constructor for EF Core
    public Order() { }

    public Order(Guid warehouseId, string orderNumber, int priority = 1)
    {
        WarehouseId = warehouseId;
        OrderNumber = orderNumber;
        Priority = priority;
        Status = OrderStatus.Ready;
        OrderDate = DateTime.UtcNow;
    }

    /// <summary>
    /// Sipariş üzerinde toplama işlemini başlatır.
    /// BR-020: Completed siparişler yeniden toplama işlemine alınamaz.
    /// Invariant: Cancelled siparişler toplama işlemine alınamaz.
    /// BR-019: Aynı sipariş üzerinde eş zamanlı birden fazla aktif toplama işlemi başlatılamaz.
    /// </summary>
    public void StartPicking()
    {
        if (Status == OrderStatus.Completed)
        {
            throw new InvalidOperationException("Tamamlanmış bir sipariş yeniden toplama işlemine alınamaz.");
        }

        if (Status == OrderStatus.Cancelled)
        {
            throw new InvalidOperationException("İptal edilmiş bir sipariş toplama işlemine alınamaz.");
        }

        if (Status == OrderStatus.InProgress)
        {
            throw new InvalidOperationException("Sipariş için toplama işlemi zaten başlatılmış durumda. Eş zamanlı birden fazla aktif işlem yürütülemez.");
        }

        Status = OrderStatus.InProgress;
        PickingStartedAt = DateTime.UtcNow;
        PickingCompletedAt = null;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Toplama işlemini tamamlar.
    /// Invariant: Yalnızca toplama aşamasında (InProgress) olan bir sipariş tamamlanabilir.
    /// </summary>
    public void CompletePicking(Guid completedByUserId)
    {
        if (Status != OrderStatus.InProgress)
        {
            throw new InvalidOperationException("Yalnızca toplama aşamasında (InProgress) olan bir sipariş tamamlanabilir.");
        }

        Status = OrderStatus.Completed;
        CompletedByUserId = completedByUserId;
        PickingCompletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Siparişi iptal eder.
    /// Invariant: Tamamlanmış bir sipariş iptal edilemez.
    /// </summary>
    public void Cancel(string? reason = null)
    {
        if (Status == OrderStatus.Completed)
        {
            throw new InvalidOperationException("Tamamlanmış bir sipariş iptal edilemez.");
        }

        Status = OrderStatus.Cancelled;
        if (!string.IsNullOrWhiteSpace(reason))
        {
            Notes = string.IsNullOrWhiteSpace(Notes) ? reason : $"{Notes} | İptal Nedeni: {reason}";
        }
        UpdatedAt = DateTime.UtcNow;
    }
}
