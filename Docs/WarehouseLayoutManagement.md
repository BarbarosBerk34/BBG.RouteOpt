# RouteOpt — Depo Yerleşim Yönetimi ve Izgara Haritası (Warehouse Layout Management)

Bu doküman, RouteOpt sisteminde `WarehouseCell` ızgara sisteminin topolojik yapısını, hücre tipi kurallarını, tek Depot zorunluluğunu, toplama noktası koruma mekanizmasını ve 2D interaktif harita arayüzünü açıklamaktadır.

---

## 1. Mimari Düzen ve İlgili Dosyalar

```text
BBG.RouteOpt.Domain/
├── Entities/WarehouseCell.cs                 # Hücre varlık modeli
└── Enums/WarehouseCellType.cs                # Hücre tipleri enum'ı

BBG.RouteOpt.Application/
└── WarehouseLayouts/
    ├── IWarehouseLayoutService.cs            # Yerleşim servis sözleşmesi
    ├── WarehouseCellDto.cs                   # Hücre gösterim DTO
    ├── WarehouseLayoutDto.cs                 # Yerleşim özet ve doğrulama DTO
    ├── SaveWarehouseLayoutDto.cs             # Toplu yerleşim kaydetme DTO
    └── UpdateCellItemDto.cs                  # Tekil hücre güncelleme DTO

BBG.RouteOpt.Persistence/
├── Configurations/WarehouseCellConfiguration.cs # Unique index ve FK kısıtları
└── Services/WarehouseLayoutService.cs        # Atomik işlem ve kural denetleyicisi

BBG.RouteOpt.WebUI/
├── Controllers/WarehouseLayoutsController.cs # MVC Controller ([HasPermission])
├── Models/WarehouseLayouts/WarehouseLayoutViewModels.cs # Tasarım ve liste ViewModel'leri
└── Views/WarehouseLayouts/
    ├── Index.cshtml                          # Depo yerleşim durumları tablosu
    └── Design.cshtml                         # İnteraktif 2D ızgara editörü ve harita
```

---

## 2. Izgara Topolojisi ve Koordinat Sistemi

RouteOpt depo ızgarası 2 boyutlu ayrık koordinat matrisi olarak modellenmiştir:
- **Satır İndeksi (`Row`):** `0` ile `RowCount - 1` arasında tam sayı.
- **Sütun İndeksi (`Column`):** `0` ile `ColumnCount - 1` arasında tam sayı.
- **Koordinat Benzersizliği:** Aynı depoda `(WarehouseId, Row, Column)` kombinasyonu veritabanı seviyesinde benzersizdir (`Unique Index`).
- **Metrik Koordinatlar (`XCoordinate`, `YCoordinate`):**
  - Deponun fiziksel `Width` (Genişlik) ve `Length` (Uzunluk) metrik değerleri üzerinden:
    $$\text{CellWidth} = \frac{\text{Width}}{\text{ColumnCount}}, \quad \text{CellLength} = \frac{\text{Length}}{\text{RowCount}}$$
    $$\text{XCoordinate} = (\text{Column} + 0.5) \times \text{CellWidth}, \quad \text{YCoordinate} = (\text{Row} + 0.5) \times \text{CellLength}$$
  - Bu sayede ızgara hücresi, sürekli metrik uzaydaki merkez koordinatıyla temsil edilir.

---

## 3. Desteklenen Hücre Tipleri (`WarehouseCellType`)

| Enum Değeri | Sayısal Değer | Türkçe Adı | Varsayılan Yürünebilirlik (`IsAccessible`) | İşlev ve Kullanım Amacı |
| :--- | :---: | :--- | :---: | :--- |
| `Walkway` | 1 | Koridor / Yürüme Yolu | `true` | Sipariş toplayıcının üzerinde hareket ettiği serbest geçiş hücreleri. |
| `StorageRack` | 2 | Depolama Rafı | `false` | Ürünlerin depolandığı ve toplama noktalarının (`PickingLocation`) bağlandığı raf hücreleri. |
| `Obstacle` | 3 | Engel / Duvar / Kolon | `false` | Fiziksel sütun, duvar veya geçilemez statik engeller. |
| `Depot` | 4 | Başlangıç ve Bitiş İstasyonu | `true` | Sipariş toplayıcının rotaya başladığı ve topladığı ürünleri teslim ettiği ana istasyon (BR-011). |
| `PackingStation` | 5 | Paketleme İstasyonu | `true` | Toplanan siparişlerin paketleme ve konsolidasyon işleminin yapıldığı istasyon hücreleri. |

---

## 4. Yerleşim Doğrulama ve Güvenlik Kuralları

`WarehouseLayoutService.SaveLayoutAsync` metodunda uygulanan zorunlu iş kuralları:

### 4.1. Sınır Kontrolü (Boundary Validation)
Her hücrenin `Row` ve `Column` değerleri depo sınırları içinde olmalıdır:
$$0 \le \text{Row} < \text{RowCount} \quad \text{ve} \quad 0 \le \text{Column} < \text{ColumnCount}$$
Sınır dışı hücre gönderimi durumunda işlem hata ile sonlandırılır.

### 4.2. Tekil Başlangıç Noktası Zorunluluğu (BR-011 — Exactly One Depot)
Literatürdeki TSP/VRP formülasyonu ve depo operasyon standardı uyarınca:
- Her geçerli depo yerleşiminde `CellType == WarehouseCellType.Depot` olan **tam olarak 1 adet** hücre bulunmalıdır:
  $$\text{DepotCount} = 1$$
- Yerleşimde hiç Depot bulunmaması (`DepotCount == 0`) veya birden fazla Depot bulunması (`DepotCount > 1`) durumunda kaydetme engellenir.

### 4.3. Toplama Noktası Koruma Mekanizması (PickingLocation Integrity)
Toplama noktaları (`PickingLocation`) belirli bir `WarehouseCell` kaydına `DeleteBehavior.Restrict` ile bağlıdır:
1. **Hücrenin Silinmesini / Çıkarılmasını Engelleme:**
   Üzerinde en az bir aktif toplama noktası bulunan hücreler yerleşim listesinden çıkarılamaz veya silinemez.
2. **Hücre Tipinin Bozulmasını Engelleme:**
   Toplama noktaları yalnızca depolama raflarında yer alabilir (`StorageRack`). Üzerinde ürün toplama adresi tanımlı olan bir hücrenin tipi `Walkway`, `Obstacle`, `Depot` veya `PackingStation` olarak değiştirilemez. Aksi takdirde:
   > *"({Row}, {Column}) koordinatındaki hücrede aktif toplama noktaları bulunmaktadır. Bu hücrenin tipi Depolama Rafı (StorageRack) haricinde bir tipe dönüştürülemez."*

### 4.4. Atomik Kayıt ve Transaction Güvencesi
Yerleşim kaydetme işlemi parçalı kayıt riskini önlemek için `IDbContextTransaction` ile yürütülür:
```csharp
await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
try
{
    // 1. Yeni hücrelerin eklenmesi / mevcutların güncellenmesi
    // 2. Yetim kalan hücrelerin silinmesi
    // 3. SaveChangesAsync
    await transaction.CommitAsync(cancellationToken);
}
catch (Exception)
{
    await transaction.RollbackAsync(cancellationToken);
    // Hata sarmalanır ve kullanıcıya güvenli mesaj döndürülür
}
```

---

## 5. WebUI İnteraktif 2D Izgara Tasarımı

`WarehouseLayouts/Design.cshtml` görünümü, Otika Light Mode mimarisine tam uyumlu olarak geliştirilmiştir:

- **Fırça Paleti (Brush Palette):** Koridor, Raf, Engel, Depot ve Paketleme İstasyonu fırçaları arasında tek tıkla geçiş yapılır.
- **Tekil Depot Kolaylığı:** Kullanıcı haritada yeni bir Depot işaretlediğinde, istemci tarafı önceki Depot hücresini otomatik olarak güvenli koridora dönüştürerek tekil Depot kuralını korur.
- **Toplama Noktası Kilidi (Lock Indicator):** Üzerinde adres tanımlı hücrelerde altın sarısı `LOC (N)` rozeti ve kilit simgesi görüntülenir. Kullanıcı bu hücreyi raftan başka bir tipe çevirmeye çalıştığında uyarılır.
- **Canlı İstatistik Çubuğu:** Toplam hücre, Depot sayısı, raf sayısı ve koridor sayıları gerçek zamanlı güncellenir. Depot kuralı ihlal edildiğinde uyarı paneli görünür.
- **AJAX Atomik Kayıt:** CSRF korumalı token ile arka planda JSON formatında gönderilir; sayfa yenilenmeden başarı/hata bildirimi sunulur.
- **Yetki Ayrımı:**
  - `warehouseLayouts.manage` yetkisi olan kullanıcılar fırçaları kullanabilir, hücreleri tıklayarak/sürükleyerek değiştirebilir ve kaydedebilir.
  - Yalnızca `warehouseLayouts.view` yetkisi olan kullanıcılar için fırça ve butonlar gizlenir; harita salt-okunur (read-only) modda açılır.

---

## 6. Topolojik Rota Grafı ve Gelecek Görev Bağlantısı

Task 04 kapsamında, bu yerleşimde oluşturulan `Walkway` ve `Depot` hücreleri komşuluk ilişkilerine göre düğümlere (`GraphNode`) ve 4 yönlü fiziksel mesafeli yönsüz kenarlara (`GraphEdge`) dönüştürülmüştür:
- **Graf Modeli & Analiz Ekranı:** Ayrıntılı bilgi ve görselleştirme için [Depo Graf Modeli (Warehouse Graph Model)](file:///C:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/Docs/WarehouseGraphModel.md) dokümanına bakınız.
- **Task 05 (Dijkstra & Mesafe Matrisi):** Depot ve tüm toplama noktaları arasındaki en kısa yol ve mesafe matrisi graf üzerinden hesaplanacaktır.
- **Task 06 (NN & 2-Opt):** Depot noktasından başlayıp siparişteki tüm ürün lokasyonlarını dolaşarak Depot'a dönen rotalar hesaplanacaktır.
