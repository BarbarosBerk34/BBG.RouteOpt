namespace BBG.RouteOpt.Application.Routing;

/// <summary>
/// Verilen bir toplama noktası ziyaret sırası için yaklaşım düğümü seviyesinde
/// katmanlı Dynamic Programming ile fiziksel olarak sürekli en kısa rotayı değerlendiren servis sözleşmesi.
/// </summary>
public interface IRoutePathEvaluator
{
    /// <summary>
    /// Verilen toplama noktası sırası için Depot'tan başlayıp Depot'ta biten,
    /// fiziksel olarak sürekli minimum maliyetli yaklaşım düğümlerini ve gerçek yürüyüş yolunu hesaplar.
    /// Aynı toplama noktası tekrar ediyorsa ilk görülme sırası korunarak tekilleştirilir.
    /// </summary>
    RouteEvaluationResult EvaluateRoute(
        DistanceMatrix distanceMatrix,
        IReadOnlyList<Guid> orderedPickingLocationIds);

    /// <summary>
    /// Yalnızca minimum toplam rota maliyetini (ve erişilebilirlik durumunu) hesaplar;
    /// yol rekonstrüksiyonu yapmadığı için ileri aşama arama algoritmaları (ör. 2-opt) tarafından hızlı değerlendirme için kullanılabilir.
    /// </summary>
    (bool IsFeasible, double TotalDistance) EvaluateCostOnly(
        DistanceMatrix distanceMatrix,
        IReadOnlyList<Guid> orderedPickingLocationIds);
}
