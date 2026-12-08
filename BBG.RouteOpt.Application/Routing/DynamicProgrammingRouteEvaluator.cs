namespace BBG.RouteOpt.Application.Routing;

/// <summary>
/// Çoklu raf yaklaşım noktası problemini sabit ziyaret sırası için katmanlı
/// Dynamic Programming (F_i(b) = min_{a ∈ A_{i-1}} [F_{i-1}(a) + d(a, b)]) ile çözen
/// ve ardışık rota parçaları arasında fiziksel düğüm sürekliliğini garanti eden değerlendirici.
/// </summary>
public sealed class DynamicProgrammingRouteEvaluator : IRoutePathEvaluator
{
    private const double Epsilon = 1e-9;

    public RouteEvaluationResult EvaluateRoute(
        DistanceMatrix distanceMatrix,
        IReadOnlyList<Guid> orderedPickingLocationIds)
    {
        ArgumentNullException.ThrowIfNull(distanceMatrix);
        ArgumentNullException.ThrowIfNull(orderedPickingLocationIds);

        var depotNodeId = distanceMatrix.DepotNodeId;
        var uniqueStops = DeduplicatePreservingOrder(orderedPickingLocationIds);

        if (uniqueStops.Count == 0)
            return RouteEvaluationResult.Infeasible(depotNodeId, "Değerlendirilecek en az 1 adet toplama noktası gereklidir.");

        var dpResult = SolveLayeredDp(distanceMatrix, uniqueStops);
        if (!dpResult.IsFeasible)
            return RouteEvaluationResult.Infeasible(depotNodeId, dpResult.ErrorMessage ?? "Geçerli ve sürekli bir yaklaşım kombinasyonu bulunamadı.");

        // Optimum yaklaşım dizisi: [Depot, a_1*, a_2*, ..., a_k*, Depot]
        var selectedApproaches = dpResult.SelectedApproachNodes!;
        var evaluatedStops = new List<EvaluatedRouteStop>(uniqueStops.Count);
        var legs = new List<RouteLeg>(uniqueStops.Count + 1);
        var walkedNodeIds = new List<string> { depotNodeId };
        var walkedSteps = new List<PathStep>();

        var currentNode = depotNodeId;
        var currentLabel = "Depot";
        double cumulativeDistance = 0.0;

        for (int i = 0; i < uniqueStops.Count; i++)
        {
            var locationId = uniqueStops[i];
            var targetApproach = selectedApproaches[i];
            var targetLabel = locationId.ToString();

            var legPath = distanceMatrix.GetPath(currentNode, targetApproach);
            if (!legPath.IsReachable)
                return RouteEvaluationResult.Infeasible(depotNodeId, $"'{currentNode}' düğümünden '{targetApproach}' yaklaşım düğümüne erişilemedi.");

            legs.Add(new RouteLeg(i, currentLabel, targetLabel, legPath));
            AppendLegToWalk(legPath, walkedNodeIds, walkedSteps);

            cumulativeDistance += legPath.TotalDistance;
            evaluatedStops.Add(new EvaluatedRouteStop(
                VisitOrder: i + 1,
                PickingLocationId: locationId,
                SelectedApproachNodeId: targetApproach,
                CumulativeDistance: Math.Round(cumulativeDistance, 4)));

            // Bir sonraki rota parçası mutlaka bu durağa ulaşılan aynı yaklaşım düğümünden başlar
            currentNode = targetApproach;
            currentLabel = targetLabel;
        }

        // Son duraktan Depot'a dönüş parçası
        var returnLegPath = distanceMatrix.GetPath(currentNode, depotNodeId);
        if (!returnLegPath.IsReachable)
            return RouteEvaluationResult.Infeasible(depotNodeId, $"Son yaklaşım düğümü '{currentNode}' üzerinden Depot'a dönüş yolu bulunamadı.");

        legs.Add(new RouteLeg(uniqueStops.Count, currentLabel, "Depot", returnLegPath));
        AppendLegToWalk(returnLegPath, walkedNodeIds, walkedSteps);
        cumulativeDistance += returnLegPath.TotalDistance;

        return new RouteEvaluationResult(
            IsFeasible: true,
            ErrorMessage: null,
            DepotNodeId: depotNodeId,
            TotalDistance: Math.Round(cumulativeDistance, 4),
            Stops: evaluatedStops.AsReadOnly(),
            Legs: legs.AsReadOnly(),
            WalkedNodeIds: walkedNodeIds.AsReadOnly(),
            WalkedSteps: walkedSteps.AsReadOnly());
    }

    public (bool IsFeasible, double TotalDistance) EvaluateCostOnly(
        DistanceMatrix distanceMatrix,
        IReadOnlyList<Guid> orderedPickingLocationIds)
    {
        ArgumentNullException.ThrowIfNull(distanceMatrix);
        ArgumentNullException.ThrowIfNull(orderedPickingLocationIds);

        var uniqueStops = DeduplicatePreservingOrder(orderedPickingLocationIds);
        if (uniqueStops.Count == 0)
            return (false, double.PositiveInfinity);

        var dpResult = SolveLayeredDp(distanceMatrix, uniqueStops);
        return dpResult.IsFeasible
            ? (true, Math.Round(dpResult.TotalDistance, 4))
            : (false, double.PositiveInfinity);
    }

    private static (bool IsFeasible, double TotalDistance, string[]? SelectedApproachNodes, string? ErrorMessage)
        SolveLayeredDp(DistanceMatrix distanceMatrix, List<Guid> uniqueStops)
    {
        var depotNodeId = distanceMatrix.DepotNodeId;
        int stopCount = uniqueStops.Count;

        // Her katman i (0..stopCount-1) için yaklaşım adaylarını topla (deterministik sıralı)
        var layers = new IReadOnlyList<string>[stopCount];
        for (int i = 0; i < stopCount; i++)
        {
            var candidates = distanceMatrix.GetApproachNodes(uniqueStops[i])
                .Where(distanceMatrix.ContainsNode)
                .Distinct(StringComparer.Ordinal)
                .OrderBy(n => n, StringComparer.Ordinal)
                .ToList();

            if (candidates.Count == 0)
            {
                return (false, double.PositiveInfinity, null,
                    $"Toplama noktası '{uniqueStops[i]}' için mesafe matrisinde geçerli yaklaşım düğümü bulunmamaktadır.");
            }

            layers[i] = candidates;
        }

        // DP tabloları: dpCost[i][bIndex] = F_{i+1}(b), parentIndex[i][bIndex] = önceki katmandaki optimum a indeksi
        var dpCost = new double[stopCount][];
        var parentIndex = new int[stopCount][];

        // Katman 1 (i = 0): Depot -> A_1
        dpCost[0] = new double[layers[0].Count];
        parentIndex[0] = new int[layers[0].Count];
        bool anyReachableInFirstLayer = false;

        for (int bIdx = 0; bIdx < layers[0].Count; bIdx++)
        {
            var bNode = layers[0][bIdx];
            var dist = distanceMatrix.GetDistance(depotNodeId, bNode);
            dpCost[0][bIdx] = dist;
            parentIndex[0][bIdx] = 0;

            if (!double.IsPositiveInfinity(dist))
                anyReachableInFirstLayer = true;
        }

        if (!anyReachableInFirstLayer)
        {
            return (false, double.PositiveInfinity, null,
                $"Depot '{depotNodeId}' düğümünden ilk toplama noktasına ('{uniqueStops[0]}') erişilebilir bir yaklaşım yolu bulunamadı.");
        }

        // Ara katmanlar (i = 1 .. stopCount - 1): F_i(b) = min_{a ∈ A_{i-1}} [F_{i-1}(a) + d(a, b)]
        for (int i = 1; i < stopCount; i++)
        {
            var prevLayer = layers[i - 1];
            var currLayer = layers[i];

            dpCost[i] = new double[currLayer.Count];
            parentIndex[i] = new int[currLayer.Count];
            bool anyReachableInLayer = false;

            for (int bIdx = 0; bIdx < currLayer.Count; bIdx++)
            {
                var bNode = currLayer[bIdx];
                double bestCost = double.PositiveInfinity;
                int bestPrevIdx = -1;

                for (int aIdx = 0; aIdx < prevLayer.Count; aIdx++)
                {
                    var prevCost = dpCost[i - 1][aIdx];
                    if (double.IsPositiveInfinity(prevCost))
                        continue;

                    var edgeCost = distanceMatrix.GetDistance(prevLayer[aIdx], bNode);
                    if (double.IsPositiveInfinity(edgeCost))
                        continue;

                    var candidateCost = prevCost + edgeCost;

                    if (candidateCost < bestCost - Epsilon)
                    {
                        bestCost = candidateCost;
                        bestPrevIdx = aIdx;
                    }
                    else if (Math.Abs(candidateCost - bestCost) <= Epsilon && bestPrevIdx >= 0)
                    {
                        // Eşit maliyetli geçişlerde deterministik leksikografik seçim
                        if (string.CompareOrdinal(prevLayer[aIdx], prevLayer[bestPrevIdx]) < 0)
                        {
                            bestPrevIdx = aIdx;
                        }
                    }
                }

                dpCost[i][bIdx] = bestCost;
                parentIndex[i][bIdx] = bestPrevIdx;

                if (!double.IsPositiveInfinity(bestCost))
                    anyReachableInLayer = true;
            }

            if (!anyReachableInLayer)
            {
                return (false, double.PositiveInfinity, null,
                    $"'{uniqueStops[i - 1]}' durağından '{uniqueStops[i]}' durağına erişilebilir bir yaklaşım geçişi bulunamadı.");
            }
        }

        // Son katman -> Depot dönüşü: min_{a ∈ A_k} [F_k(a) + d(a, Depot)]
        var lastLayer = layers[stopCount - 1];
        double bestTotalCost = double.PositiveInfinity;
        int bestLastIdx = -1;

        for (int aIdx = 0; aIdx < lastLayer.Count; aIdx++)
        {
            var lastCost = dpCost[stopCount - 1][aIdx];
            if (double.IsPositiveInfinity(lastCost))
                continue;

            var returnCost = distanceMatrix.GetDistance(lastLayer[aIdx], depotNodeId);
            if (double.IsPositiveInfinity(returnCost))
                continue;

            var totalCandidate = lastCost + returnCost;

            if (totalCandidate < bestTotalCost - Epsilon)
            {
                bestTotalCost = totalCandidate;
                bestLastIdx = aIdx;
            }
            else if (Math.Abs(totalCandidate - bestTotalCost) <= Epsilon && bestLastIdx >= 0)
            {
                if (string.CompareOrdinal(lastLayer[aIdx], lastLayer[bestLastIdx]) < 0)
                {
                    bestLastIdx = aIdx;
                }
            }
        }

        if (bestLastIdx < 0 || double.IsPositiveInfinity(bestTotalCost))
        {
            return (false, double.PositiveInfinity, null,
                $"Son toplama noktasından ('{uniqueStops[stopCount - 1]}') Depot '{depotNodeId}' düğümüne dönüş yolu bulunamadı.");
        }

        // Geriye izleme (Backtracking): optimum yaklaşım düğümlerini çıkar
        var selected = new string[stopCount];
        int traceIdx = bestLastIdx;
        for (int i = stopCount - 1; i >= 0; i--)
        {
            selected[i] = layers[i][traceIdx];
            traceIdx = parentIndex[i][traceIdx];
        }

        return (true, bestTotalCost, selected, null);
    }

    private static List<Guid> DeduplicatePreservingOrder(IReadOnlyList<Guid> pickingLocationIds)
    {
        var seen = new HashSet<Guid>();
        var result = new List<Guid>(pickingLocationIds.Count);

        foreach (var id in pickingLocationIds)
        {
            if (seen.Add(id))
            {
                result.Add(id);
            }
        }

        return result;
    }

    private static void AppendLegToWalk(
        ShortestPathResult legPath,
        List<string> walkedNodeIds,
        List<PathStep> walkedSteps)
    {
        for (int i = 1; i < legPath.NodeIds.Count; i++)
        {
            walkedNodeIds.Add(legPath.NodeIds[i]);
        }

        for (int i = 0; i < legPath.Steps.Count; i++)
        {
            walkedSteps.Add(legPath.Steps[i]);
        }
    }
}
