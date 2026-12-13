# RouteOpt — Rota Optimizasyonu Kalıcılık, Orkestrasyon ve Görselleştirme Teknik Dokümantasyonu (Task 07)

Bu doküman, Task 05 (Dijkstra + Mesafe Matrisi + DP) ve Task 06 (Baseline + Nearest Neighbor + Best Improvement 2-opt) algoritma motorlarının Task 07 kapsamında **Persistence**, **Application** ve **WebUI (MVC + SVG)** katmanlarına uçtan uca entegrasyonunu açıklamaktadır.

---

## 1. Application ve Persistence Mimarisi

Yeni bir migration veya veritabanı şema değişikliği yapılmadan mevcut `OptimizationRuns` ve `OptimizationResults` tabloları kullanılmıştır:

- **Application Katmanı (`BBG.RouteOpt.Application/Optimizations/`):**
  - [OptimizationSnapshotModels.cs](file:///c:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/BBG.RouteOpt.Application/Optimizations/OptimizationSnapshotModels.cs): Versiyonlanabilir (`SchemaVersion = "1.0"`) JSON sözleşmeleri (`OptimizationInputSnapshot`, `OptimizationParametersSnapshot`, `OptimizationVisitSequenceSnapshot`, `OptimizationRoutePathSnapshot`).
  - [OptimizationDtos.cs](file:///c:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/BBG.RouteOpt.Application/Optimizations/OptimizationDtos.cs): Çalıştırma isteği, geçmiş filtresi, liste/detay DTO'ları ve hazır sipariş lookup modeli.
  - [IOptimizationPersistenceService.cs](file:///c:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/BBG.RouteOpt.Application/Optimizations/IOptimizationPersistenceService.cs): Orkestrasyon ve geçmiş sorgulama sözleşmesi.
- **Persistence Katmanı (`BBG.RouteOpt.Persistence/Services/`):**
  - [OptimizationPersistenceService.cs](file:///c:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/BBG.RouteOpt.Persistence/Services/OptimizationPersistenceService.cs): `Scoped` olarak [DependencyInjection.cs](file:///c:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/BBG.RouteOpt.Persistence/DependencyInjection.cs#L57) içinde kayıtlıdır. Mevcut `IWarehouseGraphBuilder` ve `IRouteOptimizationService.CompareAll` servislerini doğrudan tüketir; Persistence veya WebUI katmanında algoritma tekrarı bulunmaz.

---

## 2. Optimizasyon Orkestrasyonu ve İş Kuralları

`ExecuteAndSaveAsync` şu sırayla çalışır:
1. **Sunucu Tarafı Doğrulamalar:** Sipariş varlığı, `OrderStatus.Ready` kontrolü (**K1-A**), en az 1 kalem kontrolü, depo tutarlılığı, tüm toplama noktalarının ilgili depoya ait ve `IsActive = true` olması.
2. **Graf & Algoritma Çalıştırması:** `IWarehouseGraphBuilder.Build(...)` ile graf üretilir (`GraphBuildTimeMs` ölçülür) ve `Validation.IsValid` doğrulanır; ardından `IRouteOptimizationService.CompareAll(graph, optRequest, TwoOptOptions.Default)` ile tek mesafe matrisi üzerinde `Baseline`, `Nearest Neighbor` ve `NN + 2-opt` birlikte çalıştırılır.
3. **Başarısız Çalıştırma Politikası (K2-B):** Herhangi bir algoritma geçersizse (`!IsFeasible`) veritabanına hiçbir kayıt yazılmaz ve kullanıcıya açıklayıcı hata mesajı dönülür. NN'nin Baseline'dan daha uzun rota üretmesi algoritmik başarısızlık sayılmaz.
4. **Sipariş Durumunun Korunması:** Optimizasyon işlemi `Order.Status` değerini değiştirmez (`Ready` kalır).

---

## 3. Transaction Yönetimi, Eşzamanlılık ve Idempotency

- **Atomik Transaction:** `OptimizationRun` + 3 `OptimizationResult` kaydı tek bir `BeginTransactionAsync` bloğu içinde yazılır; hata durumunda `RollbackAsync` ile tüm değişiklikler geri alınır.
- **SQL Server `sp_getapplock` ile Sipariş Bazlı Kilit & `RunNumber` Güvenliği:**
  - Transaction içinde `EXEC @Result = sp_getapplock @Resource = 'RouteOpt_Optimize_Order_{orderId}', @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 10000` alınır.
  - Bu kilit altında: (a) sipariş `Status == Ready` ve `RowVersion` eşleşmesi yeniden doğrulanır, (b) depo yerleşimi imzası (`ComputeLayoutSignature`) kontrol edilir, (c) `MAX(RunNumber) + 1` mükerrer numara riski olmadan hesaplanır.
- **Double-Submit & Idempotency:**
  - **İstemci:** Gönderim anında buton devre dışı bırakılır, spinner gösterilir ve her form yüklemesinde benzersiz bir `IdempotencyKey` (`Guid`) üretilir.
  - **Sunucu:** `[ValidateAntiForgeryToken]` + tek süreçli hızlı `ConcurrentDictionary` TTL önbelleği + çoklu uygulama instance'ları için kilit altındaki DB `ParametersJson` idempotency kontrolü (`"idempotencyKey":"..."`). Aynı istek tekrar gelirse mevcut `RunId` dönülür; bilinçli yeni çalıştırmalarda (yeni `Create` veya "Yeniden Çalıştır") taze anahtar üretildiği için `Run #2, #3...` serbestçe oluşturulur.

---

## 4. Snapshot JSON Sözleşmeleri ve Geçmiş Sonuçların Korunması

Tüm JSON sözleşmeleri `SchemaVersion = "1.0"` ile versiyonlanmıştır ve **değişken `OrderLineId` değerlerine hiçbir bağımlılık içermez**:
- **`InputSnapshotJson`:** Sipariş (`OrderId`, `OrderNumber`, `OrderRowVersionBase64`, `OrderStatusAtRun`, `OrderPriority`), Depo (`WarehouseId`, `RowCount`, `ColumnCount`, `Width`, `Length`, `CellWidth`, `CellHeight`, `DepotNodeId`, `GridCells[]`) ve Kalemler (`ProductId`, `ProductSku`, `ProductName`, `Quantity`, `PickingLocationId`, `LocationCode`, `CellRow`, `CellColumn`, `InitialSequence`).
- **`ParametersJson`:** Algoritma sürümü (`Task06-v1.0`), NN/2-opt stratejileri, `ImprovementEpsilon`, `MaxIterations`, `GraphBuildTimeMs`, `MatrixBuildTimeMs`, `MatrixSize`, `DijkstraExecutionCount`, `UniqueStopCount`, `IdempotencyKey`.
- **`VisitSequenceJson`:** Sıralı duraklar (`VisitOrder`, `LocationCode`, `SelectedApproachNodeId`, `CumulativeDistance`, gruplanmış `Products[]`), NN'ye göre ek iyileştirme, 2-opt kabul/tarama/aday sayaçları ve sonlanma nedeni.
- **`RoutePathJson`:** `WalkedNodeIds[]`, `WalkedSteps[]`, `Legs[]` ve `NodeCoordinates[]`.
- **Geçmiş Koruma:** `GetRunDetailAsync` geçmiş rotayı asla yeniden hesaplamaz; yalnızca güncel `Order.RowVersion` veya depo yerleşimi değiştiyse bilgi/uyarı banner'ı gösterir ve haritayı daima dondurulmuş snapshot üzerinden çizer.

---

## 5. Controller, Yetkilendirme ve Kullanıcı Akışı

- [OptimizationsController.cs](file:///c:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/BBG.RouteOpt.WebUI/Controllers/OptimizationsController.cs):
  - `GET /Optimizations/Index` (`Permissions.Optimizations.View`) — Depo, sipariş no, tarih aralığı ve durum filtreli geçmiş listesi.
  - `GET /Optimizations/Create` & `GET /Optimizations/ReadyOrdersByWarehouse` (`Permissions.Optimizations.Execute`) — Depo/sipariş seçimi (stale AJAX korumalı), sipariş özet kartı ve algoritma parametre önizlemesi.
  - `POST /Optimizations/Execute` (`[ValidateAntiForgeryToken]`, `Permissions.Optimizations.Execute`) — Post/Redirect/Get ile detay ekranına (View izni varsa) yönlendirme.
  - `GET /Optimizations/Details/{id}` (`Permissions.Optimizations.View`) — Karşılaştırma tablosu, 2D SVG rota haritası ve toplama sırası tablosu.
- **Navigasyon Entegrasyonu:** Sidebar `Rota Optimizasyonu` menüsü (`Optimizasyon Çalışmaları` / `Optimizasyon Sonuçları`) ve `Orders/Index` + `Orders/Details` "Rota Optimize Et" aksiyonları (yalnızca `CanExecuteOptimization && IsReadyForRouting` iken).

---

## 6. Rota Görselleştirme Yaklaşımı (HTML Grid + SVG Overlay)

[Details.cshtml](file:///c:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/BBG.RouteOpt.WebUI/Views/Optimizations/Details.cshtml) ekranı Task 04'ün 2D grid + SVG overlay yaklaşımını genişletir:
- **Fiziksel Doğruluk:** Yalnızca `WalkedSteps` üzerindeki geçerli koridor kenarları çizilir; raf merkezleri arası doğrudan çizgi çizilmez. Seçilen yaklaşım düğümünden rafa kesikli turuncu bağlantı ve numaralı durak rozeti yerleştirilir.
- **Çoklu Koridor Geçişleri (K3-A):** Aynı yönsüz koridor kenarından geçen adımlar gruplanır; her geçişe paralel normal kaydırma (`±3 px` / ölçekli), farklı geçiş rengi ve `<marker>` yön oku uygulanır. Hover anında adım numarası ve toplam geçiş listesi gösterilir.
- **İstemci Tarafı Algoritma Geçişi:** `Baseline`, `NN` ve `NN + 2-opt` sekmeleri arasında geçiş yapıldığında SVG haritası ve toplama sırası tablosu veritabanına gitmeden anında güncellenir.

---

## 7. Bilinen Sınırlılıklar

- Tek toplayıcı, ağırlık/hacim kapasite kısıtsız ve statik depo topolojisi varsayılır.
- 2-opt parametreleri (`1e-6 m`, `1000` iterasyon) bu fazda varsayılan olarak sabitlenmiştir.
- Canlı takip, animasyon ve toplu deney çalıştırma (Task 08) bu task kapsamı dışındadır.
