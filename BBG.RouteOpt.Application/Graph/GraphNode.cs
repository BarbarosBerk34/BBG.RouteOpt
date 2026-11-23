using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Application.Graph;

/// <summary>
/// Depo ızgara sistemindeki yürünebilir bir hücreyi (Walkway veya Depot) temsil eden graf düğümü.
/// </summary>
public class GraphNode
{
    /// <summary>
    /// Düğümün deterministik ve çakışmasız kimliği (Örn: "node_2_5").
    /// </summary>
    public string Id { get; }

    /// <summary>
    /// Bağlı olduğu kaynak veritabanı hücre kimliği (WarehouseCell.Id).
    /// </summary>
    public Guid WarehouseCellId { get; }

    /// <summary>
    /// Izgara satır indeksi (0-based, Y ekseni yönü).
    /// </summary>
    public int Row { get; }

    /// <summary>
    /// Izgara sütun indeksi (0-based, X ekseni yönü).
    /// </summary>
    public int Column { get; }

    /// <summary>
    /// Metre cinsinden X koordinatı (Hücre merkezinin fiziksel genişlik konumu).
    /// </summary>
    public double X { get; }

    /// <summary>
    /// Metre cinsinden Y koordinatı (Hücre merkezinin fiziksel uzunluk konumu).
    /// </summary>
    public double Y { get; }

    /// <summary>
    /// Hücrenin tipi (Yalnızca Walkway veya Depot tipindeki hücreler düğüm olabilir).
    /// </summary>
    public WarehouseCellType CellType { get; }

    /// <summary>
    /// Düğümün Depot (başlangıç/bitiş noktası) olup olmadığını belirtir.
    /// </summary>
    public bool IsDepot => CellType == WarehouseCellType.Depot;

    public GraphNode(string id, Guid warehouseCellId, int row, int column, double x, double y, WarehouseCellType cellType)
    {
        Id = id;
        WarehouseCellId = warehouseCellId;
        Row = row;
        Column = column;
        X = x;
        Y = y;
        CellType = cellType;
    }

    /// <summary>
    /// Satır ve sütun koordinatlarından deterministik düğüm kimliği üretir.
    /// </summary>
    public static string CreateId(int row, int column) => $"node_{row}_{column}";

    public override string ToString() => $"{Id} ({CellType} @ [{Row},{Column}])";
}
