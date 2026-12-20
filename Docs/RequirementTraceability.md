# Gereksinim İzlenebilirlik Matrisi

Bu belge, RouteOpt'un 80 maddelik gereksinim kümesini analiz, tasarım, gerçekleştirim, doğrulama ve bulgu halkalarına bağlar. İzlenebilirlik, SPICE prensipleri gözetilerek değerlendirilmiştir. Resmi bir SPICE (ISO/IEC 15504 / ISO/IEC 330xx) süreç değerlendirmesi yapılmamıştır; belge herhangi bir uyumluluk, süreç yeterlilik seviyesi veya sertifikasyon iddiası taşımaz.

## Kapsam ve kaynaklar

| Alan | Değer |
|---|---|
| Gereksinim kaynağı | Proje raporu Tablo 2.2–2.5 |
| Değerlendirme tarihi | 14.12.2026. Durum değerleri bu tarihteki değerlendirmedir ve bu belgede değiştirilmemiştir. |
| Test kaynağı | Proje raporu Tablo 5.1–5.3 |
| Tasarım kaynağı | Rapordaki şekil numaraları ve [`diagrams/final/sources`](../diagrams/final/sources) altındaki PlantUML dosyaları |
| Kaynak kod | Bu depo |

Durum kodları:

- **G:** gerçekleştirildi.
- **G+D:** gerçekleştirildi ve 14.12.2026'da bağımsız kanıtla doğrulandı.
- **K:** kısmen gerçekleştirildi.
- **Y:** gerçekleştirilmedi.
- **R:** tanım revizyon gerektiriyor.

Kanıt kısaltmaları:

- **R5 / R6 / R7:** 14.12.2026'da yeniden çalıştırılan doğrulama araçları.
- **CA:** canlı uygulama gözlemi.
- **DB:** salt okunur veritabanı sorgusu.
- **KI:** kod incelemesi.
- **D, DP, O, U:** rapor Tablo 5.1'deki senaryo kodları.

İki test kümesi birbirinden ayrıdır: rapordaki 85 tarihsel test senaryosu ile 14.12.2026'da yeniden çalıştırılan 76 kontrol farklı kümelerdir ve toplanmaz.

## Tasarım dosyaları

| Kısaltma | Rapor | Kaynak dosya | Tür |
|---|---|---|---|
| UC | Şekil 2.1 | [`uc_routeopt.py`](../diagrams/final/sources/uc_routeopt.py) | UML Use Case |
| LAY | Şekil 3.1 | [`arch_layers.puml`](../diagrams/final/sources/arch_layers.puml) | UML paket gösterimi (katman bağımlılıkları) |
| RT | Şekil 3.2 | [`arch_runtime.puml`](../diagrams/final/sources/arch_runtime.puml) | UML dışı bileşen/iletişim şeması |
| ERD | Şekil 3.3 | [`erd_implemented.puml`](../diagrams/final/sources/erd_implemented.puml) | ERD (UML değil) |
| CLS | Şekil 3.4 | [`class_routing.puml`](../diagrams/final/sources/class_routing.puml) | UML Class |
| SEQ | Şekil 3.5 | [`seq_optimization_execute.puml`](../diagrams/final/sources/seq_optimization_execute.puml) | UML Sequence |
| ACT | Şekil 3.6 | [`activity_optimization.puml`](../diagrams/final/sources/activity_optimization.puml) | UML Activity |
| DOM | Yalnızca depo | [`class_domain_entities.puml`](../diagrams/final/sources/class_domain_entities.puml) | UML Class |
| LSV | Yalnızca depo | [`seq_layout_save.puml`](../diagrams/final/sources/seq_layout_save.puml) | UML Sequence |

Etkinlik diyagramı (ACT) yalnızca rota optimizasyonu akışını gösterir. Depo yerleşimi doğrulamasına ilişkin maddeler (FR-022, FR-033, UC-010, BR-011) bu diyagrama değil, LSV diyagramına ve ilgili kaynak koda bağlanmıştır.

## İzlenebilirlik zinciri

```text
Gereksinim (Tablo 2.2–2.5) → Analiz (UC, Tablo 2.4) → Tasarım (UML ve şemalar)
  → Gerçekleştirim (kaynak dosya) → Doğrulama (D/DP/O/U, R5–R7, CA, DB, KI) → Bulgu (Bölüm 5–6)
```

## Fonksiyonel gereksinimler

| ID | Gereksinim | Analiz | Tasarım | Gerçekleştirim | Doğrulama | Durum | Not |
|---|---|---|---|---|---|---|---|
| FR-001 | Depo yerleşimi oluşturma, kaydetme, hücre düzenleme | UC-001, UC-010 | ERD, DOM, LSV | `WarehouseLayoutsController.Design/Save`, `WarehouseLayoutService.SaveLayoutAsync` | KI, U30 | G | — |
| FR-002 | Raf, koridor, başlangıç/bitiş noktası tanımlama | UC-001 | ERD (`CellType`), LSV | `WarehouseCellType`, `WarehouseLayoutService` | R5, D18, DB, CA | G+D | — |
| FR-003 | Ürünün tek, geçerli, erişilebilir toplama noktası | UC-002 | ERD, DOM | `ProductService`, `PickingLocationService`, `WarehouseAccessibilityValidator` | R5, D18, KI | G | — |
| FR-004 | Çok ürünlü sipariş oluşturma ve görüntüleme | UC-003 | ERD, DOM | `OrdersController`, `OrderService` | DB, R5, R6 | G+D | — |
| FR-005 | Yürünebilir alanlardan ağırlıklı graf | UC-004 | CLS, ACT | `WarehouseGraphBuilder`, `WarehouseGraph` | R5, D04, D12, D18, CA | G+D | — |
| FR-006 | Dijkstra ile en kısa yol | UC-004 | CLS, ACT | `DijkstraShortestPathService`, `DistanceMatrixService` | R5, D01, D17, CA | G+D | — |
| FR-007 | Nearest Neighbor ziyaret sırası | UC-004 | CLS, SEQ, ACT | `RouteOptimizationService.RunNearestNeighbor` | R6, O02, O12, O19, O22 | G+D | — |
| FR-008 | 2-opt iyileştirme | UC-004 | CLS, SEQ, ACT | `RouteOptimizationService.RunTwoOpt` | R6, O13, O14, O16, O20 | G+D | 2-opt yalnızca NN ziyaret sırasından başlar. |
| FR-009 | Baseline karşılaştırma rotası | UC-004 | CLS, SEQ, ACT | `RouteOptimizationService.EvaluateBaseline` | R6, O11, R5 | G+D | — |
| FR-010 | Güzergâhın depo haritasında görselleştirilmesi | UC-006 | RT | `Views/Optimizations/Details.cshtml` (SVG) | CA, U11, U15 | G+D | — |
| FR-011 | Üç yöntemin mesafe ve süre karşılaştırması | UC-005 | CLS, SEQ | `RouteOptimizationService.CompareAll` | CA, R6, U05, U10 | G+D | — |
| FR-012 | Baseline'a göre iyileşme oranı | UC-005 | ERD (`OptimizationResults`) | `RouteOptimizationService`, `OptimizationResult.ImprovementOverInitialPercentage` | CA, R6, O21, U05, U10 | G+D | — |
| FR-013 | Sonuçların kaydı ve görüntülenmesi | UC-004, UC-005 | ERD, SEQ, RT | `OptimizationPersistenceService.ExecuteAndSaveAsync`, `GetRunDetailAsync` | DB, CA, R7, U22a, U24a | G+D | — |
| FR-014 | Parametreli deney senaryosu kaydı | UC-007 | ERD, DOM (servis yok) | Yalnızca entity ve tablo: `ExperimentScenario` | DB, KI | Y | Menü `Home/ComingSoon` sayfasına yönlenir. |
| FR-015 | Kayıtlı deneylerin aynı girdilerle yeniden çalıştırılması | UC-007 | SEQ | `OptimizationsController.Create/Execute` (tek sipariş) | R7, U22h, U23 | K | Senaryo bazlı değil. |
| FR-016 | Giriş ve çıkış | UC-008 | UC | `AccountController` | CA, U21 | G+D | — |
| FR-017 | Rol ve işlem yetkisine göre erişim | UC-008, UC-009 | UC, RT | `HasPermissionAttribute`, `PermissionPolicyProvider`, `PermissionAuthorizationHandler`, `PermissionCatalog` | KI, U21 | G | — |
| FR-018 | Kullanıcı hesapları ve rol atamaları | UC-009 | UC | `UsersController`, `RolesController` | CA, KI | G | — |
| FR-019 | Deney senaryolarının toplu çalıştırılması | UC-012 | UC (gerçekleştirilmedi) | — | KI | Y | — |
| FR-020 | Şablondan bağımsız yerleşim | UC-001 | ERD (`WarehouseTemplates`) | `WarehouseService` (şablon ilişkisi) | DB, KI | K | Şablon yönetimi yok. |
| FR-021 | Yerleşim güncelleme, silme, arşivleme | UC-010 | LSV | `WarehousesController`, `WarehouseService`, `WarehouseLayoutService` | KI | K | Arşivleme yok. |
| FR-022 | Kayıtta hücre, Depot ve toplama noktası doğrulaması | UC-010 | LSV | `WarehouseLayoutService.SaveLayoutAsync` | KI | G | — |
| FR-023 | Ürün ve nokta güncelleme, pasifleştirme | UC-011 | DOM | `ProductService`, `PickingLocationService` | KI | G | — |
| FR-024 | Sipariş düzenleme, kalem ekleme/çıkarma, iptal | UC-011 | ERD (`RowVersion`) | `OrderService`, `OrdersController.Edit` | R7, U25a/b | G | — |
| FR-025 | Kendi parolasını değiştirme | UC-008 | — | `AccountController.ChangePassword` | KI | G | — |
| FR-026 | Hesap etkin/pasif, parola sıfırlama | UC-009 | — | `UsersController` | KI | G | — |
| FR-027 | Rol ve rol–izin eşleştirmesi | UC-009 | UC | `RolesController.Permissions` | DB, KI | G | — |
| FR-028 | Yetkisiz erişimin reddi | UC-008, UC-009 | UC, RT | Sınıf düzeyinde `[Authorize]`, eylem düzeyinde `[HasPermission]` | KI, U21 | K | Yetkilendirme istisnası (aşağıya bakın). |
| FR-029 | Kayıtlı optimizasyonları listeleme ve yeniden görüntüleme | UC-005 | SEQ, RT | `OptimizationsController.Index/Details`, `GetRunDetailAsync` | CA, U16, U17 | G+D | — |
| FR-030 | Deney çalışma durumları | UC-012 | ERD, DOM (servis yok) | — | DB | Y | — |
| FR-031 | Senaryo ve tekrar bazında kayıt | UC-012 | ERD, DOM (servis yok) | — | DB | Y | — |
| FR-032 | CSV dışa aktarma | UC-013 | UC (gerçekleştirilmedi) | — | KI | Y | — |
| FR-033 | Yerleşim değişince geçersiz nokta bildirimi | UC-010 | LSV | `WarehouseLayoutService` (nokta koruma kuralı), `WarehouseGraphBuilder` BFS raporu, `Views/WarehouseLayouts/Graph.cshtml` | KI, R7, U27 | K | Erişilemez kalan noktalar kayıtta değil, yalnızca BFS raporunda görülür. |
| FR-034 | Aynı noktadaki ürünlerin tek ziyareti | UC-004 | CLS | `RouteOptimizationService.ExtractCanonicalUniqueStops` | R5, D14, R6, O03, CA | G+D | — |
| FR-035 | Boş veya tek noktalı siparişlerin kurallı işlenmesi | UC-004 | ACT | `RouteOptimizationService` (`InsufficientStops`), `OrderService` | R6, O01, O08, R5, D13 | G+D | — |
| FR-036 | Sonucun girdi verisinin değişmez kopyası | UC-004 | ERD (`InputSnapshotJson`), SEQ | `OptimizationPersistenceService`, `OptimizationSnapshotModels` | R7, U27 | G+D | — |

## Fonksiyonel olmayan gereksinimler

| ID | Gereksinim | Analiz | Tasarım | Gerçekleştirim | Doğrulama | Durum | Not |
|---|---|---|---|---|---|---|---|
| NFR-001 | Masaüstü tarayıcıda web tabanlı yapı | Rapor 1.2 | LAY, RT | `BBG.RouteOpt.WebUI` (ASP.NET Core MVC) | CA, U01, U19 | G+D | — |
| NFR-002 | Katmanlı mimari | Rapor 3.1 | LAY | 5 proje. `RolesController` doğrudan `RouteOptDbContext` kullanır; Infrastructure projesi boştur. | KI | K | — |
| NFR-003 | Algoritmaların arayüz ve veritabanından bağımsız test edilebilmesi | Rapor 3.1 | LAY, CLS | `BBG.RouteOpt.Application` (EF Core ve ASP.NET bağımlılığı yok) | R5, R6 | G+D | — |
| NFR-004 | SQL Server 2022'de kalıcılık | Rapor 3.2 | ERD | `RouteOptDbContext`, migration dosyaları | DB, R7 | G+D | — |
| NFR-005 | Aynı girdiyle tekrarlanabilir sonuç | Rapor 3.6 | CLS | Dijkstra, DP ve NN'deki deterministik eşitlik kuralları | R5, D09, DP06, R6, O06 | G+D | — |
| NFR-006 | Anlaşılır hata mesajları | Rapor 3.5 | ACT, LSV (hata dalları) | `ServiceResult`, `WarehouseGraphBuilder` doğrulama raporu | KI, R7 | G | — |
| NFR-007 | Hesaplama sürelerinin ölçümü ve gösterimi | Rapor 6.6 | — | `Stopwatch` (`CompareAll`), `ExecutionTimeMs` | R6, CA | G+D | — |
| NFR-008 | Otomatik testlerle sınanabilir geliştirme | Rapor 5.1 | — | Depoda kalıcı test projesi yok | KI, R5, R6, R7 | R | — |
| NFR-009 | Görsel ayırt edilebilirlik | Rapor 3.9 | Rapor Şekil 4.2, 4.7 | `Optimizations/Details.cshtml`, `WarehouseLayouts/Design.cshtml`, `Graph.cshtml` | CA, U12, U15, U28 | G+D | — |
| NFR-010 | Kod, veritabanı ve çalıştırma yönergelerinin sürüm kontrolü | Rapor Tablo 4.1 | — | Git, migration dosyaları | KI | K | 14.12.2026 değerlendirmesi korunur. Public GitHub deposu ve README teslim aşamasında hazırlanmıştır; bu, tarihsel durumu değiştirmez. |
| NFR-011 | Sunucu tarafında kimlik doğrulama ve yetkilendirme | Rapor 3.1 | RT, SEQ | ASP.NET Core Identity, `HasPermission` politikaları | KI, U21 | G | — |
| NFR-012 | Parolaların güvenli karması | Rapor 3.2 | — | ASP.NET Core Identity `PasswordHasher` | DB | G+D | Demo hesapları yalnızca yerel kullanım içindir. |
| NFR-013 | Çalıştırmanın parametre ve algoritma sürümüyle ilişkisi | Rapor 3.2 | ERD (`ParametersJson`), SEQ | `OptimizationRun.AlgorithmVersion`, `ParametersJson` | R7, U27, KI | K | Deney kayıtlarında yok. |

## Kullanım senaryoları

Aktörler, `PermissionCatalog` içindeki varsayılan rol izinlerinden doğrulanmıştır.

- **UC-004** (`Optimizations.Execute`): Admin, WarehouseManager, Researcher.
- **UC-005** (`Optimizations.View`): Admin, WarehouseManager, Researcher, Viewer.
- **Picker** rolü iki izne de sahip değildir.

| ID | Kullanım senaryosu | Analiz | Tasarım | Gerçekleştirim | Doğrulama | Durum | Not |
|---|---|---|---|---|---|---|---|
| UC-001 | Depo yerleşimi oluşturma | Tablo 2.4 | UC, LSV | `WarehousesController`, `WarehouseLayoutsController` | KI, U30 | G | — |
| UC-002 | Ürün ve toplama noktası tanımlama | Tablo 2.4 | UC, DOM | `ProductsController`, `PickingLocationsController` | DB, KI | G | — |
| UC-003 | Sipariş oluşturma | Tablo 2.4 | UC, DOM | `OrdersController.Create` | DB, KI | G | — |
| UC-004 | Sipariş için rota hesaplama | Tablo 2.4 | UC, SEQ, ACT, RT | `OptimizationsController.Execute` | DB, R7, U20, U22, U24 | G+D | Aktörler: Depo Yöneticisi, Araştırmacı, Sistem Yöneticisi. |
| UC-005 | Optimizasyon sonuçlarını karşılaştırma | Tablo 2.4 | UC, SEQ | `OptimizationsController.Index/Details` | CA, U05, U11 | G+D | Aktörler: Depo Yöneticisi, Araştırmacı, Görüntüleyici, Sistem Yöneticisi. |
| UC-006 | Depo haritasında güzergâh görüntüleme | Tablo 2.4 | UC, RT | `Optimizations/Details.cshtml` | CA, KI, U11, U15, U21 | K | Picker rolünde `Optimizations.View` izni yok. |
| UC-007 | Deney senaryosu çalıştırma | Tablo 2.4 | UC (gerçekleştirilmedi) | `Home/ComingSoon` | DB | Y | — |
| UC-008 | Sisteme giriş ve çıkış | Tablo 2.4 | UC | `AccountController` | CA, U21 | G+D | — |
| UC-009 | Kullanıcı ve rol yönetimi | Tablo 2.4 | UC | `UsersController`, `RolesController` | CA, KI | G | — |
| UC-010 | Depo yerleşimi düzenleme ve doğrulama | Tablo 2.4 | UC, LSV | `WarehouseLayoutService.SaveLayoutAsync`, `WarehouseGraphService` | KI, R7, U25d | G | — |
| UC-011 | Ürün ve sipariş güncelleme | Tablo 2.4 | UC | `ProductService`, `OrderService` | R7, U25a/b | G | — |
| UC-012 | Kayıtlı deneyleri toplu çalıştırma ve inceleme | Tablo 2.4 | UC (gerçekleştirilmedi) | — | KI | Y | — |
| UC-013 | Sonuçları dışa aktarma | Tablo 2.4 | UC (gerçekleştirilmedi) | — | KI | Y | — |

## İş kuralları

| ID | Kural | Analiz | Tasarım | Gerçekleştirim | Doğrulama | Durum | Not |
|---|---|---|---|---|---|---|---|
| BR-001 | Raf hücreleri graf düğümü olamaz | Rapor 3.4 | CLS | `WarehouseGraphBuilder` | R5, D18 | G+D | — |
| BR-002 | Yalnız yatay/dikey komşuluk | Rapor 3.4 | CLS | `WarehouseGraphBuilder` | R5, D18, D16 | G+D | — |
| BR-003 | Başlangıç/bitiş noktası yürünebilir | Rapor 3.4 | ACT (graf doğrulama), LSV | `WarehouseGraphBuilder`, `WarehouseLayoutService` | R5, D18, R6, O09 | G+D | — |
| BR-004 | Ürünün başlangıçtan erişilebilir sabit noktası | Rapor 4.2 | ERD | `WarehouseAccessibilityValidator`, `ProductService` | R5, D18, KI | G | — |
| BR-005 | Aynı noktadaki ürünler tek ziyaret | Rapor 3.8 | CLS | `ExtractCanonicalUniqueStops` | R5, D14, R6, O03, CA | G+D | — |
| BR-006 | Rota başlangıçta başlar ve biter | Rapor 1.1 | ACT, CLS | `DynamicProgrammingRouteEvaluator` | R6, O09, O10, R5, D17 | G+D | — |
| BR-007 | Negatif kenar ağırlığı yok | Rapor 3.4 | CLS | `GraphEdge`, `DijkstraShortestPathService` | R5, D08 | G+D | — |
| BR-008 | 2-opt sonucu NN'den uzun olamaz | Rapor 3.8 | ACT | `RunTwoOpt` (kabul eşiği) | R6, O13, O14, O17, DB | G+D | — |
| BR-009 | Tüm yöntemler aynı model ve matrisle | Rapor 3.6 | CLS, SEQ, ACT | `CompareAll` (matris bir kez) | R6, O24 | G+D | — |
| BR-010 | Erişilemeyen nokta varken eksik rota başarılı sayılmaz | Rapor 3.5 | ACT | `DynamicProgrammingRouteEvaluator` (`IsFeasible = false`), `OptimizationPersistenceService` | R5, D05, DP07, DP11, R6 | G+D | Uygulanamaz bir sonuç tüm çalıştırmanın kaydını engeller. |
| BR-011 | Her yerleşimde tek Depot | Rapor 4.1 | LSV | `WarehouseLayoutService.SaveLayoutAsync`, `WarehouseGraphBuilder` | DB, KI, D18 | G+D | — |
| BR-012 | Toplama noktası koridorda ve erişilebilir | Rapor 4.2 | ERD | Nokta raf hücresindedir, yaklaşım düğümünden erişilir | R5, D15, KI | R | Kural metni revize edilmeli. |
| BR-013 | Yerleşim değişince graf ve matris yeniden hesaplanır | Rapor 4.1 | SEQ | Her çalıştırmada `Build` ve matris; kilit altında imza kontrolü | R7, U25d, KI | G | — |
| BR-014 | Eşit uzaklıkta deterministik seçim | Rapor 3.6 | — | Dijkstra, DP ve NN eşitlik kuralları | R5, D09, DP06, R6, O06 | G+D | — |
| BR-015 | Kalemlerin başlangıç sırası korunur | Rapor 4.3 | ERD (`InitialSequence`) | `EvaluateBaseline` | R6, O11 | G+D | — |
| BR-016 | Tamamlanmış sonuçlar sonraki değişikliklerden etkilenmez | Rapor 3.2 | ERD, SEQ | Snapshot (`InputSnapshotJson`) | R7, U27 | R | Kural "optimizasyon çalıştırması" için yazılmalı. |
| BR-017 | Yetkisiz işlemler sunucuda reddedilir | Rapor 3.1 | RT, SEQ | `HasPermission` | KI, U21 | G | Yetkilendirme istisnası (aşağıya bakın). |
| BR-018 | Toplu deneyde hata izolasyonu | — | — | — | KI | Y | Toplu deney yok. |

## Yetkilendirme istisnası (FR-028 ve BR-017)

Tüm controller'lar sınıf düzeyinde `[Authorize]` ile korunur; işlem izinleri eylem düzeyinde `[HasPermission]` ile denetlenir. Aşağıdaki üç AJAX GET uç noktası yalnızca oturum açmış olmayı gerektirir ve ayrıca işlem izni denetimi yapmaz:

- `OrdersController.GetProductsByWarehouse`
- `OrdersController.GetNextOrderNumber`
- `ProductsController.GetLocationsByWarehouse`

Bu nedenle FR-028 **K** olarak işaretlenmiştir. BR-017, veri değiştiren işlemler için gerçekleştirilmiştir (**G**); yukarıdaki salt okuma uç noktaları bu kuralın istisnasıdır. Yetkilendirme kodu bu belge kapsamında değiştirilmemiştir.

## Sayısal özet

| Durum | FR | NFR | UC | BR | Toplam |
|---|---:|---:|---:|---:|---:|
| G+D | 16 | 7 | 3 | 12 | 38 |
| G | 10 | 2 | 6 | 3 | 21 |
| K | 5 | 3 | 1 | 0 | 9 |
| Y | 5 | 0 | 3 | 1 | 9 |
| R | 0 | 1 | 0 | 2 | 3 |
| **Toplam** | 36 | 13 | 13 | 18 | **80** |

- Gerçekleştirim oranı: 59 / 80 = %73,75.
- Bağımsız doğrulama oranı: 38 / 80 = %47,50.
