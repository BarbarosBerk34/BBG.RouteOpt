using System.Diagnostics;
using BBG.RouteOpt.Application.Graph;
using BBG.RouteOpt.Domain.Enums;

namespace BBG.RouteOpt.Application.Routing;

/// <summary>
/// Baseline (InitialOrder), Nearest Neighbor (Alternatif B) ve Best Improvement 2-opt
/// algoritmalarının tamamen durumsuz (stateless) ve thread-safe Application katmanı implementasyonu.
/// </summary>
public sealed class RouteOptimizationService : IRouteOptimizationService
{
    private const double DistanceEqualityEpsilon = 1e-9;
    private const double CandidateTieEpsilon = 1e-12;

    private readonly IDistanceMatrixService _distanceMatrixService;
    private readonly IRoutePathEvaluator _routePathEvaluator;

    public RouteOptimizationService(
        IDistanceMatrixService distanceMatrixService,
        IRoutePathEvaluator routePathEvaluator)
    {
        _distanceMatrixService = distanceMatrixService ?? throw new ArgumentNullException(nameof(distanceMatrixService));
        _routePathEvaluator = routePathEvaluator ?? throw new ArgumentNullException(nameof(routePathEvaluator));
    }

    public RouteOptimizationResult EvaluateBaseline(
        WarehouseGraph graph,
        DistanceMatrix distanceMatrix,
        RouteOptimizationRequest request)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(distanceMatrix);
        ArgumentNullException.ThrowIfNull(request);

        var sw = Stopwatch.StartNew();
        var initialStops = ExtractCanonicalUniqueStops(request.Stops);

        if (initialStops.Count == 0)
        {
            sw.Stop();
            return RouteOptimizationResult.Infeasible(
                RoutingAlgorithmType.InitialOrder,
                request.OrderId,
                request.WarehouseId,
                initialStops,
                "Baseline rota değerlendirmesi için en az 1 adet toplama noktası gereklidir.",
                sw.Elapsed.TotalMilliseconds);
        }

        var evaluation = _routePathEvaluator.EvaluateRoute(distanceMatrix, initialStops);
        sw.Stop();

        if (!evaluation.IsFeasible)
        {
            return RouteOptimizationResult.Infeasible(
                RoutingAlgorithmType.InitialOrder,
                request.OrderId,
                request.WarehouseId,
                initialStops,
                evaluation.ErrorMessage ?? "Baseline rota erişilebilir değil.",
                sw.Elapsed.TotalMilliseconds);
        }

        return new RouteOptimizationResult(
            AlgorithmType: RoutingAlgorithmType.InitialOrder,
            OrderId: request.OrderId,
            WarehouseId: request.WarehouseId,
            IsFeasible: true,
            ErrorMessage: null,
            InitialStopOrder: initialStops,
            ResultStopOrder: initialStops,
            Evaluation: evaluation,
            TotalDistance: evaluation.TotalDistance,
            ExecutionTimeMs: sw.Elapsed.TotalMilliseconds,
            IterationCount: 0,
            EvaluatedCandidateCount: 1,
            ImprovementOverBaselinePercentage: CalculateImprovementPercentage(evaluation.TotalDistance, evaluation.TotalDistance),
            SelectionOrSearchTimeMs: 0.0,
            FinalEvaluationTimeMs: sw.Elapsed.TotalMilliseconds);
    }

    public RouteOptimizationResult RunNearestNeighbor(
        WarehouseGraph graph,
        DistanceMatrix distanceMatrix,
        RouteOptimizationRequest request,
        double? baselineDistance = null)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(distanceMatrix);
        ArgumentNullException.ThrowIfNull(request);

        var swTotal = Stopwatch.StartNew();
        var initialStops = ExtractCanonicalUniqueStops(request.Stops);

        if (initialStops.Count == 0)
        {
            swTotal.Stop();
            return RouteOptimizationResult.Infeasible(
                RoutingAlgorithmType.NearestNeighbor,
                request.OrderId,
                request.WarehouseId,
                initialStops,
                "Nearest Neighbor için en az 1 adet toplama noktası gereklidir.",
                swTotal.Elapsed.TotalMilliseconds);
        }

        // 1. Greedy Seçim Aşaması (Alternatif B: mevcut fiziksel yaklaşım düğümü u üzerinden)
        var swGreedy = Stopwatch.StartNew();
        int stopCount = initialStops.Count;
        var visited = new bool[stopCount];
        var selectedOrder = new List<Guid>(stopCount);
        var greedyApproaches = new List<string>(stopCount);

        var currentNodeId = distanceMatrix.DepotNodeId;
        int evaluatedCandidates = 0;

        for (int step = 0; step < stopCount; step++)
        {
            double bestDistance = double.PositiveInfinity;
            int bestStopIndex = -1;
            Guid bestLocationId = Guid.Empty;
            string? bestApproachNodeId = null;

            for (int idx = 0; idx < stopCount; idx++)
            {
                if (visited[idx])
                    continue;

                var candidateLocId = initialStops[idx];
                var approachNodes = distanceMatrix.GetApproachNodes(candidateLocId);

                for (int a = 0; a < approachNodes.Count; a++)
                {
                    var approachNodeId = approachNodes[a];
                    if (!distanceMatrix.ContainsNode(approachNodeId))
                        continue;

                    evaluatedCandidates++;
                    var dist = distanceMatrix.GetDistance(currentNodeId, approachNodeId);
                    if (double.IsPositiveInfinity(dist))
                        continue;

                    if (IsBetterNearestNeighborCandidate(
                        dist, idx, candidateLocId, approachNodeId,
                        bestDistance, bestStopIndex, bestLocationId, bestApproachNodeId))
                    {
                        bestDistance = dist;
                        bestStopIndex = idx;
                        bestLocationId = candidateLocId;
                        bestApproachNodeId = approachNodeId;
                    }
                }
            }

            if (bestStopIndex < 0 || bestApproachNodeId == null)
            {
                swGreedy.Stop();
                swTotal.Stop();
                return RouteOptimizationResult.Infeasible(
                    RoutingAlgorithmType.NearestNeighbor,
                    request.OrderId,
                    request.WarehouseId,
                    initialStops,
                    $"Nearest Neighbor adım {step + 1}: Mevcut '{currentNodeId}' düğümünden ziyaret edilmemiş erişilebilir bir toplama noktası bulunamadı.",
                    swTotal.Elapsed.TotalMilliseconds);
            }

            visited[bestStopIndex] = true;
            selectedOrder.Add(bestLocationId);
            greedyApproaches.Add(bestApproachNodeId);
            currentNodeId = bestApproachNodeId;
        }
        swGreedy.Stop();

        // 2. Nihai DP Değerlendirmesi (seçilen ziyaret sırası için kesin sürekli rota)
        var swEval = Stopwatch.StartNew();
        var evaluation = _routePathEvaluator.EvaluateRoute(distanceMatrix, selectedOrder);
        swEval.Stop();
        swTotal.Stop();

        if (!evaluation.IsFeasible)
        {
            return RouteOptimizationResult.Infeasible(
                RoutingAlgorithmType.NearestNeighbor,
                request.OrderId,
                request.WarehouseId,
                initialStops,
                evaluation.ErrorMessage ?? "Nearest Neighbor ziyaret sırası Depot dönüşü dahil erişilebilir değil.",
                swTotal.Elapsed.TotalMilliseconds);
        }

        var improvementPct = CalculateImprovementPercentage(baselineDistance, evaluation.TotalDistance);

        return new RouteOptimizationResult(
            AlgorithmType: RoutingAlgorithmType.NearestNeighbor,
            OrderId: request.OrderId,
            WarehouseId: request.WarehouseId,
            IsFeasible: true,
            ErrorMessage: null,
            InitialStopOrder: initialStops,
            ResultStopOrder: selectedOrder.AsReadOnly(),
            Evaluation: evaluation,
            TotalDistance: evaluation.TotalDistance,
            ExecutionTimeMs: swTotal.Elapsed.TotalMilliseconds,
            IterationCount: stopCount,
            EvaluatedCandidateCount: evaluatedCandidates,
            ImprovementOverBaselinePercentage: improvementPct,
            GreedySelectedApproachNodes: greedyApproaches.AsReadOnly(),
            SelectionOrSearchTimeMs: swGreedy.Elapsed.TotalMilliseconds,
            FinalEvaluationTimeMs: swEval.Elapsed.TotalMilliseconds);
    }

    public RouteOptimizationResult RunTwoOpt(
        WarehouseGraph graph,
        DistanceMatrix distanceMatrix,
        RouteOptimizationRequest request,
        TwoOptOptions? options = null,
        IReadOnlyList<Guid>? customInitialOrder = null,
        double? baselineDistance = null,
        double? initialNearestNeighborDistance = null)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(distanceMatrix);
        ArgumentNullException.ThrowIfNull(request);

        options ??= TwoOptOptions.Default;
        options.Validate();

        var swTotal = Stopwatch.StartNew();
        var canonicalInitialStops = ExtractCanonicalUniqueStops(request.Stops);

        if (canonicalInitialStops.Count == 0)
        {
            swTotal.Stop();
            return RouteOptimizationResult.Infeasible(
                RoutingAlgorithmType.NearestNeighbor2Opt,
                request.OrderId,
                request.WarehouseId,
                canonicalInitialStops,
                "2-opt optimizasyonu için en az 1 adet toplama noktası gereklidir.",
                swTotal.Elapsed.TotalMilliseconds,
                TwoOptTerminationReason.InfeasibleInitialRoute);
        }

        // Başlangıç sırası verilmemişse Nearest Neighbor ile üret
        IReadOnlyList<Guid> startOrder;
        double? resolvedNnDistance = initialNearestNeighborDistance;

        if (customInitialOrder != null)
        {
            startOrder = DeduplicatePreservingOrder(customInitialOrder);
        }
        else
        {
            var nnResult = RunNearestNeighbor(graph, distanceMatrix, request, baselineDistance);
            if (!nnResult.IsFeasible)
            {
                swTotal.Stop();
                return RouteOptimizationResult.Infeasible(
                    RoutingAlgorithmType.NearestNeighbor2Opt,
                    request.OrderId,
                    request.WarehouseId,
                    canonicalInitialStops,
                    nnResult.ErrorMessage ?? "2-opt için geçerli bir Nearest Neighbor başlangıç rotası üretilemedi.",
                    swTotal.Elapsed.TotalMilliseconds,
                    TwoOptTerminationReason.InfeasibleInitialRoute);
            }

            startOrder = nnResult.ResultStopOrder;
            resolvedNnDistance = nnResult.TotalDistance;
        }

        int k = startOrder.Count;
        var currentOrder = startOrder.ToArray();

        // Başlangıç maliyetini DP EvaluateCostOnly ile doğrula
        var (initialFeasible, currentCost) = _routePathEvaluator.EvaluateCostOnly(distanceMatrix, currentOrder);
        if (!initialFeasible || double.IsPositiveInfinity(currentCost))
        {
            swTotal.Stop();
            return RouteOptimizationResult.Infeasible(
                RoutingAlgorithmType.NearestNeighbor2Opt,
                request.OrderId,
                request.WarehouseId,
                canonicalInitialStops,
                "2-opt başlangıç ziyaret sırası erişilebilir değil.",
                swTotal.Elapsed.TotalMilliseconds,
                TwoOptTerminationReason.InfeasibleInitialRoute);
        }

        resolvedNnDistance ??= currentCost;

        // 2'den az durak varsa 2-opt segment ters çevirme uygulanamaz
        if (k < 2)
        {
            var swEvalShort = Stopwatch.StartNew();
            var shortEval = _routePathEvaluator.EvaluateRoute(distanceMatrix, currentOrder);
            swEvalShort.Stop();
            swTotal.Stop();

            return new RouteOptimizationResult(
                AlgorithmType: RoutingAlgorithmType.NearestNeighbor2Opt,
                OrderId: request.OrderId,
                WarehouseId: request.WarehouseId,
                IsFeasible: shortEval.IsFeasible,
                ErrorMessage: shortEval.ErrorMessage,
                InitialStopOrder: canonicalInitialStops,
                ResultStopOrder: currentOrder,
                Evaluation: shortEval,
                TotalDistance: shortEval.TotalDistance,
                ExecutionTimeMs: swTotal.Elapsed.TotalMilliseconds,
                IterationCount: 0,
                EvaluatedCandidateCount: 0,
                ImprovementOverBaselinePercentage: CalculateImprovementPercentage(baselineDistance, shortEval.TotalDistance),
                InitialNearestNeighborDistance: resolvedNnDistance,
                AdditionalImprovementOverNearestNeighborPercentage: CalculateImprovementPercentage(resolvedNnDistance, shortEval.TotalDistance),
                TerminationReason: TwoOptTerminationReason.InsufficientStops,
                AcceptedImprovementCount: 0,
                CompletedScanCount: 0,
                SelectionOrSearchTimeMs: 0.0,
                FinalEvaluationTimeMs: swEvalShort.Elapsed.TotalMilliseconds);
        }

        // Best Improvement 2-opt Yerel Arama Döngüsü
        var swSearch = Stopwatch.StartNew();
        var candidateBuffer = new Guid[k];
        int acceptedImprovements = 0;
        int completedScans = 0;
        int evaluatedCandidates = 0;
        var terminationReason = TwoOptTerminationReason.NoImprovementFound;

        if (options.MaxIterations == 0)
        {
            terminationReason = TwoOptTerminationReason.MaxIterationsReached;
        }
        else
        {
            while (acceptedImprovements < options.MaxIterations)
            {
                completedScans++;
                double qualificationThreshold = currentCost - options.ImprovementEpsilon;
                double bestCandidateCost = double.PositiveInfinity;
                int bestI = -1;
                int bestJ = -1;

                for (int i = 0; i < k - 1; i++)
                {
                    for (int j = i + 1; j < k; j++)
                    {
                        BuildReversedCandidate(currentOrder, candidateBuffer, i, j);
                        evaluatedCandidates++;

                        var (candFeasible, candCost) = _routePathEvaluator.EvaluateCostOnly(distanceMatrix, candidateBuffer);
                        if (!candFeasible || double.IsPositiveInfinity(candCost))
                            continue;

                        // Yalnızca mevcut maliyetten ImprovementEpsilon kadar daha iyi olan adaylar uygundur
                        if (candCost >= qualificationThreshold)
                            continue;

                        // Uygun adaylar arasından gerçek minimum seçilir; eşitlikte en küçük (i, j) korunur
                        if (bestI < 0 || candCost < bestCandidateCost - CandidateTieEpsilon)
                        {
                            bestCandidateCost = candCost;
                            bestI = i;
                            bestJ = j;
                        }
                    }
                }

                if (bestI < 0)
                {
                    terminationReason = TwoOptTerminationReason.NoImprovementFound;
                    break;
                }

                ReverseInPlace(currentOrder, bestI, bestJ);
                currentCost = bestCandidateCost;
                acceptedImprovements++;

                if (acceptedImprovements >= options.MaxIterations)
                {
                    terminationReason = TwoOptTerminationReason.MaxIterationsReached;
                    break;
                }
            }
        }
        swSearch.Stop();

        // Nihai ziyaret sırası için gerçek yürüyüş yolunu EvaluateRoute ile üret
        var swFinalEval = Stopwatch.StartNew();
        var finalEvaluation = _routePathEvaluator.EvaluateRoute(distanceMatrix, currentOrder);
        swFinalEval.Stop();
        swTotal.Stop();

        if (!finalEvaluation.IsFeasible)
        {
            return RouteOptimizationResult.Infeasible(
                RoutingAlgorithmType.NearestNeighbor2Opt,
                request.OrderId,
                request.WarehouseId,
                canonicalInitialStops,
                finalEvaluation.ErrorMessage ?? "2-opt nihai rotası oluşturulamadı.",
                swTotal.Elapsed.TotalMilliseconds,
                TwoOptTerminationReason.InfeasibleInitialRoute);
        }

        return new RouteOptimizationResult(
            AlgorithmType: RoutingAlgorithmType.NearestNeighbor2Opt,
            OrderId: request.OrderId,
            WarehouseId: request.WarehouseId,
            IsFeasible: true,
            ErrorMessage: null,
            InitialStopOrder: canonicalInitialStops,
            ResultStopOrder: currentOrder,
            Evaluation: finalEvaluation,
            TotalDistance: finalEvaluation.TotalDistance,
            ExecutionTimeMs: swTotal.Elapsed.TotalMilliseconds,
            IterationCount: acceptedImprovements,
            EvaluatedCandidateCount: evaluatedCandidates,
            ImprovementOverBaselinePercentage: CalculateImprovementPercentage(baselineDistance, finalEvaluation.TotalDistance),
            InitialNearestNeighborDistance: resolvedNnDistance,
            AdditionalImprovementOverNearestNeighborPercentage: CalculateImprovementPercentage(resolvedNnDistance, finalEvaluation.TotalDistance),
            TerminationReason: terminationReason,
            AcceptedImprovementCount: acceptedImprovements,
            CompletedScanCount: completedScans,
            SelectionOrSearchTimeMs: swSearch.Elapsed.TotalMilliseconds,
            FinalEvaluationTimeMs: swFinalEval.Elapsed.TotalMilliseconds);
    }

    public OrderOptimizationComparisonResult CompareAll(
        WarehouseGraph graph,
        RouteOptimizationRequest request,
        TwoOptOptions? twoOptOptions = null)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(request);

        var swTotal = Stopwatch.StartNew();
        var uniqueStops = ExtractCanonicalUniqueStops(request.Stops);

        // Mesafe matrisini çalışma başına YALNIZCA 1 KEZ oluştur
        var swMatrix = Stopwatch.StartNew();
        var matrix = _distanceMatrixService.BuildForPickingLocations(graph, uniqueStops);
        swMatrix.Stop();

        var baseline = EvaluateBaseline(graph, matrix, request);
        double? baselineDist = baseline.IsFeasible ? baseline.TotalDistance : null;

        var nn = RunNearestNeighbor(graph, matrix, request, baselineDist);

        // 2-opt, NN sonucunu başlangıç olarak doğrudan kullanır (NN tekrar çalıştırılmaz)
        RouteOptimizationResult twoOpt;
        if (nn.IsFeasible)
        {
            twoOpt = RunTwoOpt(
                graph,
                matrix,
                request,
                twoOptOptions,
                customInitialOrder: nn.ResultStopOrder,
                baselineDistance: baselineDist,
                initialNearestNeighborDistance: nn.TotalDistance);
        }
        else
        {
            twoOpt = RouteOptimizationResult.Infeasible(
                RoutingAlgorithmType.NearestNeighbor2Opt,
                request.OrderId,
                request.WarehouseId,
                uniqueStops,
                nn.ErrorMessage ?? "Nearest Neighbor başlangıç rotası geçersiz olduğu için 2-opt çalıştırılamadı.",
                0.0,
                TwoOptTerminationReason.InfeasibleInitialRoute);
        }

        // Geçerli sonuçlar arasından en iyi algoritmayı deterministik olarak seç (eşitlikte enum sırası)
        RoutingAlgorithmType? bestAlgorithm = null;
        double? bestDistance = null;

        var candidates = new[] { baseline, nn, twoOpt };
        foreach (var res in candidates)
        {
            if (!res.IsFeasible || double.IsPositiveInfinity(res.TotalDistance))
                continue;

            if (!bestDistance.HasValue || res.TotalDistance < bestDistance.Value - DistanceEqualityEpsilon)
            {
                bestDistance = res.TotalDistance;
                bestAlgorithm = res.AlgorithmType;
            }
        }

        swTotal.Stop();

        return new OrderOptimizationComparisonResult(
            OrderId: request.OrderId,
            WarehouseId: request.WarehouseId,
            UniqueStopCount: uniqueStops.Count,
            DistanceMatrixSize: matrix.Size,
            DijkstraExecutionCount: matrix.DijkstraExecutionCount,
            MatrixBuildTimeMs: swMatrix.Elapsed.TotalMilliseconds,
            Baseline: baseline,
            NearestNeighbor: nn,
            NearestNeighbor2Opt: twoOpt,
            BestAlgorithm: bestAlgorithm,
            BestDistance: bestDistance,
            TotalCompareTimeMs: swTotal.Elapsed.TotalMilliseconds);
    }

    private static IReadOnlyList<Guid> ExtractCanonicalUniqueStops(IReadOnlyList<OrderStopInput> stops)
    {
        if (stops == null || stops.Count == 0)
            return Array.Empty<Guid>();

        // Eşit InitialSequence değerlerinde deterministik sıralama: PickingLocationId + giriş sırası
        var ordered = stops
            .Select((s, idx) => (s.PickingLocationId, s.InitialSequence, OriginalIndex: idx))
            .OrderBy(x => x.InitialSequence)
            .ThenBy(x => x.PickingLocationId)
            .ThenBy(x => x.OriginalIndex);

        var seen = new HashSet<Guid>();
        var result = new List<Guid>(stops.Count);

        foreach (var item in ordered)
        {
            if (seen.Add(item.PickingLocationId))
            {
                result.Add(item.PickingLocationId);
            }
        }

        return result.AsReadOnly();
    }

    private static IReadOnlyList<Guid> DeduplicatePreservingOrder(IReadOnlyList<Guid> ids)
    {
        var seen = new HashSet<Guid>();
        var result = new List<Guid>(ids.Count);
        foreach (var id in ids)
        {
            if (seen.Add(id))
                result.Add(id);
        }
        return result.AsReadOnly();
    }

    private static bool IsBetterNearestNeighborCandidate(
        double candDist, int candIdx, Guid candLocId, string candApproachId,
        double bestDist, int bestIdx, Guid bestLocId, string? bestApproachId)
    {
        if (bestIdx < 0 || bestApproachId == null)
            return true;

        if (candDist < bestDist - DistanceEqualityEpsilon)
            return true;

        if (Math.Abs(candDist - bestDist) <= DistanceEqualityEpsilon)
        {
            // 1. İlk görülme sırası / InitialSequence
            if (candIdx != bestIdx)
                return candIdx < bestIdx;

            // 2. PickingLocationId
            int locCmp = candLocId.CompareTo(bestLocId);
            if (locCmp != 0)
                return locCmp < 0;

            // 3. Yaklaşım düğümü ID'si (ordinal)
            return string.CompareOrdinal(candApproachId, bestApproachId) < 0;
        }

        return false;
    }

    private static void BuildReversedCandidate(Guid[] source, Guid[] destination, int i, int j)
    {
        Array.Copy(source, destination, source.Length);
        ReverseInPlace(destination, i, j);
    }

    private static void ReverseInPlace(Guid[] array, int i, int j)
    {
        int left = i;
        int right = j;
        while (left < right)
        {
            (array[left], array[right]) = (array[right], array[left]);
            left++;
            right--;
        }
    }

    private static double? CalculateImprovementPercentage(double? referenceDistance, double candidateDistance)
    {
        if (!referenceDistance.HasValue
            || double.IsPositiveInfinity(referenceDistance.Value)
            || double.IsNaN(referenceDistance.Value)
            || referenceDistance.Value <= 0.0
            || double.IsPositiveInfinity(candidateDistance)
            || double.IsNaN(candidateDistance))
        {
            return null;
        }

        return Math.Round(((referenceDistance.Value - candidateDistance) / referenceDistance.Value) * 100.0, 2);
    }
}
