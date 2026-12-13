using System.Collections.Concurrent;
using System.Data;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using BBG.RouteOpt.Application.Common;
using BBG.RouteOpt.Application.Graph;
using BBG.RouteOpt.Application.Optimizations;
using BBG.RouteOpt.Application.Routing;
using BBG.RouteOpt.Domain.Entities;
using BBG.RouteOpt.Domain.Enums;
using BBG.RouteOpt.Persistence.Context;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BBG.RouteOpt.Persistence.Services;

/// <summary>
/// Sipariş rota optimizasyonunu mevcut Application algoritma servisleriyle orkestre eden,
/// sp_getapplock + atomik transaction ile kaydeden ve dondurulmuş snapshot üzerinden geçmiş sorgulayan servis.
/// </summary>
public sealed class OptimizationPersistenceService : IOptimizationPersistenceService
{
    private const string CurrentAlgorithmVersion = "Task06-v1.0";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    // Tek süreçli hızlı double-submit koruması (çoklu instance'ta DB ParametersJson + sp_getapplock ile desteklenir)
    private static readonly ConcurrentDictionary<string, (Guid RunId, Guid OrderId, Guid? UserId, DateTime ExpiresAtUtc)> RecentIdempotencyCache = new();

    private readonly RouteOptDbContext _dbContext;
    private readonly IWarehouseGraphBuilder _graphBuilder;
    private readonly IRouteOptimizationService _optimizationService;
    private readonly ILogger<OptimizationPersistenceService> _logger;

    public OptimizationPersistenceService(
        RouteOptDbContext dbContext,
        IWarehouseGraphBuilder graphBuilder,
        IRouteOptimizationService optimizationService,
        ILogger<OptimizationPersistenceService> logger)
    {
        _dbContext = dbContext;
        _graphBuilder = graphBuilder;
        _optimizationService = optimizationService;
        _logger = logger;
    }

    public async Task<ServiceResult<Guid>> ExecuteAndSaveAsync(
        ExecuteOptimizationRequestDto request,
        Guid? executedByUserId,
        string? executedByUserName,
        CancellationToken cancellationToken = default)
    {
        if (request == null || request.OrderId == Guid.Empty)
            return ServiceResult<Guid>.Failure("Geçerli bir sipariş seçilmelidir.");

        var normalizedKey = string.IsNullOrWhiteSpace(request.IdempotencyKey)
            ? null
            : request.IdempotencyKey.Trim();

        // 1. Hızlı süreç içi idempotency kontrolü (sipariş ve kullanıcı bağlamı doğrulamalı)
        if (normalizedKey != null && RecentIdempotencyCache.TryGetValue(normalizedKey, out var cached))
        {
            if (cached.ExpiresAtUtc > DateTime.UtcNow)
            {
                if (cached.OrderId == request.OrderId && cached.UserId == executedByUserId)
                {
                    _logger.LogInformation("Tekrarlanan optimizasyon isteği yakalandı (In-Memory Idempotency): {Key} -> {RunId}", normalizedKey, cached.RunId);
                    return ServiceResult<Guid>.Success(cached.RunId);
                }

                return ServiceResult<Guid>.Failure("Bu istek anahtarı (IdempotencyKey) farklı bir sipariş veya kullanıcı bağlamında zaten kullanılmıştır.");
            }

            RecentIdempotencyCache.TryRemove(normalizedKey, out _);
        }

        // 2. Siparişi ve ilişkili kalemleri salt-okunur yükle
        var order = await _dbContext.Orders
            .AsNoTracking()
            .Include(o => o.OrderLines)
                .ThenInclude(ol => ol.Product)
            .Include(o => o.OrderLines)
                .ThenInclude(ol => ol.PickingLocation)
                    .ThenInclude(pl => pl.WarehouseCell)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order == null)
            return ServiceResult<Guid>.Failure("Optimizasyon çalıştırılacak sipariş bulunamadı.");

        if (request.WarehouseId != Guid.Empty && order.WarehouseId != request.WarehouseId)
            return ServiceResult<Guid>.Failure("Seçilen sipariş belirtilen depoya ait değildir.");

        // K1-A: Yalnızca Ready durumundaki siparişler optimize edilebilir
        if (order.Status != OrderStatus.Ready)
            return ServiceResult<Guid>.Failure($"Yalnızca 'Hazır' (Ready) durumundaki siparişler optimize edilebilir. Mevcut durum: {order.Status}.");

        if (order.OrderLines == null || order.OrderLines.Count == 0)
            return ServiceResult<Guid>.Failure("Sipariş en az 1 geçerli ürün kalemi içermelidir.");

        var initialRowVersion = order.RowVersion;
        var initialRowVersionBase64 = initialRowVersion != null ? Convert.ToBase64String(initialRowVersion) : string.Empty;

        // 3. Depoyu, hücreleri ve toplama noktalarını yükle
        var warehouse = await _dbContext.Warehouses
            .AsNoTracking()
            .Include(w => w.Cells)
            .Include(w => w.PickingLocations)
                .ThenInclude(pl => pl.WarehouseCell)
            .FirstOrDefaultAsync(w => w.Id == order.WarehouseId, cancellationToken);

        if (warehouse == null)
            return ServiceResult<Guid>.Failure("Siparişin bağlı olduğu depo bulunamadı.");

        // 4. Sipariş kalemlerindeki toplama noktalarının depo ve aktiflik doğrulaması
        foreach (var line in order.OrderLines)
        {
            var loc = line.PickingLocation;
            if (loc == null || loc.WarehouseId != warehouse.Id)
                return ServiceResult<Guid>.Failure($"Sipariş kalemindeki toplama noktası bu depoya ait değildir (Ürün: {line.Product?.Sku ?? line.ProductId.ToString()}).");

            if (!loc.IsActive)
                return ServiceResult<Guid>.Failure($"'{loc.LocationCode}' toplama noktası pasif durumdadır. Pasif lokasyon içeren sipariş optimize edilemez.");
        }

        // 5. Depo grafını oluştur ve doğrula (süre ölçülür)
        var swGraph = Stopwatch.StartNew();
        var graphBuildResult = _graphBuilder.Build(
            warehouse.Id,
            warehouse.RowCount,
            warehouse.ColumnCount,
            warehouse.Width,
            warehouse.Length,
            warehouse.Cells,
            warehouse.PickingLocations);
        swGraph.Stop();

        if (!graphBuildResult.Validation.IsValid)
        {
            var errSummary = string.Join(" ", graphBuildResult.Validation.Errors);
            return ServiceResult<Guid>.Failure($"Depo graf topolojisi geçersiz olduğu için optimizasyon başlatılamadı: {errSummary}");
        }

        var graph = graphBuildResult.Graph;
        var layoutSignatureAtCalc = ComputeFullWarehouseSignature(warehouse);

        // Siparişteki tüm toplama noktalarının graf üzerinde yaklaşım düğümü olduğunu doğrula
        var orderedLines = order.OrderLines
            .OrderBy(l => l.InitialSequence)
            .ThenBy(l => l.PickingLocationId)
            .ToList();
        var orderLinesSignatureAtCalc = ComputeOrderLinesSignature(orderedLines);

        foreach (var locId in orderedLines.Select(l => l.PickingLocationId).Distinct())
        {
            var approaches = graph.GetPickingLocationNeighbors(locId);
            if (approaches.Count == 0)
            {
                var locCode = orderedLines.First(l => l.PickingLocationId == locId).PickingLocation?.LocationCode ?? locId.ToString();
                return ServiceResult<Guid>.Failure($"'{locCode}' toplama noktasına ait erişilebilir koridor yaklaşım düğümü bulunamadı.");
            }
        }

        // 6. Mevcut Task 06 IRouteOptimizationService.CompareAll ile 3 algoritmayı tek mesafe matrisinde çalıştır
        var twoOptOptions = TwoOptOptions.Default;
        var optRequest = new RouteOptimizationRequest(
            order.Id,
            warehouse.Id,
            orderedLines.Select(l => new OrderStopInput(l.PickingLocationId, l.InitialSequence)).ToList());

        var comparison = _optimizationService.CompareAll(graph, optRequest, twoOptOptions);

        // K2-B: Başarısız optimizasyon çalışmaları veritabanına kaydedilmez
        if (!comparison.Baseline.IsFeasible || !comparison.NearestNeighbor.IsFeasible || !comparison.NearestNeighbor2Opt.IsFeasible)
        {
            var failureReason = comparison.Baseline.ErrorMessage
                ?? comparison.NearestNeighbor.ErrorMessage
                ?? comparison.NearestNeighbor2Opt.ErrorMessage
                ?? "Algoritmalar geçerli ve sürekli bir rota üretemedi.";
            return ServiceResult<Guid>.Failure($"Optimizasyon başarısız oldu (kayıt oluşturulmadı): {failureReason}");
        }

        // 7. Snapshot JSON nesnelerini hazırla (OrderLineId bağımsız!)
        var cellWidth = warehouse.ColumnCount > 0 ? Math.Round(warehouse.Width / warehouse.ColumnCount, 4) : 1.0;
        var cellHeight = warehouse.RowCount > 0 ? Math.Round(warehouse.Length / warehouse.RowCount, 4) : 1.0;

        var inputSnapshot = BuildInputSnapshot(order, initialRowVersionBase64, warehouse, graph, orderedLines, cellWidth, cellHeight);
        var parametersSnapshot = new OptimizationParametersSnapshot
        {
            AlgorithmVersion = CurrentAlgorithmVersion,
            ImprovementEpsilon = twoOptOptions.ImprovementEpsilon,
            MaxIterations = twoOptOptions.MaxIterations,
            GraphBuildTimeMs = Math.Round(swGraph.Elapsed.TotalMilliseconds, 4),
            MatrixBuildTimeMs = Math.Round(comparison.MatrixBuildTimeMs, 4),
            MatrixSize = comparison.DistanceMatrixSize,
            DijkstraExecutionCount = comparison.DijkstraExecutionCount,
            UniqueStopCount = comparison.UniqueStopCount,
            IdempotencyKey = normalizedKey
        };

        var inputSnapshotJson = JsonSerializer.Serialize(inputSnapshot, JsonOptions);
        var parametersJson = JsonSerializer.Serialize(parametersSnapshot, JsonOptions);

        // 8. Atomik RepeatableRead transaction + SQL Server sp_getapplock ile eşzamanlılık/RunNumber/idempotency güvenli kayıt
        // RepeatableRead izolasyon düzeyi, son RowVersion/kalem/depo doğrulamasından COMMIT anına kadar
        // okunan Orders/OrderLines/WarehouseCells/PickingLocations satırlarında Shared (S) kilit tutarak
        // eşzamanlı düzenleme servisleriyle yarış koşulunu kapatır.
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);
        try
        {
            if (_dbContext.Database.IsSqlServer())
            {
                // Deterministik kilit sırası: önce (varsa) IdempotencyKey kilidi, sonra Order kilidi
                if (normalizedKey != null)
                {
                    var idemLockCode = await AcquireAppLockAsync(BuildIdempotencyLockResource(normalizedKey), 10000, cancellationToken);
                    if (idemLockCode < 0)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        _logger.LogWarning("Idempotency sp_getapplock alınamadı. Code={LockCode}, OrderId={OrderId}", idemLockCode, order.Id);
                        return ServiceResult<Guid>.Failure(FormatAppLockFailureMessage(idemLockCode));
                    }
                }

                // Sipariş bazlı özel kilit (mükerrer RunNumber ve eşzamanlı optimizasyon race condition önlemi)
                var orderLockCode = await AcquireAppLockAsync($"RouteOpt_Optimize_Order_{order.Id:N}", 10000, cancellationToken);
                if (orderLockCode < 0)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    _logger.LogWarning("Sipariş sp_getapplock alınamadı. Code={LockCode}, OrderId={OrderId}", orderLockCode, order.Id);
                    return ServiceResult<Guid>.Failure(FormatAppLockFailureMessage(orderLockCode));
                }
            }

            // Çoklu instance güvenli DB idempotency kontrolü (sipariş ve kullanıcı bağlamı doğrulamalı)
            if (normalizedKey != null)
            {
                var serializedKey = JsonSerializer.Serialize(normalizedKey, JsonOptions);
                var keyToken = $"\"idempotencyKey\":{serializedKey}";
                var existingRun = await _dbContext.OptimizationRuns
                    .AsNoTracking()
                    .Where(r => r.ParametersJson != null && r.ParametersJson.Contains(keyToken))
                    .Select(r => new { r.Id, r.OrderId, r.ExecutedByUserId })
                    .FirstOrDefaultAsync(cancellationToken);

                if (existingRun != null)
                {
                    await transaction.RollbackAsync(cancellationToken);

                    if (existingRun.OrderId == order.Id && existingRun.ExecutedByUserId == executedByUserId)
                    {
                        CacheIdempotency(normalizedKey, existingRun.Id, order.Id, executedByUserId);
                        return ServiceResult<Guid>.Success(existingRun.Id);
                    }

                    return ServiceResult<Guid>.Failure("Bu istek anahtarı (IdempotencyKey) farklı bir sipariş veya kullanıcı bağlamında zaten kullanılmıştır.");
                }
            }

            // Kilit ve RepeatableRead altında sipariş RowVersion, Ready durumu, kalemler + depo/toplama noktası yeniden doğrulanır
            var currentOrderCheck = await _dbContext.Orders
                .AsNoTracking()
                .Include(o => o.OrderLines)
                .Where(o => o.Id == order.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (currentOrderCheck == null || currentOrderCheck.Status != OrderStatus.Ready)
            {
                await transaction.RollbackAsync(cancellationToken);
                return ServiceResult<Guid>.Failure("Sipariş durumu hesaplama sırasında değişti (artık Hazır değil). Optimizasyon kaydedilmedi.");
            }

            if (initialRowVersion != null && currentOrderCheck.RowVersion != null
                && !initialRowVersion.SequenceEqual(currentOrderCheck.RowVersion))
            {
                await transaction.RollbackAsync(cancellationToken);
                return ServiceResult<Guid>.Failure("Sipariş hesaplama sırasında başka bir kullanıcı tarafından güncellendi (RowVersion eşzamanlılık çakışması). Lütfen sayfayı yenileyip tekrar deneyiniz.");
            }

            var currentLinesSig = ComputeOrderLinesSignature(
                currentOrderCheck.OrderLines.OrderBy(l => l.InitialSequence).ThenBy(l => l.PickingLocationId));
            if (!string.Equals(currentLinesSig, orderLinesSignatureAtCalc, StringComparison.Ordinal))
            {
                await transaction.RollbackAsync(cancellationToken);
                return ServiceResult<Guid>.Failure("Sipariş kalemleri veya miktarları hesaplama sırasında değiştirildi. Lütfen sayfayı yenileyip tekrar deneyiniz.");
            }

            var currentWarehouseCheck = await _dbContext.Warehouses
                .AsNoTracking()
                .Include(w => w.Cells)
                .Include(w => w.PickingLocations)
                .FirstOrDefaultAsync(w => w.Id == warehouse.Id, cancellationToken);

            if (currentWarehouseCheck == null || ComputeFullWarehouseSignature(currentWarehouseCheck) != layoutSignatureAtCalc)
            {
                await transaction.RollbackAsync(cancellationToken);
                return ServiceResult<Guid>.Failure("Depo yerleşimi veya toplama noktası bilgileri hesaplama sırasında değiştirildi. Hesaplanan rota ile depo tutarlılığı için lütfen tekrar deneyiniz.");
            }

            // Kilit altında güvenli RunNumber = MAX + 1
            var maxRunNumber = await _dbContext.OptimizationRuns
                .Where(r => r.OrderId == order.Id)
                .MaxAsync(r => (int?)r.RunNumber, cancellationToken) ?? 0;

            var nowUtc = DateTime.UtcNow;
            var runEntity = new OptimizationRun
            {
                OrderId = order.Id,
                WarehouseId = warehouse.Id,
                RunNumber = maxRunNumber + 1,
                ExecutedAt = nowUtc,
                Status = OptimizationStatus.Completed,
                AlgorithmVersion = CurrentAlgorithmVersion,
                InputSnapshotJson = inputSnapshotJson,
                ParametersJson = parametersJson,
                ExecutedByUserId = executedByUserId,
                CreatedAt = nowUtc,
                CreatedBy = executedByUserName
            };

            var algoResults = new[]
            {
                BuildResultEntity(runEntity.Id, comparison.Baseline, comparison.BestAlgorithm, orderedLines, graph, nnTimeMs: null, nowUtc, executedByUserName),
                BuildResultEntity(runEntity.Id, comparison.NearestNeighbor, comparison.BestAlgorithm, orderedLines, graph, nnTimeMs: null, nowUtc, executedByUserName),
                BuildResultEntity(runEntity.Id, comparison.NearestNeighbor2Opt, comparison.BestAlgorithm, orderedLines, graph, nnTimeMs: comparison.NearestNeighbor.ExecutionTimeMs, nowUtc, executedByUserName)
            };

            foreach (var res in algoResults)
            {
                runEntity.Results.Add(res);
            }

            _dbContext.OptimizationRuns.Add(runEntity);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            if (normalizedKey != null)
            {
                CacheIdempotency(normalizedKey, runEntity.Id, order.Id, executedByUserId);
            }

            _logger.LogInformation(
                "Optimizasyon çalışması kaydedildi: Order={OrderNumber}, RunNumber={RunNumber}, RunId={RunId}, Best={BestAlgo} ({BestDist} m)",
                order.OrderNumber, runEntity.RunNumber, runEntity.Id, comparison.BestAlgorithm, comparison.BestDistance);

            return ServiceResult<Guid>.Success(runEntity.Id);
        }
        catch (Exception ex)
        {
            try
            {
                await transaction.RollbackAsync(CancellationToken.None);
            }
            catch
            {
                // Transaction SQL Server tarafından zaten geri alınmış olabilir (örn. trigger / XACT_ABORT)
            }

            _dbContext.ChangeTracker.Clear();
            _logger.LogError(ex, "Optimizasyon kaydedilirken hata oluştu; tüm transaction geri alındı. OrderId={OrderId}", order.Id);
            return ServiceResult<Guid>.Failure("Optimizasyon sonuçları kaydedilirken beklenmeyen bir veritabanı hatası oluştu.");
        }
    }

    public async Task<IReadOnlyList<OptimizationRunListItemDto>> GetHistoryAsync(
        OptimizationRunFilterDto? filter = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.OptimizationRuns
            .AsNoTracking()
            .Include(r => r.Order)
            .Include(r => r.Warehouse)
            .Include(r => r.Results)
            .AsQueryable();

        if (filter != null)
        {
            if (filter.WarehouseId.HasValue && filter.WarehouseId.Value != Guid.Empty)
                query = query.Where(r => r.WarehouseId == filter.WarehouseId.Value);

            if (!string.IsNullOrWhiteSpace(filter.OrderNumber))
            {
                var term = filter.OrderNumber.Trim();
                query = query.Where(r => r.Order != null && r.Order.OrderNumber.Contains(term));
            }

            if (filter.Status.HasValue)
                query = query.Where(r => r.Status == filter.Status.Value);

            if (filter.StartDate.HasValue)
                query = query.Where(r => r.ExecutedAt >= filter.StartDate.Value);

            if (filter.EndDate.HasValue)
            {
                var endInclusive = filter.EndDate.Value.Date.AddDays(1);
                query = query.Where(r => r.ExecutedAt < endInclusive);
            }
        }

        var runs = await query
            .OrderByDescending(r => r.ExecutedAt)
            .ThenByDescending(r => r.RunNumber)
            .ToListAsync(cancellationToken);

        var userIds = runs.Where(r => r.ExecutedByUserId.HasValue).Select(r => r.ExecutedByUserId!.Value).Distinct().ToList();
        var userMap = userIds.Count > 0
            ? await _dbContext.Users.AsNoTracking()
                .Where(u => userIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.FullName ?? u.UserName ?? "-", cancellationToken)
            : new Dictionary<Guid, string>();

        var list = new List<OptimizationRunListItemDto>(runs.Count);
        foreach (var run in runs)
        {
            var best = run.Results.FirstOrDefault(x => x.IsBestResult) ?? run.Results.FirstOrDefault(x => x.IsFeasible);
            var baseline = run.Results.FirstOrDefault(x => x.AlgorithmType == RoutingAlgorithmType.InitialOrder);
            var paramsSnap = TryDeserialize<OptimizationParametersSnapshot>(run.ParametersJson);
            var inputSnap = TryDeserialize<OptimizationInputSnapshot>(run.InputSnapshotJson);

            var userName = run.ExecutedByUserId.HasValue && userMap.TryGetValue(run.ExecutedByUserId.Value, out var uName)
                ? uName
                : (run.CreatedBy ?? "-");

            list.Add(new OptimizationRunListItemDto
            {
                Id = run.Id,
                RunNumber = run.RunNumber,
                OrderId = run.OrderId,
                OrderNumber = run.Order?.OrderNumber ?? inputSnap?.OrderNumber ?? "-",
                WarehouseId = run.WarehouseId,
                WarehouseCode = run.Warehouse?.Code ?? inputSnap?.WarehouseCode ?? "-",
                WarehouseName = run.Warehouse?.Name ?? inputSnap?.WarehouseName ?? "-",
                ExecutedAt = run.ExecutedAt,
                Status = run.Status,
                BestAlgorithm = best?.AlgorithmType,
                BestDistance = best?.TotalDistance,
                BaselineDistance = baseline?.TotalDistance,
                BestImprovementPercentage = best?.ImprovementOverInitialPercentage,
                ExecutedByUserName = userName,
                UniqueStopCount = paramsSnap?.UniqueStopCount ?? inputSnap?.OrderItems.Select(i => i.PickingLocationId).Distinct().Count() ?? 0
            });
        }

        return list;
    }

    public async Task<OptimizationRunDetailDto?> GetRunDetailAsync(Guid runId, CancellationToken cancellationToken = default)
    {
        var run = await _dbContext.OptimizationRuns
            .AsNoTracking()
            .Include(r => r.Results)
            .FirstOrDefaultAsync(r => r.Id == runId, cancellationToken);

        if (run == null)
            return null;

        var inputSnapshot = TryDeserialize<OptimizationInputSnapshot>(run.InputSnapshotJson) ?? new OptimizationInputSnapshot();
        var parameters = TryDeserialize<OptimizationParametersSnapshot>(run.ParametersJson) ?? new OptimizationParametersSnapshot();

        string executedByName = run.CreatedBy ?? "-";
        if (run.ExecutedByUserId.HasValue)
        {
            var user = await _dbContext.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == run.ExecutedByUserId.Value, cancellationToken);
            if (user != null)
                executedByName = user.FullName ?? user.UserName ?? executedByName;
        }

        // Sipariş RowVersion değişmiş mi kontrolü (geçmiş rota yeniden hesaplanmaz!)
        bool isOrderModified = false;
        OrderStatus? currentOrderStatus = null;
        if (run.OrderId.HasValue)
        {
            var currentOrder = await _dbContext.Orders.AsNoTracking()
                .Where(o => o.Id == run.OrderId.Value)
                .Select(o => new { o.Status, o.RowVersion })
                .FirstOrDefaultAsync(cancellationToken);

            if (currentOrder != null)
            {
                currentOrderStatus = currentOrder.Status;
                var currentRvBase64 = currentOrder.RowVersion != null ? Convert.ToBase64String(currentOrder.RowVersion) : string.Empty;
                isOrderModified = !string.Equals(currentRvBase64, inputSnapshot.OrderRowVersionBase64, StringComparison.Ordinal);
            }
            else
            {
                isOrderModified = true;
            }
        }

        // Depo yerleşimi veya snapshot'taki toplama noktaları değişmiş mi kontrolü
        bool isLayoutModified = false;
        var currentWarehouse = await _dbContext.Warehouses.AsNoTracking()
            .Include(w => w.Cells)
            .Include(w => w.PickingLocations)
                .ThenInclude(pl => pl.WarehouseCell)
            .FirstOrDefaultAsync(w => w.Id == run.WarehouseId, cancellationToken);

        if (currentWarehouse != null && inputSnapshot.GridCells.Count > 0)
        {
            var currentSig = ComputeLayoutSignature(currentWarehouse);
            var snapshotSig = ComputeSnapshotLayoutSignature(inputSnapshot);
            isLayoutModified = !string.Equals(currentSig, snapshotSig, StringComparison.Ordinal);

            if (!isLayoutModified && inputSnapshot.OrderItems.Count > 0)
            {
                var locMap = currentWarehouse.PickingLocations.ToDictionary(pl => pl.Id);
                foreach (var item in inputSnapshot.OrderItems)
                {
                    if (!locMap.TryGetValue(item.PickingLocationId, out var currentLoc)
                        || !currentLoc.IsActive
                        || !string.Equals(currentLoc.LocationCode, item.LocationCode, StringComparison.Ordinal)
                        || currentLoc.WarehouseCell?.Row != item.CellRow
                        || currentLoc.WarehouseCell?.Column != item.CellColumn)
                    {
                        isLayoutModified = true;
                        break;
                    }
                }
            }
        }

        var resultDtos = run.Results
            .OrderBy(r => (int)r.AlgorithmType)
            .Select(r =>
            {
                var visitSnap = TryDeserialize<OptimizationVisitSequenceSnapshot>(r.VisitSequenceJson) ?? new OptimizationVisitSequenceSnapshot();
                var pathSnap = TryDeserialize<OptimizationRoutePathSnapshot>(r.RoutePathJson) ?? new OptimizationRoutePathSnapshot();

                return new OptimizationAlgorithmResultDto
                {
                    Id = r.Id,
                    AlgorithmType = r.AlgorithmType,
                    TotalDistance = r.TotalDistance,
                    ExecutionTimeMs = r.ExecutionTimeMs,
                    IsFeasible = r.IsFeasible,
                    IsBestResult = r.IsBestResult,
                    ImprovementOverInitialPercentage = r.ImprovementOverInitialPercentage,
                    AdditionalImprovementOverNearestNeighborPercentage = visitSnap.AdditionalImprovementOverNearestNeighborPercentage,
                    AcceptedImprovementCount = visitSnap.AcceptedImprovementCount,
                    CompletedScanCount = visitSnap.CompletedScanCount,
                    EvaluatedCandidateCount = visitSnap.EvaluatedCandidateCount,
                    TerminationReason = visitSnap.TerminationReason,
                    SelectionOrSearchTimeMs = visitSnap.SelectionOrSearchTimeMs,
                    FinalEvaluationTimeMs = visitSnap.FinalEvaluationTimeMs,
                    CombinedWithNearestNeighborTimeMs = visitSnap.CombinedWithNearestNeighborTimeMs,
                    VisitSequence = visitSnap,
                    RoutePath = pathSnap
                };
            })
            .ToList();

        return new OptimizationRunDetailDto
        {
            Id = run.Id,
            RunNumber = run.RunNumber,
            OrderId = run.OrderId,
            WarehouseId = run.WarehouseId,
            ExecutedAt = run.ExecutedAt,
            Status = run.Status,
            AlgorithmVersion = run.AlgorithmVersion,
            ExecutedByUserName = executedByName,
            InputSnapshot = inputSnapshot,
            Parameters = parameters,
            Results = resultDtos,
            IsOrderModifiedSinceRun = isOrderModified,
            CurrentOrderStatus = currentOrderStatus,
            IsWarehouseLayoutModifiedSinceRun = isLayoutModified
        };
    }

    public async Task<IReadOnlyList<OptimizableOrderLookupDto>> GetReadyOrdersAsync(
        Guid? warehouseId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Orders
            .AsNoTracking()
            .Include(o => o.Warehouse)
            .Include(o => o.OrderLines)
            .Where(o => o.Status == OrderStatus.Ready && o.OrderLines.Any());

        if (warehouseId.HasValue && warehouseId.Value != Guid.Empty)
            query = query.Where(o => o.WarehouseId == warehouseId.Value);

        var orders = await query
            .OrderBy(o => o.OrderNumber)
            .ToListAsync(cancellationToken);

        return orders.Select(o => new OptimizableOrderLookupDto
        {
            OrderId = o.Id,
            WarehouseId = o.WarehouseId,
            WarehouseCode = o.Warehouse?.Code ?? string.Empty,
            WarehouseName = o.Warehouse?.Name ?? string.Empty,
            OrderNumber = o.OrderNumber,
            Priority = o.Priority,
            OrderDate = o.OrderDate,
            LineCount = o.OrderLines.Count,
            DistinctLocationCount = o.OrderLines.Select(l => l.PickingLocationId).Distinct().Count(),
            TotalQuantity = o.OrderLines.Sum(l => l.Quantity)
        }).ToList();
    }

    private static OptimizationInputSnapshot BuildInputSnapshot(
        Order order,
        string rowVersionBase64,
        Warehouse warehouse,
        WarehouseGraph graph,
        List<OrderLine> orderedLines,
        double cellWidth,
        double cellHeight)
    {
        return new OptimizationInputSnapshot
        {
            OrderId = order.Id,
            OrderNumber = order.OrderNumber,
            OrderRowVersionBase64 = rowVersionBase64,
            OrderStatusAtRun = order.Status,
            OrderPriority = order.Priority,
            WarehouseId = warehouse.Id,
            WarehouseCode = warehouse.Code,
            WarehouseName = warehouse.Name,
            RowCount = warehouse.RowCount,
            ColumnCount = warehouse.ColumnCount,
            Width = warehouse.Width,
            Length = warehouse.Length,
            CellWidth = cellWidth,
            CellHeight = cellHeight,
            DepotNodeId = graph.DepotNodeId ?? string.Empty,
            GridCells = warehouse.Cells
                .OrderBy(c => c.Row)
                .ThenBy(c => c.Column)
                .Select(c =>
                {
                    var nodeId = GraphNode.CreateId(c.Row, c.Column);
                    return new SnapshotGridCell
                    {
                        Row = c.Row,
                        Column = c.Column,
                        CellType = c.CellType,
                        IsAccessible = c.IsAccessible,
                        NodeId = graph.Nodes.ContainsKey(nodeId) ? nodeId : null
                    };
                })
                .ToList(),
            OrderItems = orderedLines.Select(l => new SnapshotOrderItem
            {
                ProductId = l.ProductId,
                ProductSku = l.Product?.Sku ?? string.Empty,
                ProductName = l.Product?.Name ?? string.Empty,
                Quantity = l.Quantity,
                PickingLocationId = l.PickingLocationId,
                LocationCode = l.PickingLocation?.LocationCode ?? string.Empty,
                CellRow = l.PickingLocation?.WarehouseCell?.Row ?? 0,
                CellColumn = l.PickingLocation?.WarehouseCell?.Column ?? 0,
                InitialSequence = l.InitialSequence
            }).ToList()
        };
    }

    private static OptimizationResult BuildResultEntity(
        Guid runId,
        RouteOptimizationResult algoResult,
        RoutingAlgorithmType? bestAlgorithm,
        List<OrderLine> orderedLines,
        WarehouseGraph graph,
        double? nnTimeMs,
        DateTime nowUtc,
        string? createdBy)
    {
        var eval = algoResult.Evaluation!;
        var linesByLocation = orderedLines
            .GroupBy(l => l.PickingLocationId)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.InitialSequence).ToList());

        var visitSnapshot = new OptimizationVisitSequenceSnapshot
        {
            AdditionalImprovementOverNearestNeighborPercentage = algoResult.AdditionalImprovementOverNearestNeighborPercentage,
            AcceptedImprovementCount = algoResult.AcceptedImprovementCount,
            CompletedScanCount = algoResult.CompletedScanCount,
            EvaluatedCandidateCount = algoResult.EvaluatedCandidateCount,
            TerminationReason = algoResult.TerminationReason,
            SelectionOrSearchTimeMs = algoResult.SelectionOrSearchTimeMs.HasValue ? Math.Round(algoResult.SelectionOrSearchTimeMs.Value, 4) : null,
            FinalEvaluationTimeMs = algoResult.FinalEvaluationTimeMs.HasValue ? Math.Round(algoResult.FinalEvaluationTimeMs.Value, 4) : null,
            CombinedWithNearestNeighborTimeMs = nnTimeMs.HasValue ? Math.Round(nnTimeMs.Value + algoResult.ExecutionTimeMs, 4) : null,
            Stops = eval.Stops.Select(st =>
            {
                var locLines = linesByLocation.GetValueOrDefault(st.PickingLocationId, new List<OrderLine>());
                var firstLoc = locLines.FirstOrDefault()?.PickingLocation;
                var approachNode = graph.TryGetNode(st.SelectedApproachNodeId, out var an) ? an : null;

                return new SnapshotVisitStop
                {
                    VisitOrder = st.VisitOrder,
                    PickingLocationId = st.PickingLocationId,
                    LocationCode = firstLoc?.LocationCode ?? st.PickingLocationId.ToString(),
                    RackRow = firstLoc?.WarehouseCell?.Row ?? 0,
                    RackColumn = firstLoc?.WarehouseCell?.Column ?? 0,
                    SelectedApproachNodeId = st.SelectedApproachNodeId,
                    ApproachRow = approachNode?.Row ?? 0,
                    ApproachColumn = approachNode?.Column ?? 0,
                    CumulativeDistance = st.CumulativeDistance,
                    Products = locLines.Select(l => new SnapshotStopProduct
                    {
                        ProductId = l.ProductId,
                        ProductSku = l.Product?.Sku ?? string.Empty,
                        ProductName = l.Product?.Name ?? string.Empty,
                        Quantity = l.Quantity,
                        InitialSequence = l.InitialSequence
                    }).ToList()
                };
            }).ToList()
        };

        var distinctWalkedNodes = eval.WalkedNodeIds.Distinct(StringComparer.Ordinal).ToList();
        var pathSnapshot = new OptimizationRoutePathSnapshot
        {
            DepotNodeId = eval.DepotNodeId,
            WalkedNodeIds = eval.WalkedNodeIds.ToList(),
            WalkedSteps = eval.WalkedSteps.Select((s, idx) => new SnapshotPathStep
            {
                StepIndex = idx + 1,
                FromNodeId = s.FromNodeId,
                ToNodeId = s.ToNodeId,
                Weight = s.Weight
            }).ToList(),
            Legs = eval.Legs.Select(l => new SnapshotRouteLeg
            {
                LegIndex = l.LegIndex,
                FromLabel = l.FromLabel,
                ToLabel = l.ToLabel,
                SourceNodeId = l.Path.SourceNodeId,
                TargetNodeId = l.Path.TargetNodeId,
                Distance = l.Path.TotalDistance,
                StepCount = l.Path.Steps.Count
            }).ToList(),
            NodeCoordinates = distinctWalkedNodes
                .Where(nid => graph.Nodes.ContainsKey(nid))
                .Select(nid =>
                {
                    var node = graph.GetNode(nid);
                    return new SnapshotNodeCoord { NodeId = nid, Row = node.Row, Column = node.Column };
                })
                .ToList()
        };

        return new OptimizationResult
        {
            OptimizationRunId = runId,
            AlgorithmType = algoResult.AlgorithmType,
            TotalDistance = algoResult.TotalDistance,
            ExecutionTimeMs = Math.Round(algoResult.ExecutionTimeMs, 4),
            VisitSequenceJson = JsonSerializer.Serialize(visitSnapshot, JsonOptions),
            RoutePathJson = JsonSerializer.Serialize(pathSnapshot, JsonOptions),
            IsFeasible = algoResult.IsFeasible,
            IsBestResult = bestAlgorithm.HasValue && algoResult.AlgorithmType == bestAlgorithm.Value,
            ImprovementOverInitialPercentage = algoResult.ImprovementOverBaselinePercentage,
            CreatedAt = nowUtc,
            CreatedBy = createdBy
        };
    }

    private async Task<int> AcquireAppLockAsync(string lockResource, int timeoutMs, CancellationToken cancellationToken)
    {
        var resourceParam = new SqlParameter("@Resource", lockResource);
        var timeoutParam = new SqlParameter("@LockTimeout", timeoutMs);
        var lockResultParam = new SqlParameter("@Result", SqlDbType.Int) { Direction = ParameterDirection.Output };

        await _dbContext.Database.ExecuteSqlRawAsync(
            "EXEC @Result = sp_getapplock @Resource = @Resource, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = @LockTimeout",
            new object[] { lockResultParam, resourceParam, timeoutParam },
            cancellationToken);

        return lockResultParam.Value != DBNull.Value ? Convert.ToInt32(lockResultParam.Value) : -999;
    }

    private static string BuildIdempotencyLockResource(string normalizedKey)
    {
        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(normalizedKey));
        return $"RouteOpt_Idem_{Convert.ToHexString(hashBytes)}";
    }

    private static string FormatAppLockFailureMessage(int lockCode) => lockCode switch
    {
        -1 => "Sipariş üzerinde başka bir optimizasyon işlemi devam ediyor (kilit zaman aşımı). Lütfen birkaç saniye sonra tekrar deneyiniz.",
        -3 => "Eşzamanlı kilit çakışması (deadlock) oluştu. Lütfen tekrar deneyiniz.",
        _ => "Optimizasyon kilidi alınamadı. Lütfen birkaç saniye sonra tekrar deneyiniz."
    };

    private static string ComputeOrderLinesSignature(IEnumerable<OrderLine> orderedLines)
    {
        var parts = orderedLines
            .OrderBy(l => l.InitialSequence)
            .ThenBy(l => l.PickingLocationId)
            .ThenBy(l => l.ProductId)
            .Select(l => $"{l.ProductId:N}:{l.PickingLocationId:N}:{l.Quantity}:{l.InitialSequence}");
        return string.Join("|", parts);
    }

    private static string ComputeFullWarehouseSignature(Warehouse warehouse)
    {
        var layoutSig = ComputeLayoutSignature(warehouse);
        var locs = warehouse.PickingLocations
            .OrderBy(pl => pl.Id)
            .Select(pl => $"{pl.Id:N}:{pl.WarehouseCellId:N}:{pl.LocationCode}:{(pl.IsActive ? 1 : 0)}");
        return $"{layoutSig}||PL:{string.Join(";", locs)}";
    }

    private static string ComputeLayoutSignature(Warehouse warehouse)
    {
        var cells = warehouse.Cells
            .OrderBy(c => c.Row)
            .ThenBy(c => c.Column)
            .Select(c => $"{c.Row},{c.Column}:{(int)c.CellType}:{(c.IsAccessible ? 1 : 0)}");
        return $"{warehouse.RowCount}x{warehouse.ColumnCount}|{warehouse.Width:F4}x{warehouse.Length:F4}|{string.Join(";", cells)}";
    }

    private static string ComputeSnapshotLayoutSignature(OptimizationInputSnapshot snap)
    {
        var cells = snap.GridCells
            .OrderBy(c => c.Row)
            .ThenBy(c => c.Column)
            .Select(c => $"{c.Row},{c.Column}:{(int)c.CellType}:{(c.IsAccessible ? 1 : 0)}");
        return $"{snap.RowCount}x{snap.ColumnCount}|{snap.Width:F4}x{snap.Length:F4}|{string.Join(";", cells)}";
    }

    private static T? TryDeserialize<T>(string? json) where T : class
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        try
        {
            return JsonSerializer.Deserialize<T>(json, JsonOptions);
        }
        catch
        {
            return null;
        }
    }

    private static void CacheIdempotency(string key, Guid runId, Guid orderId, Guid? userId)
    {
        // Basit temizlik: 500'ü geçerse süresi dolanları sil
        if (RecentIdempotencyCache.Count > 500)
        {
            var now = DateTime.UtcNow;
            foreach (var kv in RecentIdempotencyCache)
            {
                if (kv.Value.ExpiresAtUtc <= now)
                    RecentIdempotencyCache.TryRemove(kv.Key, out _);
            }
        }

        RecentIdempotencyCache[key] = (runId, orderId, userId, DateTime.UtcNow.AddMinutes(10));
    }
}
