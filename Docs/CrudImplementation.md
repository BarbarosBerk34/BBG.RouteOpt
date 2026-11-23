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

### 2.2. Toplama Noktası Endpoint'leri (`PickingLocationsController`)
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

---

## 4. Detaylı Modül Dokümantasyonu

Her bir modülün veri modeli, DTO yapısı, ekran görüntüleri/arayüz tasarımı ve hata senaryoları için ilgili kılavuzlara başvurunuz:
- [Depo Yönetimi (Warehouse Management)](file:///C:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/Docs/WarehouseLayoutManagement.md)
- [Toplama Noktası Yönetimi (Picking Location Management)](file:///C:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/Docs/PickingLocationManagement.md)
- [Ürün Yönetimi (Product Management)](file:///C:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/Docs/ProductManagement.md)
