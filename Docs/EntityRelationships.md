# RouteOpt — Entity İlişkileri ve Kardinalite (Entity Relationships)

Bu doküman, RouteOpt sistemindeki 12 domain entity'sinin birbiriyle olan ilişkilerini, kardinalitelerini, yabancı anahtar (Foreign Key) alanlarını, silme davranışlarını (`DeleteBehavior`) ve veritabanı seviyesinde kısıtlanamayan kuralları tanımlar.

---

## 1. İlişki Özeti ve Kardinalite Tablosu

| Ana Varlık (Principal) | Bağımlı Varlık (Dependent) | Yabancı Anahtar (FK) | Kardinalite | OnDelete Davranışı | Açıklama |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `WarehouseTemplate` | `Warehouse` | `WarehouseTemplateId` | 1 : N (Opsiyonel) | `SetNull` | Şablon silinse dahi depolanan fiziksel depo silinmez, şablon bağlantısı boşa çıkar. |
| `WarehouseTemplate` | `ExperimentScenario` | `WarehouseTemplateId` | 1 : N (Opsiyonel) | `SetNull` | Şablon silindiğinde deney senaryosunun şablon referansı sıfırlanır. |
| `Warehouse` | `WarehouseCell` | `WarehouseId` | 1 : N (Zorunlu) | `Cascade` | Depo silindiğinde depoya ait ızgara hücreleri de silinir. |
| `Warehouse` | `PickingLocation` | `WarehouseId` | 1 : N (Zorunlu) | `Restrict` | İçerisinde adres tanımlı olan bir depo doğrudan silinemez. |
| `Warehouse` | `Product` | `WarehouseId` | 1 : N (Zorunlu) | `Restrict` | İçerisinde ürün kayıtları barındıran depo silinemez. |
| `Warehouse` | `Order` | `WarehouseId` | 1 : N (Zorunlu) | `Restrict` | İçerisinde sipariş barındıran depo silinemez. |
| `Warehouse` | `OptimizationRun` | `WarehouseId` | 1 : N (Zorunlu) | `Restrict` | Optimizasyon geçmişi olan bir depo doğrudan silinemez. |
| `Warehouse` | `ExperimentScenario` | `WarehouseId` | 1 : N (Opsiyonel) | `Restrict` | Senaryo ile ilişkilendirilmiş depo silinemez. |
| `WarehouseCell` | `PickingLocation` | `WarehouseCellId` | 1 : N (Zorunlu) | `Restrict` | Üzerinde raf/göz tanımlı hücre silinemez. |
| `PickingLocation` | `Product` | `PickingLocationId` | 1 : N (Zorunlu) | `Restrict` | **FR-003, BR-004:** Her ürünün tam olarak bir sabit toplama noktası vardır. Bir lokasyon birden fazla ürün içerebilir. Lokasyon silinmeye çalışıldığında ürün varsa engellenir; ürün silinmesi lokasyonu silmez. |
| `Product` | `OrderLine` | `ProductId` | 1 : N (Zorunlu) | `Restrict` | Sipariş satırlarında yer alan bir ürün veri bütünlüğü gereği silinemez. |
| `PickingLocation` | `OrderLine` | `PickingLocationId` | 1 : N (Zorunlu) | `Restrict` | Sipariş satırında toplanma noktası olarak geçen lokasyon silinemez. |
| `Order` | `OrderLine` | `OrderId` | 1 : N (Zorunlu) | `Cascade` | Sipariş silindiğinde sipariş kalemleri de birlikte silinir (Aggregate Root). |
| `Order` | `OptimizationRun` | `OrderId` | 1 : N (Opsiyonel) | `Restrict` | **BR-021:** Sipariş silinse/arşivlense dahi geçmiş optimizasyon çalıştırmaları ve rotalar silinmez, korunur. |
| `OptimizationRun` | `OptimizationResult` | `OptimizationRunId` | 1 : N (Zorunlu) | `Cascade` | Bir çalıştırma silindiğinde o çalıştırmaya ait algoritma sonuçları birlikte silinir. |
| `ExperimentScenario`| `ExperimentRun` | `ExperimentScenarioId` | 1 : N (Zorunlu) | `Restrict` | Yürütülmüş iterasyonları bulunan bir deney senaryosu silinemez. |
| `ExperimentRun` | `ExperimentResult` | `ExperimentRunId` | 1 : N (Zorunlu) | `Cascade` | Bir deney çalıştırması silindiğinde o çalıştırmanın algoritma sonuçları birlikte silinir. |

---

## 2. İlişki Mimarisi Diyagramı

```mermaid
erDiagram
    WarehouseTemplate ||--o{ Warehouse : "şablonundan üretir"
    WarehouseTemplate ||--o{ ExperimentScenario : "baz alır"
    Warehouse ||--|{ WarehouseCell : "hücrelerine bölünür"
    Warehouse ||--|{ PickingLocation : "adresleri barındırır"
    Warehouse ||--|{ Product : "stok kalemlerini barındırır"
    Warehouse ||--|{ Order : "siparişleri alır"
    Warehouse ||--|{ OptimizationRun : "optimizasyon yürütülür"
    Warehouse ||--o{ ExperimentScenario : "deney sahası olur"

    WarehouseCell ||--o{ PickingLocation : "üzerinde konumlanır"

    PickingLocation ||--|{ Product : "ürünlerin toplama adresidir (1:N)"
    PickingLocation ||--|{ OrderLine : "toplama durağıdır"

    Product ||--|{ OrderLine : "kalem olarak istenir"

    Order ||--|{ OrderLine : "satırlarından oluşur"
    Order ||--o{ OptimizationRun : "rotası hesaplanır"

    OptimizationRun ||--|{ OptimizationResult : "algoritma sonuçları"

    ExperimentScenario ||--|{ ExperimentRun : "iterasyonları yürütür"
    ExperimentRun ||--|{ ExperimentResult : "algoritma sonuçları"
```

---

## 3. Product ve PickingLocation İlişkisinin Analiz Uyumu

Akademik analiz raporundaki **FR-003**, **BR-004** ve **BR-005** kuralları şu kesin gereksinimleri koymaktadır:
1. *FR-003:* Her ürün, ilgili depoda tam olarak bir geçerli ve erişilebilir toplama noktasıyla ilişkilendirilmelidir.
2. *BR-004:* Her ürünün ilgili depo yerleşiminde tam olarak bir sabit toplama noktası bulunmalı ve bu nokta başlangıç noktasından erişilebilir olmalıdır.
3. *BR-005:* Aynı toplama noktasında bulunan birden fazla ürün rota üzerinde tek ziyaret noktası olarak değerlendirilir.

Bu gereksinimler doğrultusunda:
- Yabancı anahtar `Product.PickingLocationId` olarak `Product` tablosuna taşınmıştır.
- `PickingLocation` (1) ➔ (N) `Product` ilişkisi kurulmuştur.
- Böylece bir lokasyonda birden fazla SKU saklanabilirken (örn. aynı raftaki farklı küçük hacimli ürünler), her SKU tam olarak 1 adrese bağlanmıştır.
- `Product` silindiğinde bağımlı entity kendisi olduğu için `PickingLocation` fiziksel varlığını korur.
- `PickingLocation` silinmek istendiğinde ise `DeleteBehavior.Restrict` sayesinde üzerinde ürün tanımlı lokasyonların silinmesi engellenir.

---

## 4. Veritabanı Seviyesinde Güvence Altına Alınamayan Kurallar

İlişkisel veritabanı kısıtları (Foreign Key ve Unique Index), entity'ler arası varlık kontrolünü sağlar; ancak aşağıdaki iş kuralları çapraz tablo doğrulaması veya graf hesabı gerektirdiğinden veritabanı şemasıyla tek başına garanti edilemez:

1. **Depo Tutarlılığı (Cross-Table Warehouse Matching):**
   - Bir `Product`'ın referans verdiği `PickingLocationId` ile `Product.WarehouseId`'nin aynı depoya ait olması kuralı.
   - Benzer şekilde, `OrderLine` içerisindeki `ProductId` ve `PickingLocationId`'nin siparişin `Order.WarehouseId`'si ile eşleşmesi kuralı.
   - *Uygulama Yeri:* Application katmanı komut işleyicileri (Command Handlers) ve FluentValidation kuralları.
2. **Hücrenin Yürünebilirliği ve Başlangıç Noktasına Erişilebilirlik (BR-004, BR-006):**
   - Bir `PickingLocation`'ın bağlı olduğu `WarehouseCell`'in yürünebilir bir koridora komşu olması ve başlangıç noktasından (Depot) graf üzerinde en kısa yol algoritmasıyla (Dijkstra) erişilebilir olması kuralı.
   - *Uygulama Yeri:* Harita ve lokasyon yönetim servisleri / Graf doğrulama katmanı.
3. **Depoda Tam Olarak Bir Başlangıç/Bitiş Noktası Bulunması (BR-011):**
   - Depo ızgarasında `CellType == WarehouseCellType.Depot` olan tam olarak 1 hücre bulunması zorunluluğu.
   - *Uygulama Yeri:* Depo yerleşim doğrulama servisi (`ValidateDepotUniqueness`).
