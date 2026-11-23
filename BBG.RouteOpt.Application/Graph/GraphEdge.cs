namespace BBG.RouteOpt.Application.Graph;

/// <summary>
/// İki komşu yürünebilir düğüm arasındaki yönsüz ve ağırlıklı bağlantıyı temsil eden kenar.
/// Fiziksel olarak tekil tutulur ve kanonik sıralama ile çift kenar (duplicate edge) oluşumu engellenir.
/// </summary>
public class GraphEdge : IEquatable<GraphEdge>
{
    /// <summary>
    /// Kenarın birinci uç düğüm kimliği (Kanonik sıralamada alfabetik olarak küçük olan).
    /// </summary>
    public string FromNodeId { get; }

    /// <summary>
    /// Kenarın ikinci uç düğüm kimliği (Kanonik sıralamada alfabetik olarak büyük olan).
    /// </summary>
    public string ToNodeId { get; }

    /// <summary>
    /// Metre cinsinden pozitif ve sonlu fiziksel mesafe ağırlığı (Weight).
    /// </summary>
    public double Weight { get; }

    public GraphEdge(string fromNodeId, string toNodeId, double weight)
    {
        if (string.IsNullOrWhiteSpace(fromNodeId))
            throw new ArgumentException("Başlangıç düğüm kimliği boş olamaz.", nameof(fromNodeId));

        if (string.IsNullOrWhiteSpace(toNodeId))
            throw new ArgumentException("Bitiş düğüm kimliği boş olamaz.", nameof(toNodeId));

        if (fromNodeId == toNodeId)
            throw new ArgumentException("Kendi kendine kenar (self-loop) oluşturulamaz.", nameof(toNodeId));

        if (weight <= 0 || double.IsNaN(weight) || double.IsInfinity(weight))
            throw new ArgumentOutOfRangeException(nameof(weight), "Kenar ağırlığı pozitif, sıfırdan büyük ve sonlu bir sayı olmalıdır.");

        // Deterministik kanonik sıra (küçük ID her zaman FromNodeId olur)
        if (string.CompareOrdinal(fromNodeId, toNodeId) > 0)
        {
            FromNodeId = toNodeId;
            ToNodeId = fromNodeId;
        }
        else
        {
            FromNodeId = fromNodeId;
            ToNodeId = toNodeId;
        }

        Weight = Math.Round(weight, 4);
    }

    /// <summary>
    /// Belirtilen düğümün bu kenara bağlı olup olmadığını kontrol eder.
    /// </summary>
    public bool Connects(string nodeId) => FromNodeId == nodeId || ToNodeId == nodeId;

    /// <summary>
    /// Kenara bağlı olan bir düğüm verildiğinde karşı uçtaki komşu düğüm kimliğini döner.
    /// </summary>
    public string GetOtherNode(string nodeId)
    {
        if (FromNodeId == nodeId) return ToNodeId;
        if (ToNodeId == nodeId) return FromNodeId;
        throw new ArgumentException($"Düğüm '{nodeId}' bu kenara ({FromNodeId} <-> {ToNodeId}) ait değildir.", nameof(nodeId));
    }

    public bool Equals(GraphEdge? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return FromNodeId == other.FromNodeId && ToNodeId == other.ToNodeId;
    }

    public override bool Equals(object? obj) => Equals(obj as GraphEdge);

    public override int GetHashCode() => HashCode.Combine(FromNodeId, ToNodeId);

    public override string ToString() => $"{FromNodeId} <-> {ToNodeId} ({Weight:F2} m)";
}
