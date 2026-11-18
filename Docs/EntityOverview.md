# RouteOpt — Entity Genel Bakış (Entity Overview)

Bu doküman, RouteOpt akademik rota optimizasyon sisteminin Domain katmanında tanımlanan entity'lerin amacını, alanlarını ve tiplerini detaylandırır.

Tüm temel entity'ler `BaseEntity` sınıfından türetilmiştir ve birincil anahtar (Primary Key) olarak `Guid` tipini kullanır. Domain katmanı ASP.NET Core Identity veya Entity Framework Core paketlerine doğrudan bağımlılık içermez.

---

## 1. Temel Sınıf ve Ortak Alanlar (BaseEntity)

Tüm domain entity'leri denetim (audit) ve kimlik alanlarını ortak bir yapı üzerinden miras alır:

| Alan Adı | Veri Tipi | Zorunlu mu? | Açıklama |
| :--- | :--- | :--- | :--- |
| `Id` | `Guid` | Evet | Varlığın evrensel tekil kimlik numarası (varsayılan: `Guid.NewGuid()`). |
| `CreatedAt` | `DateTime` | Evet | Kaydın oluşturulma zaman damgası (UTC). |
| `CreatedBy` | `string?` | Hayır | Kaydı oluşturan kullanıcı veya sistem bileşeni. |
| `UpdatedAt` | `DateTime?` | Hayır | Kaydın son güncellenme zaman damgası (UTC). |
| `UpdatedBy` | `string?` | Hayır | Kaydı son güncelleyen kullanıcı veya sistem bileşeni. |

---

## 2. Numaralandırmalar (Domain Enums)

Domain mantığında durum ve tip alanları aşağıdaki enum yapılarıyla temsil edilir (veri tabanında `int` olarak saklanır):

- **`WarehouseCellType`**: `Walkway = 1` (Koridor/Yürüme yolu), `StorageRack = 2` (Depolama rafı), `Obstacle = 3` (Engel/Duvar/Kolon), `Depot = 4` (Giriş-Çıkış/Başlangıç ve bitiş istasyonu - BR-011), `PackingStation = 5` (Paketleme istasyonu).
- **`LocationSide`**: `None = 0` (Yönsüz), `Left = 1` (Koridorun sol rafı), `Right = 2` (Koridorun sağ rafı).
- **`OrderStatus`**: `Ready = 1` (Toplamaya hazır), `InProgress = 2` (Toplama aşamasında), `Completed = 3` (Tamamlandı), `Cancelled = 4` (İptal edildi).
- **`OptimizationStatus`**: `Pending = 1` (Beklemede), `Running = 2` (Hesaplanıyor), `Completed = 3` (Tamamlandı), `Failed = 4` (Başarısız).
- **`RoutingAlgorithmType`**: `InitialOrder = 1` (Başlangıç sipariş geliş sırası / Baseline), `NearestNeighbor = 2` (En Yakın Komşu / NN), `NearestNeighbor2Opt = 3` (En Yakın Komşu + 2-opt yerel arama).
- **`ExperimentRunStatus`**: `Pending = 1` (Beklemede), `Running = 2` (Yürütülüyor), `Success = 3` (Başarılı), `Failed = 4` (Başarısız).

---

## 3. Domain Entity Tanımları

### 3.1. WarehouseTemplate
Akademik literatürdeki standart yerleşimleri (örn. çift koridorlu, enine koridorlu depo modelleri) veya tekrar kullanılabilir depo şablonlarını temsil eder.

| Alan Adı | Veri Tipi | Nullable | Açıklama |
| :--- | :--- | :--- | :--- |
| `Code` | `string` | Hayır | Şablon tekil kodu (örn. `TMPL-2AISLE-STD`, max 50). |
| `Name` | `string` | Hayır | Şablon adı (max 150). |
| `Description` | `string?` | Evet | Şablon açıklaması (max 500). |
| `RowCount` | `int` | Hayır | Izgara satır sayısı. |
| `ColumnCount` | `int` | Hayır | Izgara sütun sayısı. |
| `AisleWidth` | `double` | Hayır | Koridor genişliği (metre). |
| `CellWidth` | `double` | Hayır | Hücre genişliği (metre). |
| `CellLength` | `double` | Hayır | Hücre uzunluğu (metre). |
| `LayoutConfigJson`| `string?` | Evet | Ek topoloji veya engel haritası konfigürasyonu (JSON). |
| `IsActive` | `bool` | Hayır | Şablonun aktiflik durumu. |

### 3.2. Warehouse
Fiziksel depoyu veya simülasyon ortamındaki operasyonel depo örneğini temsil eder.

| Alan Adı | Veri Tipi | Nullable | Açıklama |
| :--- | :--- | :--- | :--- |
| `WarehouseTemplateId` | `Guid?` | Evet | Türetildiği şablon kimliği (opsiyonel). |
| `Code` | `string` | Hayır | Depo tekil kodu (örn. `WH-01`, max 50). |
| `Name` | `string` | Hayır | Depo adı (max 150). |
| `Description` | `string?` | Evet | Depo açıklaması (max 500). |
| `RowCount` | `int` | Hayır | Satır sayısı. |
| `ColumnCount` | `int` | Hayır | Sütun sayısı. |
| `Width` | `double` | Hayır | Toplam depo genişliği (metre). |
| `Length` | `double` | Hayır | Toplam depo uzunluğu (metre). |
| `IsActive` | `bool` | Hayır | Deponun aktiflik durumu. |

### 3.3. WarehouseCell
Depo ızgara sistemindeki her bir ayrık 2D koordinat hücresini temsil eder.

| Alan Adı | Veri Tipi | Nullable | Açıklama |
| :--- | :--- | :--- | :--- |
| `WarehouseId` | `Guid` | Hayır | Hücrenin ait olduğu depo kimliği. |
| `Row` | `int` | Hayır | Satır koordinatı (0..RowCount-1). |
| `Column` | `int` | Hayır | Sütun koordinatı (0..ColumnCount-1). |
| `CellType` | `WarehouseCellType` | Hayır | Hücre tipi (Walkway, StorageRack, Obstacle, Depot, PackingStation). |
| `XCoordinate` | `double` | Hayır | Metrik sistemdeki mutlak X ekseni konumu. |
| `YCoordinate` | `double` | Hayır | Metrik sistemdeki mutlak Y ekseni konumu. |
| `IsAccessible` | `bool` | Hayır | Toplayıcının bu hücreden geçip geçemeyeceği. |
| `AisleNumber` | `int?` | Evet | Koridor hücreleri için koridor indeksi. |

### 3.4. PickingLocation
Toplayıcının fiziksel olarak durup ürünü raftan aldığı adresi temsil eder. Hücre seviyesinde bir `WarehouseCell`'e bağlıdır.

| Alan Adı | Veri Tipi | Nullable | Açıklama |
| :--- | :--- | :--- | :--- |
| `WarehouseId` | `Guid` | Hayır | Bağlı olduğu depo kimliği. |
| `WarehouseCellId` | `Guid` | Hayır | Fiziksel olarak bulunduğu ızgara hücresi. |
| `LocationCode` | `string` | Hayır | Adres kodu (örn. `A01-R02-S03`, max 50). |
| `Aisle` | `string?` | Evet | Koridor kodu (max 20). |
| `Rack` | `string?` | Evet | Raf grubu kodu (max 20). |
| `Shelf` | `string?` | Evet | Raf katı kodu (max 20). |
| `Position` | `string?` | Evet | Göz pozisyonu (max 20). |
| `Side` | `LocationSide` | Hayır | Koridora göre yön (Left, Right, None). |
| `IsActive` | `bool` | Hayır | Lokasyonun kullanılabilirlik durumu. |

> **Önemli (FR-003, BR-004, BR-005):** Bir `PickingLocation` birden fazla `Product` içerebilir (`ICollection<Product> Products`). Aynı lokasyondaki birden fazla ürün rota üzerinde tek durak noktası olarak hesaplanır.

### 3.5. Product
Siparişe konu olan ve depoda tam olarak bir sabit toplama noktasında stoklanan ticari/fiziksel mal varlığıdır (SKU).

| Alan Adı | Veri Tipi | Nullable | Açıklama |
| :--- | :--- | :--- | :--- |
| `WarehouseId` | `Guid` | Hayır | Ürünün bulunduğu depo kimliği. |
| `PickingLocationId` | `Guid` | Hayır | **FR-003, BR-004:** Ürünün depodaki tek ve sabit toplama noktası. |
| `Sku` | `string` | Hayır | Benzersiz stok kodu (depo bazında tekil, max 50). |
| `Name` | `string` | Hayır | Ürün adı (max 150). |
| `Barcode` | `string?` | Evet | Barkod bilgisi (max 50). |
| `Description` | `string?` | Evet | Ürün açıklaması (max 500). |
| `Category` | `string?` | Evet | Kategori sınıflandırması (max 100). |
| `Weight` | `double` | Hayır | Ağırlık (kg). |
| `Volume` | `double` | Hayır | Hacim (m³). |
| `Width` | `double` | Hayır | Genişlik (cm). |
| `Height` | `double` | Hayır | Yükseklik (cm). |
| `Depth` | `double` | Hayır | Derinlik (cm). |
| `IsActive` | `bool` | Hayır | Aktiflik durumu. |

### 3.6. Order
Toplama emrini ve sipariş yaşam döngüsünü temsil eder.

| Alan Adı | Veri Tipi | Nullable | Açıklama |
| :--- | :--- | :--- | :--- |
| `WarehouseId` | `Guid` | Hayır | Siparişin toplanacağı depo. |
| `OrderNumber` | `string` | Hayır | Benzersiz sipariş numarası (max 50). |
| `Status` | `OrderStatus` | Hayır | Sipariş durumu (`Ready`, `InProgress`, `Completed`, `Cancelled`). |
| `Priority` | `int` | Hayır | Öncelik derecesi (1=Normal, 2=Yüksek, 3=Acil). |
| `OrderDate` | `DateTime` | Hayır | Sipariş oluşturulma tarihi. |
| `PickingStartedAt` | `DateTime?` | Evet | Toplama işleminin başladığı an. |
| `PickingCompletedAt` | `DateTime?` | Evet | Toplama işleminin tamamlandığı an. |
| `CompletedByUserId` | `Guid?` | Evet | Siparişi tamamlayan kullanıcının kimliği (Identity bağımsız Guid). |
| `RowVersion` | `byte[]?` | Evet | Eş zamanlı işlem çakışmalarını veri tabanı seviyesinde önlemek için satır sürüm damgası. |
| `Notes` | `string?` | Evet | Sipariş notları / iptal açıklaması (max 500). |

> **Personel Atama Kapsam Dışı:** Son tasarım kararına göre personel atama sistemi geliştirilmeyecektir. Bu nedenle `AssignedPickerId` alanı modelden kaldırılmıştır. Toplayıcıların yetkili olduğu rotaları görüntülemesi, kullanıcı bazlı sahiplik üzerinden değil, rol ve işlem bazlı yetkilendirme ile Application/WebUI katmanında yönetilecektir.

### 3.7. OrderLine
Sipariş içerisindeki ürün kalemini ve ürünün toplanacağı hedef lokasyonu temsil eder.

| Alan Adı | Veri Tipi | Nullable | Açıklama |
| :--- | :--- | :--- | :--- |
| `OrderId` | `Guid` | Hayır | Ait olduğu sipariş. |
| `ProductId` | `Guid` | Hayır | Toplanacak ürün. |
| `PickingLocationId` | `Guid` | Hayır | Sipariş anında ürünün dondurulan toplama lokasyonu. |
| `Quantity` | `int` | Hayır | Toplanacak adet. |
| `InitialSequence` | `int` | Hayır | **BR-015:** Siparişin orijinal geliş sırası (1, 2, 3..). |
| `IsPicked` | `bool` | Hayır | Ürünün toplanıp toplanmadığı. |
| `PickedAt` | `DateTime?` | Evet | Ürünün raftan alındığı zaman damgası. |

### 3.8. OptimizationRun
Bir sipariş veya lokasyon kümesi için tetiklenen rota optimizasyon çalıştırmasıdır.

| Alan Adı | Veri Tipi | Nullable | Açıklama |
| :--- | :--- | :--- | :--- |
| `OrderId` | `Guid?` | Evet | Optimizasyonun yapıldığı sipariş (varsa). |
| `WarehouseId` | `Guid` | Hayır | Optimizasyonun gerçekleştiği depo. |
| `RunNumber` | `int` | Hayır | Sipariş bazında çalıştırma sıra numarası (1, 2, 3...). |
| `ExecutedAt` | `DateTime` | Hayır | Çalıştırma zamanı. |
| `Status` | `OptimizationStatus` | Hayır | Çalıştırma durumu (`Pending`, `Running`, `Completed`, `Failed`). |
| `AlgorithmVersion`| `string` | Hayır | **FR-036:** Çalıştırılan algoritma sürümü (max 50). |
| `InputSnapshotJson`| `string` | Hayır | **FR-036, BR-016:** Hesaplama anındaki lokasyon ve koordinat verilerinin dondurulmuş JSON hali. |
| `ParametersJson` | `string?` | Evet | Algoritma parametreleri (maks. iterasyon vb.). |
| `ErrorMessage` | `string?` | Evet | Hata oluştuysa detaylı hata mesajı (max 1000). |
| `ExecutedByUserId`| `Guid?` | Evet | Çalıştırmayı tetikleyen kullanıcı kimliği. |

### 3.9. OptimizationResult
Bir çalıştırmada tek bir algoritmanın (Başlangıç Sırası, NN, NN+2-Opt) elde ettiği mesafe ve güzergâh çıktısıdır.

| Alan Adı | Veri Tipi | Nullable | Açıklama |
| :--- | :--- | :--- | :--- |
| `OptimizationRunId` | `Guid` | Hayır | Bağlı olduğu çalıştırma. |
| `AlgorithmType` | `RoutingAlgorithmType`| Hayır | Değerlendirilen algoritma türü. |
| `TotalDistance` | `double` | Hayır | Toplam rota mesafesi (metre). |
| `ExecutionTimeMs` | `double` | Hayır | Algoritmanın çözüm süresi (milisaniye). |
| `VisitSequenceJson` | `string` | Hayır | Durakların ziyaret sırası (JSON dizi). |
| `RoutePathJson` | `string` | Hayır | Hücresel hareket güzergâhı ve koordinatlar (JSON dizi). |
| `IsFeasible` | `bool` | Hayır | Rotanın uygulanabilir olup olmadığı. |
| `IsBestResult` | `bool` | Hayır | Bu çalıştırmadaki en kısa rota olup olmadığı. |
| `ImprovementOverInitialPercentage` | `double?` | Evet | Başlangıç sırasına göre iyileşme oranı (%). |

### 3.10. ExperimentScenario
Akademik deney ve kıyaslama (benchmarking) senaryo tanımıdır.

| Alan Adı | Veri Tipi | Nullable | Açıklama |
| :--- | :--- | :--- | :--- |
| `Name` | `string` | Hayır | Senaryo adı (max 150). |
| `Description` | `string?` | Evet | Senaryo amacı ve hipotezi (max 500). |
| `WarehouseId` | `Guid?` | Evet | Bağlı olduğu fiziksel depo (varsa). |
| `WarehouseTemplateId` | `Guid?` | Evet | Bağlı olduğu standart şablon (varsa). |
| `OrderCount` | `int` | Hayır | Senaryodaki sentetik sipariş adedi. |
| `ItemsPerOrder` | `int` | Hayır | Sipariş başına kalem sayısı. |
| `Seed` | `int?` | Evet | **FR-015:** Tekrarlanabilirlik için pseudo-random tohumu. |
| `ParametersJson` | `string` | Hayır | Deney parametreleri (ürün dağılımı, koridor kuralları vb. JSON). |
| `IsActive` | `bool` | Hayır | Senaryonun aktif olup olmadığı. |

### 3.11. ExperimentRun
Bir deney senaryosunun tekil bir tekrarını / iterasyonunu temsil eder.

| Alan Adı | Veri Tipi | Nullable | Açıklama |
| :--- | :--- | :--- | :--- |
| `ExperimentScenarioId` | `Guid` | Hayır | Bağlı olduğu senaryo. |
| `RunNumber` | `int` | Hayır | Tekrar numarası (örn. 1..100). |
| `ExecutedAt` | `DateTime` | Hayır | İterasyonun yürütülme tarihi. |
| `Status` | `ExperimentRunStatus` | Hayır | İterasyon durumu (`Pending`, `Running`, `Success`, `Failed`). |
| `ExecutionDurationMs` | `double` | Hayır | İterasyonun toplam süresi (ms). |
| `AlgorithmVersion` | `string` | Hayır | **FR-036:** Yürütülen algoritma sürümü (max 50). |
| `InputSnapshotJson` | `string` | Hayır | **FR-015, BR-016:** İterasyonda kullanılan sentetik verinin tam JSON snapshot'ı. |
| `ErrorMessage` | `string?` | Evet | Başarısız çalıştırmada hata mesajı (max 1000). |
| `ExecutedByUserId` | `Guid?` | Evet | İterasyonu yürüten araştırmacı kimliği. |

### 3.12. ExperimentResult
Bir deney iterasyonunda her bir algoritmanın ürettiği nihai performans çıktısıdır.

| Alan Adı | Veri Tipi | Nullable | Açıklama |
| :--- | :--- | :--- | :--- |
| `ExperimentRunId` | `Guid` | Hayır | Bağlı olduğu deney çalıştırması. |
| `AlgorithmType` | `RoutingAlgorithmType`| Hayır | Algoritma türü (InitialOrder, NN, NN+2Opt). |
| `TotalDistance` | `double` | Hayır | Hesaplanan rota mesafesi (metre). |
| `ExecutionTimeMs` | `double` | Hayır | Algoritma çalışma süresi (ms). |
| `ImprovementPercentage` | `double?` | Evet | Başlangıç sırasına göre iyileşme oranı (%). |
| `VisitSequenceJson` | `string` | Hayır | Ziyaret sırası (JSON). |
| `RoutePathJson` | `string` | Hayır | Detaylı koordinat güzergâhı (JSON). |
| `MetricsJson` | `string?` | Evet | Akademik ek metrikler (dönüşler, koridor geçişleri vb. JSON). |
