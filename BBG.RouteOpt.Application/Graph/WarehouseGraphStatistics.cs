namespace BBG.RouteOpt.Application.Graph;

/// <summary>
/// Depo grafının topolojik ve metrik özet istatistiklerini temsil eder.
/// </summary>
public class WarehouseGraphStatistics
{
    /// <summary>
    /// Depodaki toplam ızgara hücre sayısı (RowCount x ColumnCount).
    /// </summary>
    public int TotalCellCount { get; init; }

    /// <summary>
    /// Yürünebilir düğüm sayısı (Walkway + Depot).
    /// </summary>
    public int WalkableNodeCount { get; init; }

    /// <summary>
    /// Toplam yönsüz ve tekil kenar sayısı.
    /// </summary>
    public int UndirectedEdgeCount { get; init; }

    /// <summary>
    /// Depot'tan erişilebilen yürünebilir düğüm sayısı.
    /// </summary>
    public int ReachableNodeCount { get; init; }

    /// <summary>
    /// Depot'tan erişilemeyen yürünebilir düğüm sayısı.
    /// </summary>
    public int UnreachableNodeCount { get; init; }

    /// <summary>
    /// Depoda tanımlı aktif toplama noktası sayısı.
    /// </summary>
    public int ActivePickingLocationCount { get; init; }

    /// <summary>
    /// Depot'tan erişilebilir koridor komşusuna sahip aktif toplama noktası sayısı.
    /// </summary>
    public int ReachablePickingLocationCount { get; init; }

    /// <summary>
    /// Depot'tan hiçbir koridor komşusuna erişilemeyen aktif toplama noktası sayısı.
    /// </summary>
    public int UnreachablePickingLocationCount { get; init; }

    /// <summary>
    /// Yürünebilir düğümler arasındaki ayrık bağlantılı bileşen (connected component) sayısı.
    /// </summary>
    public int ConnectedComponentCount { get; init; }

    /// <summary>
    /// Graf üzerindeki tüm tekil kenarların metre cinsinden toplam uzunluğu.
    /// </summary>
    public double TotalEdgeLength { get; init; }

    /// <summary>
    /// Graf düğümlerinin ortalama derecesi (2 * EdgeCount / NodeCount).
    /// </summary>
    public double AverageDegree { get; init; }

    /// <summary>
    /// Depot'tan düğüm erişilebilirlik yüzdesi (0.0 .. 100.0).
    /// </summary>
    public double NodeReachabilityPercentage =>
        WalkableNodeCount > 0 ? Math.Round((double)ReachableNodeCount / WalkableNodeCount * 100.0, 2) : 0.0;

    /// <summary>
    /// Toplama noktası erişilebilirlik yüzdesi (0.0 .. 100.0).
    /// </summary>
    public double PickingLocationReachabilityPercentage =>
        ActivePickingLocationCount > 0 ? Math.Round((double)ReachablePickingLocationCount / ActivePickingLocationCount * 100.0, 2) : 100.0;
}
