# RouteOpt — CRUD Implementasyonu ve Veri Erişim Mimarisi

Bu doküman, RouteOpt sisteminde tamamlanan **Depo (Warehouse)**, **Toplama Noktası (PickingLocation)** ve **Ürün (Product)** entity'leri için geliştirilen CRUD operasyonlarının mimarisini, sunucu tarafı iş kurallarını, ilişkisel kısıt korumalarını ve WebUI endpoint tanımlarını detaylandırır.

---

## 1. Mimari Düzen ve İlgili Dosyalar

Tüm CRUD operasyonları Clean Architecture ve **Separation of Concerns (SoC)** prensibine tam uyumlu olarak katmanlara ayrılmıştır:

```text
BBG.RouteOpt.Domain/
├── Entities/Warehouse.cs                     # Depo varlık modeli
├── Entities/WarehouseCell.cs                 # Hücre varlık modeli
├── Entities/PickingLocation.cs               # Toplama noktası varlık modeli
├── Entities/Product.cs                       # Ürün varlık modeli
└── Enums/                                    # WarehouseCellType, LocationSide

BBG.RouteOpt.Application/
├── Common/ServiceResult.cs                   # Standart sonuç nesnesi (Succeeded, IsSuccess, Errors)
├── WarehouseLayouts/WarehouseAccessibilityValidator.cs # BFS erişilebilirlik kontrolü (PL-05)
├── Warehouses/                               # IWarehouseService & DTO'lar
├── PickingLocations/                         # IPickingLocationService & DTO'lar
└── Products/                                 # IProductService & DTO'lar

BBG.RouteOpt.Persistence/
├── Context/RouteOptDbContext.cs              # EF Core DbContext
├── Configurations/*                          # Fluent API & kısıt konfigürasyonları
└── Services/
    ├── WarehouseService.cs                   # Depo CRUD yürütücüsü
    ├── WarehouseLayoutService.cs             # Izgara yerleşim yürütücüsü
    ├── PickingLocationService.cs             # Toplama noktası CRUD yürütücüsü (PL-01..07)
    └── ProductService.cs                     # Ürün CRUD yürütücüsü (PR-01..09)

BBG.RouteOpt.WebUI/
├── Controllers/
    ├── WarehousesController.cs               # Depo MVC Controller
    ├── WarehouseLayoutsController.cs         # Izgara yerleşim MVC Controller
    ├── PickingLocationsController.cs         # Toplama noktası MVC Controller
    └── ProductsController.cs                 # Ürün MVC Controller
├── Models/                                   # ViewModeller (Warehouses, PickingLocations, Products)
└── Views/                                    # Otika Light Mode Razor View'ları
```

> [!NOTE]
> Mimari kurallar gereği Controller'lar içerisinde doğrudan `RouteOptDbContext` sorguları çalıştırılmamakta; tüm veri erişimi ve kural denetimleri Application servis sözleşmeleri (`IWarehouseService`, `IPickingLocationService`, `IProductService`) üzerinden yürütülmektedir.

---

## 2. HTTP Endpoint Kataloğu

Tüm endpoint'ler `[Authorize]` koruması altındadır ve `Permissions` kataloğundaki özel yetki anahtarlarını talep eder:

### 2.1. Depo Endpoint'leri (`WarehousesController`)
| HTTP | URL Rotası | Action | Yetki | Açıklama |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/Warehouses` | `Index` | `warehouses.view` | Tanımlı tüm depoları listeler. |
| `GET` | `/Warehouses/Details/{id}` | `Details` | `warehouses.view` | Deponun ayrıntılı topolojik ölçülerini ve hücre dağılımını gösterir. |
| `GET` | `/Warehouses/Create` | `Create` | `warehouses.create` | Yeni depo oluşturma formunu sunar. |
| `POST` | `/Warehouses/Create` | `Create` | `warehouses.create` | Yeni depoyu ve opsiyonel varsayılan ızgarasını atomik olarak ekler. |
| `GET` | `/Warehouses/Edit/{id}` | `Edit` | `warehouses.edit` | Mevcut deponun düzenleme formunu yükler. |
| `POST` | `/Warehouses/Edit` | `Edit` | `warehouses.edit` | Depo parametrelerini ve boyut küçültme güvenlik kontrollerini yürütür. |
| `POST` | `/Warehouses/Delete/{id}` | `Delete` | `warehouses.delete` | Depoyu ve kısıtları denetleyerek siler. |

### 2.2. Depo Yerleşimi ve Graf Endpoint'leri (`WarehouseLayoutsController`)
| HTTP | URL Rotası | Action | Yetki | Açıklama |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/WarehouseLayouts` | `Index` | `warehouseLayouts.view` | Depoların yerleşim ve graf durumlarını listeler. |
| `GET` | `/WarehouseLayouts/Design/{id}` | `Design` | `warehouseLayouts.view` | 2D ızgara haritası interaktif düzenleme sayfasını sunar. |
| `POST` | `/WarehouseLayouts/Save` | `Save` | `warehouseLayouts.manage` | Yerleşim hücresi değişikliklerini atomik olarak kaydeder. |
| `POST` | `/WarehouseLayouts/ResetDefault` | `ResetDefault` | `warehouseLayouts.manage` | Depoyu varsayılan koridor ve tekil Depot düzenine sıfırlar. |
| `GET` | `/WarehouseLayouts/Graph/{id}` | `Graph` | `warehouseLayouts.view` | Otika Light Mode ve SVG overlay ile 2D interaktif graf analiz sayfasını sunar. |
| `GET` | `/WarehouseLayouts/GraphData/{id}` | `GraphData` | `warehouseLayouts.view` | AJAX/JSON: Graf düğüm, kenar, lokasyon bağlantısı ve hücre verilerini döner. |
| `GET` | `/WarehouseLayouts/ValidateGraph/{id}` | `ValidateGraph` | `warehouseLayouts.view` | AJAX/JSON: Topoloji doğrulama sonucu (`IsValid`, `Errors`, `Warnings`) ve istatistikleri döner. |

### 2.3. Toplama Noktası Endpoint'leri (`PickingLocationsController`)
| HTTP | URL Rotası | Action | Yetki | Açıklama |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/PickingLocations` | `Index` | `pickingLocations.view` | Toplama noktalarını listeler (depo filtreli). |
| `GET` | `/PickingLocations/Details/{id}` | `Details` | `pickingLocations.view` | Toplama noktası detayını ve bağlı ürünleri listeler. |
| `GET` | `/PickingLocations/Create` | `Create` | `pickingLocations.manage` | Yeni toplama noktası oluşturma formunu sunar. |
| `POST` | `/PickingLocations/Create` | `Create` | `pickingLocations.manage` | PL-01..PL-05 kurallarıyla yeni toplama noktası kaydeder. |
| `GET` | `/PickingLocations/Edit/{id}` | `Edit` | `pickingLocations.manage` | Toplama noktası düzenleme formunu yükler. |
| `POST` | `/PickingLocations/Edit/{id}` | `Edit` | `pickingLocations.manage` | Toplama noktası bilgilerini günceller. |
| `POST` | `/PickingLocations/ToggleStatus/{id}` | `ToggleStatus` | `pickingLocations.manage` | Aktif/pasif durumunu değiştirir (PL-07 korumalı). |
| `POST` | `/PickingLocations/Delete/{id}` | `Delete` | `pickingLocations.manage` | Toplama noktasını siler (PL-06 korumalı). |
| `GET` | `/PickingLocations/GetEligibleCells` | `GetEligibleCells` | `pickingLocations.view` | AJAX: Deponun erişilebilir StorageRack hücrelerini döner. |
| `GET` | `/PickingLocations/GetCellLocations` | `GetCellLocations` | `pickingLocations.view` | AJAX: Belirli bir ızgara hücresinin toplama noktalarını döner. |

### 2.3. Ürün Endpoint'leri (`ProductsController`)
| HTTP | URL Rotası | Action | Yetki | Açıklama |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/Products` | `Index` | `products.view` | Ürün kataloğunu listeler (depo, kategori, arama filtreli). |
| `GET` | `/Products/Details/{id}` | `Details` | `products.view` | Ürünün detaylı teknik, hacim ve fiziksel bilgilerini gösterir. |
| `GET` | `/Products/Create` | `Create` | `products.create` | Yeni ürün tanımlama formunu sunar. |
| `POST` | `/Products/Create` | `Create` | `products.create` | PR-01..PR-06 kurallarıyla yeni ürün kaydeder. |
| `GET` | `/Products/Edit/{id}` | `Edit` | `products.edit` | Ürün düzenleme formunu yükler. |
| `POST` | `/Products/Edit/{id}` | `Edit` | `products.edit` | Ürün bilgilerini ve lokasyon transferini günceller (PR-08 korumalı). |
| `POST` | `/Products/ToggleStatus/{id}` | `ToggleStatus` | `products.edit` | Ürünü aktif/pasif yapar (PR-09 korumalı). |
| `POST` | `/Products/Delete/{id}` | `Delete` | `products.delete` | Ürünü siler (PR-07 korumalı). |
| `GET` | `/Products/GetLocationsByWarehouse` | `GetLocationsByWarehouse` | `[Authorize]` | AJAX: Depoya ait aktif toplama noktalarını döner. |

### 2.4. Sipariş Endpoint'leri (`OrdersController`)
| HTTP | URL Rotası | Action | Yetki | Açıklama |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/Orders` | `Index` | `orders.view` | Sipariş listesini, KPI özet sayaçlarını ve filtreleme panelini sunar. |
| `GET` | `/Orders/Details/{id}` | `Details` | `orders.view` | Sipariş detayını, kalem listesini, metrik toplamları ve yaşam döngüsü zaman çizelgesini gösterir. |
| `GET` | `/Orders/Create` | `Create` | `orders.create` | Dinamik kalem motoru içeren sipariş oluşturma sayfasını sunar. |
| `POST` | `/Orders/Create` | `Create` | `orders.create` | OR-01..OR-07 kurallarıyla sipariş ve kalemlerini atomik kaydeder. |
| `GET` | `/Orders/Edit/{id}` | `Edit` | `orders.edit` | Yalnızca `Ready` durumundaki siparişler için kalem düzenleme sayfasını sunar (OR-08). |
| `POST` | `/Orders/Edit/{id}` | `Edit` | `orders.edit` | Kalem güncellemelerini `RowVersion` concurrency kontrolüyle atomik kaydeder (OR-11, OR-12). |
| `POST` | `/Orders/Cancel/{id}` | `Cancel` | `orders.cancel` | Gerekçeli sipariş iptali yürütür; `Completed` siparişler iptal edilemez (OR-10). |
| `GET` | `/Orders/GetProductsByWarehouse` | `GetProductsByWarehouse` | `[Authorize]` | AJAX: Seçilen depodaki aktif ve erişilebilir ürün/lokasyon çiftlerini döner. |
| `GET` | `/Orders/GetNextOrderNumber` | `GetNextOrderNumber` | `[Authorize]` | AJAX: Depo seçildiğinde bir sonraki benzersiz sipariş numarasını üretir. |

---

## 3. Doğrulama ve Sunucu Tarafı İş Kuralları Özeti

### 3.1. Toplama Noktası İş Kuralları (PL-01 .. PL-07)
- **PL-01 (Depo Eşleşmesi):** Seçilen hücrenin `WarehouseId`'si ile toplama noktasının `WarehouseId`'si birebir aynı olmak zorundadır.
- **PL-02 (Raf Hücresi Zorunluluğu):** Toplama noktası yalnızca `WarehouseCellType.StorageRack` hücresine bağlanabilir; koridor veya engele bağlanamaz.
- **PL-03 (Adres Kodu Benzersizliği):** `(WarehouseId, LocationCode)` kombinasyonu depo içinde benzersiz olmalıdır.
- **PL-04 (Koordinat Geçerliliği):** Bağlanan hücre, depo yerleşiminin geçerli sınırları (`0 <= Row < RowCount`, `0 <= Col < ColumnCount`) içerisinde bulunmalıdır.
- **PL-05 (Depot ve BFS Erişilebilirliği):** Depoda geçerli bir Depot bulunmalı; raf hücresinin en az bir komşusunda yürünebilir koridor bulunmalı ve bu koridor Depot'a kesintisiz 4 yönlü bağlı olmalıdır.
- **PL-06 (Silme Koruması):** Ürün bağlı olan veya geçmiş sipariş satırlarında (`OrderLine`) referans verilmiş toplama noktaları silinemez (`DeleteBehavior.Restrict`).
- **PL-07 (Pasifleştirme Koruması):** Aktif ürün bağlı olan toplama noktaları pasifleştirilemez; önce bağlı ürünler pasifleştirilmeli veya başka noktaya taşınmalıdır.

### 3.2. Ürün İş Kuralları (PR-01 .. PR-09)
- **PR-01 (SKU Benzersizliği):** `(WarehouseId, Sku)` kombinasyonu depo içinde benzersiz olmalıdır. Farklı depolarda aynı SKU bulunabilir.
- **PR-02 (Tek Toplama Noktası):** Her ürünün zorunlu olarak tam bir aktif `PickingLocationId` bağlantısı olmalıdır.
- **PR-03 (Depo ve Lokasyon Eşleşmesi):** Ürünün bağlı olduğu depo ile seçilen toplama noktasının deposu aynı olmalıdır.
- **PR-04 (Aktif Toplama Noktası):** Yeni ürün veya lokasyon değişikliğinde hedef toplama noktası aktif (`IsActive = true`) olmalıdır.
- **PR-05 (Çoklu Ürün Desteği):** Bir toplama noktasına birden fazla ürün atanabilir.
- **PR-06 (Fiziksel Değer Geçerliliği):** Ağırlık, hacim, genişlik, yükseklik ve derinlik değerleri negatif olamaz (>= 0).
- **PR-07 (Silme Koruması):** Geçmiş sipariş satırlarında (`OrderLine`) yer alan ürünler silinemez (`DeleteBehavior.Restrict`).
- **PR-08 (Dondurulmuş Lokasyon Koruması):** Ürünün toplama noktası değiştirildiğinde, geçmiş sipariş satırlarındaki (`OrderLine.PickingLocationId`) dondurulmuş fiziksel adres değişmez.
- **PR-09 (Aktiflik / Pasiflik Tutarlılığı):** Pasif toplama noktasına ait ürün aktifleştirilemez; aktif ürünün bağlı olduğu toplama noktası pasifleştirilemez.

### 3.3. Sipariş ve Sipariş Kalemi İş Kuralları (OR-01 .. OR-12)
- **OR-01 (Depo Tutarlılığı):** Siparişin deposu, siparişe eklenen tüm ürünlerin deposu ve ürünlerin bağlı olduğu toplama noktalarının deposu aynı olmak zorundadır.
- **OR-02 (Aktif Ürün Kuralı):** Yeni siparişe veya düzenlenen siparişe yalnızca aktif (`IsActive = true`) ürünler eklenebilir.
- **OR-03 (Geçerli ve Erişilebilir Toplama Noktası):** Sipariş kalemindeki ürünün toplama noktası aktif olmalı ve Depot'tan 4 yönlü BFS aramasıyla yürüyerek erişilebilir olmalıdır.
- **OR-04 (Pozitif Miktar):** Sipariş kalemindeki miktar (`Quantity`) 0'dan büyük pozitif tam sayı olmalıdır.
- **OR-05 (Kesintisiz Sıra Numarası):** Sipariş satırları 1'den başlayan kesintisiz sıralı (`InitialSequence = 1, 2, ..., N`) birincil rota referansına sahip olmalıdır.
- **OR-06 (Lokasyon Snapshot / Dondurma):** Kalem eklendiğinde `OrderLine.PickingLocationId`, ürünün o anki toplama noktası kimliği olarak sabitlenir. Ürünün ileride başka lokasyona taşınması eski siparişin satırını etkilemez.
- **OR-07 (Tekil Ürün Kuralı):** Aynı siparişte aynı ürün birden fazla satır olarak yer alamaz; miktar artırımı tek satır üzerinde yapılmalıdır.
- **OR-08 (Düzenleme Durumu Kısıtı):** Yalnızca `Ready` (Hazır) durumundaki siparişler düzenlenebilir. `InProgress`, `Completed` veya `Cancelled` durumundaki siparişler düzenlenemez.
- **OR-09 (Kalem Yaşam Döngüsü Kısıtı):** Sipariş üzerinde toplama işlemi başladığında (`InProgress`), tamamlandığında (`Completed`) veya iptal edildiğinde (`Cancelled`) sipariş kalemleri üzerinde ekleme, silme veya miktar değişikliği yapılamaz.
- **OR-10 (İptal Kısıtı):** `Completed` durumundaki siparişler kesinlikle iptal edilemez (BR-020). Yalnızca `Ready` ve `InProgress` durumundaki siparişler gerekçeli iptal edilebilir.
- **OR-11 (Atomik Kayıt Güvencesi):** Sipariş ve sipariş kalemlerinin oluşturulması ve güncellenmesi tek bir veritabanı transaction'ı içerisinde yürütülür; kısmi satır kaydı oluşamaz.
- **OR-12 (Eş Zamanlılık ve Çakışma Yönetimi):** Güncelleme operasyonlarında `RowVersion` damgası doğrulanır. Eş zamanlı çakışmada `DbUpdateConcurrencyException` yakalanarak kullanıcıya anlaşılır hata mesajı döndürülür.

---

## 4. Detaylı Modül Dokümantasyonu

Her bir modülün veri modeli, DTO yapısı, ekran görüntüleri/arayüz tasarımı ve hata senaryoları için ilgili kılavuzlara başvurunuz:
- [Depo Yönetimi (Warehouse Management)](file:///C:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/Docs/WarehouseLayoutManagement.md)
- [Toplama Noktası Yönetimi (Picking Location Management)](file:///C:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/Docs/PickingLocationManagement.md)
- [Ürün Yönetimi (Product Management)](file:///C:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/Docs/ProductManagement.md)
- [Sipariş Yönetimi (Order Management)](file:///C:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/Docs/OrderManagement.md)
- [Sipariş Yaşam Döngüsü (Order Lifecycle)](file:///C:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/Docs/OrderLifecycle.md)
- [Depo Graf Modeli (Warehouse Graph Model)](file:///C:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/Docs/WarehouseGraphModel.md)
