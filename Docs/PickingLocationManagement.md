# RouteOpt — Toplama Noktası Yönetimi (Picking Location Management)

Bu doküman, RouteOpt akademik rota optimizasyon sisteminde tamamlanan **Toplama Noktası (PickingLocation) Yönetimi** altyapısını, mimarisini, sunucu tarafı iş kurallarını (PL-01 .. PL-07), BFS erişilebilirlik doğrulamasını ve WebUI arayüz entegrasyonunu detaylandırmaktadır.

---

## 1. Mimari Yapı ve Sorumluluk Dağılımı

Toplama noktası yönetimi, Clean Architecture katmanları boyunca şu bileşenlerle hayata geçirilmiştir:

```text
BBG.RouteOpt.Domain/
├── Entities/PickingLocation.cs               # Toplama noktası entity'si (1 Cell -> N PickingLocations)
├── Entities/WarehouseCell.cs                 # Depo ızgara hücresi
└── Enums/LocationSide.cs                     # None (0), Left (1), Right (2)

BBG.RouteOpt.Application/
├── WarehouseLayouts/
│   └── WarehouseAccessibilityValidator.cs    # PL-05: 4 yönlü BFS Depot erişilebilirlik denetleyicisi
└── PickingLocations/
    ├── IPickingLocationService.cs            # Servis sözleşmesi
    ├── PickingLocationDto.cs                 # Liste ve özet DTO
    ├── PickingLocationDetailDto.cs           # Bağlı ürünlerle detay DTO
    ├── CreatePickingLocationDto.cs           # Oluşturma DTO
    ├── UpdatePickingLocationDto.cs           # Güncelleme DTO
    ├── PickingLocationLookupDto.cs           # Ürün seçimlerinde kullanılan özet DTO
    └── EligibleRackCellDto.cs                # Atanabilir raf hücresi listeleme DTO

BBG.RouteOpt.Persistence/
├── Services/PickingLocationService.cs        # EF Core CRUD ve PL-01..PL-07 kural yürütücüsü
└── Configurations/PickingLocationConfiguration.cs # Fluent API ilişkisel kısıtları

BBG.RouteOpt.WebUI/
├── Controllers/PickingLocationsController.cs # MVC Controller ([Authorize], [HasPermission])
├── Models/PickingLocations/PickingLocationViewModels.cs # Liste, detay, oluşturma ve düzenleme modelleri
└── Views/PickingLocations/
    ├── Index.cshtml                          # Otika Light Mode & KPI kartlı toplama noktası tablosu
    ├── Details.cshtml                        # Nokta parametreleri, hücre koordinatları ve bağlı ürünler
    ├── Create.cshtml                         # Dinamik raf hücresi seçicili yeni kayıt formu
    └── Edit.cshtml                           # Hücre ve adres güncelleme formu
```

---

## 2. Domain Modeli ve Kardinalite

`PickingLocation` entity'si aşağıdaki temel alanları içerir:

| Alan | Tip | Kısıt / Açıklama |
| :--- | :--- | :--- |
| `Id` | `Guid` | Birincil anahtar (PK). |
| `WarehouseId` | `Guid` | Bağlı olduğu depo (FK, `DeleteBehavior.Restrict`). |
| `WarehouseCellId` | `Guid` | Bağlı olduğu ızgara raf hücresi (FK, `DeleteBehavior.Restrict`). |
| `LocationCode` | `string` | Adres kodu (Zorunlu, max 50 karakter, örn: `A-01-R1-S1`). |
| `Aisle` | `string?` | Koridor adı/numarası (Opsiyonel, max 20). |
| `Rack` | `string?` | Raf kodu/grubu (Opsiyonel, max 20). |
| `Shelf` | `string?` | Raf katı / gözü (Opsiyonel, max 20). |
| `Position` | `string?` | Göz içi pozisyon (Opsiyonel, max 20). |
| `Side` | `LocationSide` | Koridora göre yön: `None` (0), `Left` (1), `Right` (2). |
| `IsActive` | `bool` | Aktiflik bayrağı (Varsayılan: `true`). |

### Kardinalite İlişkileri:
- `WarehouseCell` (1) <---> (N) `PickingLocation`: Bir raf hücresinde birden fazla toplama noktası (farklı kat veya gözler) bulunabilir.
- `PickingLocation` (1) <---> (N) `Product`: Bir toplama noktasında birden fazla ürün saklanabilir (`Product.PickingLocationId`).
- `PickingLocation` (1) <---> (N) `OrderLine`: Sipariş satırları doğrudan toplama noktasını referans alır; böylece ürün taşınsa bile geçmiş siparişin toplandığı fiziksel adres sabit kalır.

---

## 3. Sunucu Tarafı Doğrulamalar ve İş Kuralları (PL-01 .. PL-07)

`PickingLocationService` içerisinde uygulanan kontroller:

### PL-01 — Depo Eşleşmesi
Seçilen hücrenin `WarehouseId` değeri ile toplama noktasının `WarehouseId` değeri birebir aynı olmalıdır. Başka depoya ait hücre seçimi reddedilir:
> *"Seçilen hücre belirtilen depoya ait değildir."*

### PL-02 — Raf Hücresi Zorunluluğu
Toplama noktası yalnızca `WarehouseCellType.StorageRack` tipindeki hücrelere bağlanabilir. Koridor (`Walkway`), Engel (`Obstacle`), Başlangıç (`Depot`) veya Paketleme İstasyonu (`PackingStation`) hücrelerine toplama noktası bağlanamaz:
> *"Toplama noktası yalnızca StorageRack (Raf) tipindeki hücrelere bağlanabilir."*

### PL-03 — Adres Kodu Benzersizliği
`(WarehouseId, LocationCode)` kombinasyonu aynı depo içerisinde tekil olmalıdır. Büyük/küçük harf duyarsız (`ToLowerInvariant()`) ve `Trim()` edilmiş olarak kontrol edilir:
> *"Bu depoda '{LocationCode}' kodlu bir toplama noktası zaten mevcuttur."*

### PL-04 — Koordinat Geçerliliği
Hücre koordinatları depo sınırları içinde (`0 <= Row < RowCount`, `0 <= Column < ColumnCount`) bulunmalıdır.

### PL-05 — Depot ve BFS Yürünebilirlik Erişilebilirliği
Depoda geçerli tam 1 adet `Depot` bulunmalıdır.
`WarehouseAccessibilityValidator` sınıfı ile:
1. Hedef raf hücresinin 4 ana yönündeki (Yukarı, Aşağı, Sol, Sağ) komşuları taranır.
2. En az bir komşunun yürünebilir koridor hücresi (`Walkway` veya `Depot`, `IsAccessible = true`) olması şart koşulur.
3. Bu komşu koridor hücrelerinden en az birinin, Depot hücresine kesintisiz 4 yönlü yürünebilir yollar üzerinden bağlı olduğu **Breadth-First Search (BFS)** kuyruk algoritması ile doğrulanır:
> *"Seçilen raf hücresinin Depot'a yürüyüş yolları üzerinden kesintisiz erişimi bulunmamaktadır (PL-05)."*

### PL-06 — Silme Koruması (`DeleteBehavior.Restrict`)
- Toplama noktasına atanmış herhangi bir ürün varsa (`Products.Count > 0`), silme engellenir.
- Toplama noktası geçmiş sipariş satırlarında yer alıyorsa (`OrderLines.Count > 0`), silme engellenir:
> *"Bu toplama noktasına bağlı {N} adet ürün bulunmaktadır. Önce ürünlerin toplama noktasını değiştiriniz veya siliniz."*
> *"Bu toplama noktası geçmiş sipariş satırlarında yer almaktadır ve silinemez."*

### PL-07 — Pasifleştirme Koruması
Aktif ürünlerin bağlı olduğu bir toplama noktası doğrudan pasifleştirilemez:
> *"Bu toplama noktasına bağlı {N} adet aktif ürün bulunmaktadır. Aktif ürün bağlı iken toplama noktası pasifleştirilemez (PL-07)."*

---

## 4. HTTP Endpoint Kataloğu ve İzinler

Tüm uç noktalar `Permissions.PickingLocations` izinleriyle korunmaktadır:

| Metot | URL | İzin Anahtarı | İşlem |
| :--- | :--- | :--- | :--- |
| `GET` | `/PickingLocations` | `pickingLocations.view` | Depo filtreli toplama noktası listesi ve KPI sayaçları. |
| `GET` | `/PickingLocations/Details/{id}` | `pickingLocations.view` | Detay sayfası ve bu noktaya bağlı ürünlerin listesi. |
| `GET` | `/PickingLocations/Create` | `pickingLocations.manage` | Yeni toplama noktası formu. |
| `POST` | `/PickingLocations/Create` | `pickingLocations.manage` | Yeni kayıt kaydetme (PL-01..PL-05 denetimli). |
| `GET` | `/PickingLocations/Edit/{id}` | `pickingLocations.manage` | Düzenleme formu. |
| `POST` | `/PickingLocations/Edit/{id}` | `pickingLocations.manage` | Güncelleme kaydetme. |
| `POST` | `/PickingLocations/ToggleStatus/{id}` | `pickingLocations.manage` | Durum değiştirme (PL-07 denetimli). |
| `POST` | `/PickingLocations/Delete` | `pickingLocations.manage` | Güvenli silme (PL-06 denetimli modal formu). |
| `GET` | `/PickingLocations/GetEligibleCells` | `pickingLocations.view` | AJAX: Deponun BFS erişimli StorageRack hücrelerini döner. |
| `GET` | `/PickingLocations/GetCellLocations` | `pickingLocations.view` | AJAX: Hücre koordinatına ait toplama noktalarını döner. |

---

## 5. Depo Yerleşim Haritası (Design.cshtml) Entegrasyonu

Depo yerleşim ekranında (`WarehouseLayouts/Design.cshtml`):
- "Hücreyi İncele" modu ve çift tıklama desteği eklendi.
- Bir hücre seçildiğinde açılan `cellInspectorModal`:
  - Hücre `StorageRack` ise: Bağlı toplama noktalarını, koridor/raf/kat/göz adreslerini, aktiflik durumunu, bağlı ürün sayısını ve detay/düzenleme butonlarını AJAX ile yükler.
  - Hücre `Walkway`, `Obstacle`, `Depot` veya `PackingStation` ise: `PL-02` kuralı uyarınca toplama noktası bağlanamayacağı açık sarı uyarı kartıyla bildirilir.
  - Hücreye doğrudan yeni toplama noktası tanımlamak için `/PickingLocations/Create?warehouseId=...&cellId=...` kısayol butonu sunar.

---

## 6. Graf Modeli ve Çoklu Koridor Yaklaşım Bağlantıları

Task 04 kapsamında geliştirilen depo graf modelinde, toplama noktaları sabit tek bir düğüm olarak tutulmaz:
- **Çoklu Koridor Bağlantısı:** Bir raf hücresinin 4 yönündeki tüm yürünebilir komşu koridor düğümleri (`PickingLocationConnections[loc.Id]`) tespit edilir.
- **Dinamik Yaklaşım:** Toplayıcı rafın hangi koridorundan geliyorsa o koridor düğümünden ürünü toplayabilir.
- **Topoloji Güvencesi:** Aktif bir toplama noktasının hiçbir koridor komşusuna Depot'tan ulaşılamıyorsa sistem bloklayıcı hata üretir ve graf rota motoruna sunulmaz.
- Ayrıntılı bilgi için: [Depo Graf Modeli (Warehouse Graph Model)](file:///C:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/Docs/WarehouseGraphModel.md).
