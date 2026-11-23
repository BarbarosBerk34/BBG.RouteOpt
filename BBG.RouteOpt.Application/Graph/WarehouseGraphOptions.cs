namespace BBG.RouteOpt.Application.Graph;

/// <summary>
/// Depo graf modelini oluşturma ve topoloji kurallarını yapılandırma seçenekleri.
/// </summary>
public class WarehouseGraphOptions
{
    /// <summary>
    /// Paketleme istasyonlarının (PackingStation) toplayıcı tarafından yürünebilir koridor düğümü kabul edilip edilmeyeceği.
    /// Varsayılan: false (Task 04 kuralları gereği).
    /// İleride iş kuralı değiştiğinde tek merkezden yapılandırılabilir.
    /// </summary>
    public bool IncludePackingStationsAsWalkable { get; set; } = false;

    /// <summary>
    /// Bir ızgara hücresinin yürünebilir graf düğümüne dönüştürülüp dönüştürülemeyeceğini merkezi kurala göre doğrular.
    /// </summary>
    public bool IsCellWalkable(Domain.Enums.WarehouseCellType cellType, bool isAccessible)
    {
        if (!isAccessible) return false;

        return cellType switch
        {
            Domain.Enums.WarehouseCellType.Walkway => true,
            Domain.Enums.WarehouseCellType.Depot => true,
            Domain.Enums.WarehouseCellType.PackingStation => IncludePackingStationsAsWalkable,
            Domain.Enums.WarehouseCellType.StorageRack => false,
            Domain.Enums.WarehouseCellType.Obstacle => false,
            _ => false
        };
    }
}
