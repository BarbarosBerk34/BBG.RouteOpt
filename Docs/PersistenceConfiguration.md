# RouteOpt — Kalıcılık ve EF Core Konfigürasyonu (Persistence Configuration)

Bu doküman, RouteOpt projesinde yer alan Entity Framework Core konfigürasyonlarını, veri tabanı kısıtlarını (constraints), indeksleri, silme davranışlarını (`DeleteBehavior`) ve DbContext tasarımını açıklamaktadır.

---

## 1. DbContext ve Konfigürasyon Yapısı

- **Tekil DbContext**: ASP.NET Core Identity tabloları ile uygulama domain entity'leri tek bir `RouteOptDbContext` üzerinde birleştirilmiştir.
- **Konfigürasyon Ayrımı**: Her domain entity'si için ayrı bir `IEntityTypeConfiguration<T>` sınıfı `BBG.RouteOpt.Persistence.Configurations` klasörü altında oluşturulmuştur.
- **Otomatik Tarama**: `RouteOptDbContext.OnModelCreating` metodunda `builder.ApplyConfigurationsFromAssembly(typeof(RouteOptDbContext).Assembly)` çağrısıyla tüm konfigürasyonlar otomatik olarak yüklenir.

---

## 2. İndeksler ve Benzersizlik Kısıtları (Unique Constraints)

Veri tutarlılığını sağlamak ve sorgu performansını optimize etmek amacıyla aşağıdaki indeksler ve kısıtlar tanımlanmıştır:

| Entity | İndeks Alanları | Türü | Kural ve Amaç |
| :--- | :--- | :--- | :--- |
| `WarehouseTemplate` | `Code` | **Unique** | Şablon kodunun sistem genelinde tekilliği. |
| `Warehouse` | `Code` | **Unique** | Depo kodunun sistem genelinde tekilliği. |
| `WarehouseCell` | `(WarehouseId, Row, Column)` | **Unique** | **Kural:** Aynı depo içerisinde satır ve sütun koordinatlarının çakışmaması ve benzersizliği. |
| `PickingLocation` | `(WarehouseId, LocationCode)`| **Unique** | Aynı depo içerisinde adres kodunun benzersizliği. |
| `Product` | `(WarehouseId, Sku)` | **Unique** | **FR-003, BR-004:** Aynı depoda ürün stok kodunun (SKU) benzersizliği. |
| `Product` | `PickingLocationId` | Standart | Ürünün toplama noktasına göre hızlı sorgulanması. |
| `Order` | `OrderNumber` | **Unique** | Sipariş numarasının benzersizliği. |
| `Order` | `Status`, `WarehouseId`, `CompletedByUserId` | Standart | Durum, depo ve tamamlayan kullanıcı bazlı filtreleme performansı. |
| `OrderLine` | `(OrderId, InitialSequence)` | **Unique** | **BR-015:** Sipariş kalemlerinin orijinal geliş sırasını (Baseline) korumak ve sıra çakışmasını engellemek. |
| `OrderLine` | `(OrderId, ProductId, PickingLocationId)` | Standart | Sipariş kalemi arama ve doğrulama performansı. |
| `OptimizationRun` | `OrderId`, `WarehouseId`, `ExecutedAt`, `Status` | Standart | Geçmiş optimizasyonları tarih ve siparişe göre listeleme. |
| `OptimizationResult` | `(OptimizationRunId, AlgorithmType)` | **Unique** | **Kural:** Bir optimizasyon çalıştırmasında aynı algoritmanın (InitialOrder, NN, NN+2Opt) yalnızca bir kez yer alması. |
| `ExperimentScenario`| `Name`, `WarehouseId`, `WarehouseTemplateId` | Standart | Senaryo filtreleme ve arama performansı. |
| `ExperimentRun` | `(ExperimentScenarioId, RunNumber)` | **Unique** | **FR-015:** Bir senaryoya ait iterasyon / çalıştırma numarasının tekilliği. |
| `ExperimentRun` | `ExecutedAt`, `Status` | Standart | Başarılı/başarısız çalıştırmaları ve tarihleri sorgulama performansı. |
| `ExperimentResult` | `(ExperimentRunId, AlgorithmType)` | **Unique** | **Kural:** Bir deney çalıştırmasında her bir algoritma türünün tekil sonuç üretmesi. |

---

## 3. Silme Davranışları (DeleteBehavior) ve Veri Bütünlüğü

Sistemin geçmiş akademik sonuçları ve denetim kayıtlarını kaybetmemesi için silme davranışları yapılandırılmıştır:

```mermaid
flowchart TD
    subgraph Fiziksel Depo Hiyerarşisi
        W[Warehouse] -->|Cascade| WC[WarehouseCell]
        W -->|Restrict| PL[PickingLocation]
        W -->|Restrict| P[Product]
        WC -->|Restrict| PL
        PL -->|Restrict| P
    end

    subgraph Sipariş ve Toplama
        W -->|Restrict| O[Order]
        O -->|Cascade| OL[OrderLine]
        P -->|Restrict| OL
        PL -->|Restrict| OL
    end

    subgraph Optimizasyon ve Deney Kayıtları
        O -->|Restrict - BR-021| ORun[OptimizationRun]
        W -->|Restrict| ORun
        ORun -->|Cascade| ORes[OptimizationResult]

        W -->|Restrict| ESc[ExperimentScenario]
        ESc -->|Restrict - BR-016| ERun[ExperimentRun]
        ERun -->|Cascade| ERes[ExperimentResult]
    end
```

### 3.1. Restrict Kuralları
- **`PickingLocation` -> `Product`**: Bir toplama noktasında ürünler varken lokasyon silinemez. Ürün silindiğinde ise lokasyon silinmez.
- **`Order` -> `OptimizationRun`**: Analiz kuralı (BR-021) gereği bir sipariş silinse dahi, geçmişte yürütülmüş optimizasyon çalıştırmaları, mesafe hesapları ve rota geçmişi silinmez.
- **`ExperimentScenario` -> `ExperimentRun`**: Bir deney senaryosu, geçmişte yürütülmüş başarılı veya başarısız iterasyon kayıtları varken silinemez (BR-016).
- **`Warehouse` -> `Order`, `OptimizationRun`, `PickingLocation`, `Product`**: İçerisinde operasyonel veri, ürün veya rota geçmişi barındıran bir depo doğrudan silinemez.
- **`Product` -> `OrderLine` & `PickingLocation` -> `OrderLine`**: Geçmiş sipariş satırlarında yer alan ürünler ve toplama durakları silinemez (veri bütünlüğü).

### 3.2. SetNull Kuralları
- **`WarehouseTemplate` -> `Warehouse` & `ExperimentScenario`**: Şablon silindiğinde, şablondan türetilmiş faal depo veya senaryolar varlığını sürdürür.

### 3.3. Cascade Kuralları
- **`Order` -> `OrderLine`**: Sipariş silindiğinde sipariş kalemleri aggregate mantığı gereği birlikte silinir.
- **`Warehouse` -> `WarehouseCell`**: Depo silindiğinde ızgara hücreleri birlikte silinir.
- **`OptimizationRun` -> `OptimizationResult`**: Çalıştırma silindiğinde o çalıştırmaya ait algoritma sonuçları birlikte silinir.
- **`ExperimentRun` -> `ExperimentResult`**: Deney iterasyonu silindiğinde o iterasyonun sonuçları birlikte silinir.

---

## 4. Eş Zamanlılık ve Satır Sürümü (RowVersion)

- `Order` entity'sinde `builder.Property(o => o.RowVersion).IsRowVersion()` yapılandırması kullanılmıştır.
- Bu yapılandırma SQL Server üzerinde `rowversion` sütunu oluşturur.
- Eş zamanlı iki istek aynı siparişi toplamaya almaya veya güncellemeye çalıştığında ikinci istek `DbUpdateConcurrencyException` hatası alır.
- Böylece BR-019 kuralı ("Bir sipariş aynı anda yalnızca bir aktif toplama işlemine sahip olabilir") veritabanı eş zamanlılığı düzeyinde tam olarak garanti edilir.

---

## 5. Tip Dönüşümleri ve SQL Server Uyumluluğu

1. **Enum Alanları**:
   Tüm enum alanları veri tabanında tamsayı (`int`) olarak saklanır (`HasConversion<int>()`).
   - `WarehouseCell.CellType`
   - `PickingLocation.Side`
   - `Order.Status`
   - `OptimizationRun.Status`
   - `OptimizationResult.AlgorithmType`
   - `ExperimentRun.Status`
   - `ExperimentResult.AlgorithmType`

2. **JSON ve Metin Alanları**:
   Tekrarlanabilirlik parametreleri, girdi snapshot'ları ve rota güzergâhları SQL Server'da `nvarchar(max)` olarak saklanır:
   - `WarehouseTemplate.LayoutConfigJson`
   - `OptimizationRun.InputSnapshotJson`, `ParametersJson`
   - `OptimizationResult.VisitSequenceJson`, `RoutePathJson`
   - `ExperimentScenario.ParametersJson`
   - `ExperimentRun.InputSnapshotJson`
   - `ExperimentResult.VisitSequenceJson`, `RoutePathJson`, `MetricsJson`

3. **String Uzunlukları (Max Length)**:
   - Kod alanları (`Code`, `Sku`, `OrderNumber`, `LocationCode`): 50 karakter
   - İsim alanları (`Name`): 150 karakter
   - Açıklama alanları (`Description`, `Notes`): 500 karakter
   - Hata mesajları (`ErrorMessage`): 1000 karakter
   - Denetim kullanıcı alanları (`CreatedBy`, `UpdatedBy`): 100 karakter
