# RouteOpt — Mevcut Uygulama Durumu (Current Implementation Status)

Bu doküman, RouteOpt akademik rota optimizasyon sisteminde tamamlanan **Task 01 (Depo ve Yerleşim Yönetimi)** ve **Task 02 (Ürün ve Toplama Noktası Yönetimi)** sonrasındaki güncel mimari durumu, tamamlanan modülleri, yetkilendirme entegrasyonunu ve sonraki görevlere bırakılan kapsam sınırlarını açıklamaktadır.

---

## 1. Genel Durum Özeti

| Katman / Bileşen | Durum | Açıklama |
| :--- | :---: | :--- |
| **Domain Katmanı** | ✅ Tamamlandı | 12 temel entity (`Warehouse`, `WarehouseCell`, `PickingLocation`, `Product`, `Order`, `OptimizationRun`, vb.) ve domain enum'ları eksiksiz mevcuttur. |
| **Application Katmanı** | ✅ Genişletildi | `IWarehouseService`, `IWarehouseLayoutService`, `IPickingLocationService`, `IProductService`, `WarehouseAccessibilityValidator` (BFS), DTO'lar ve `ServiceResult` sonuç deseni eklendi. |
| **Persistence Katmanı** | ✅ Genişletildi | `RouteOptDbContext`, Fluent API konfigürasyonları, `WarehouseService`, `WarehouseLayoutService`, `PickingLocationService` ve `ProductService` EF Core implementasyonları eklendi. |
| **Infrastructure Katmanı** | ⏸️ Hazır | Temel proje yapısı mevcuttur; optimizasyon algoritmaları ve dosya/raporlama servisleri için sonraki görevlerde kullanılacaktır. |
| **WebUI Katmanı (MVC)** | ✅ Genişletildi | ASP.NET Core MVC Otika Light Mode arayüzü; `WarehousesController`, `WarehouseLayoutsController`, `PickingLocationsController`, `ProductsController`, ViewModeller ve Razor View'lar entegre edildi. |
| **Veritabanı & Migration** | ⏸️ Korundu | Mevcut `InitialCreate` migration'ı korunmuştur; şema değişikliği yapılmamıştır ve veritabanı bağlantı dizesi değiştirilmemiştir. |

---

## 2. Katman Bazlı Sorumluluklar ve Dosya Dağılımı

### 2.1. BBG.RouteOpt.Domain
Domain varlıkları hiçbir harici veritabanı veya web kütüphanesine bağımlı değildir:
- `Entities/Warehouse.cs`: Depo başlık verisi (Boyutlar, metrik ölçüler, şablon bağlantısı).
- `Entities/WarehouseCell.cs`: Izgara hücreleri (Satır, sütun, hücre tipi, metrik koordinatlar, erişilebilirlik).
- `Entities/WarehouseTemplate.cs`: Standart yerleşim şablonları.
- `Entities/PickingLocation.cs`: Hücre seviyesinde tanımlanan ürün toplama adresleri (`LocationCode`, `Aisle`, `Rack`, `Shelf`, `Position`, `Side`, `IsActive`).
- `Entities/Product.cs`: Ürün katalog verisi (`Sku`, `Name`, `Barcode`, `Category`, `Weight`, `Volume`, `Dimensions`, `PickingLocationId`, `IsActive`).
- `Enums/WarehouseCellType.cs`: `Walkway` (1), `StorageRack` (2), `Obstacle` (3), `Depot` (4), `PackingStation` (5).
- `Enums/LocationSide.cs`: `None` (0), `Left` (1), `Right` (2).

### 2.2. BBG.RouteOpt.Application
İş mantığı arayüzleri, servis sözleşmeleri, DTO yapıları ve BFS erişilebilirlik denetleyicisi:
- `Common/ServiceResult.cs`: Başarı durumunu (`Succeeded`, `IsSuccess`) ve kullanıcı dostu hata listelerini sarmalayan sonuç nesnesi.
- `Warehouses/IWarehouseService.cs` & `*Dto.cs`: Depo CRUD servis sözleşmesi ve DTO'ları.
- `WarehouseLayouts/IWarehouseLayoutService.cs` & `*Dto.cs`: Depo yerleşimi atomik kaydetme ve sıfırlama sözleşmesi ve DTO'ları.
- `WarehouseLayouts/WarehouseAccessibilityValidator.cs`: 4 yönlü BFS algoritması ile Depot'tan yürünebilir hücreler üzerinden raf komşuluğu erişilebilirlik doğrulaması (PL-05 kuralı).
- `PickingLocations/IPickingLocationService.cs`: Toplama noktası listeleme, detay, oluşturma, güncelleme, silme, pasifleştirme, lookup ve uygun raf hücreleri sorgulama sözleşmesi.
- `PickingLocations/*Dto.cs`: `PickingLocationDto`, `PickingLocationDetailDto`, `CreatePickingLocationDto`, `UpdatePickingLocationDto`, `PickingLocationLookupDto`, `EligibleRackCellDto`.
- `Products/IProductService.cs`: Ürün listeleme, detay, oluşturma, güncelleme, silme, durum değiştirme ve kategori sorgulama sözleşmesi.
- `Products/*Dto.cs`: `ProductDto`, `ProductSummaryDto`, `ProductDetailDto`, `CreateProductDto`, `UpdateProductDto`, `ProductFilterDto`.
- `Authorization/*`: `Permissions` (`Warehouses`, `WarehouseLayouts`, `PickingLocations`, `Products`), `PermissionCatalog`, `IPermissionEvaluator`.

### 2.3. BBG.RouteOpt.Persistence
EF Core sorguları, veri erişimi ve ilişkisel kısıt kontrolleri:
- `Context/RouteOptDbContext.cs`: Domain ve Identity tablolarını yöneten DbContext.
- `Services/WarehouseService.cs`: Depo CRUD operasyonlarını yürüten servis.
- `Services/WarehouseLayoutService.cs`: Izgara hücre yerleşimini atomik transaction ile yöneten servis.
- `Services/PickingLocationService.cs`: PL-01..PL-07 kurallarını (Depo eşleşmesi, StorageRack kontrolü, LocationCode benzersizliği, BFS erişilebilirliği, silme/pasifleştirme koruması) uygulayan servis.
- `Services/ProductService.cs`: PR-01..PR-09 kurallarını (SKU benzersizliği, tek lokasyon, aktif lokasyon eşleşmesi, çoklu ürün desteği, negatif değer engeli, geçmiş sipariş koruması) uygulayan servis.
- `DependencyInjection.cs`: `IPickingLocationService` ve `IProductService` servislerinin Scoped yaşam döngüsüyle kaydedilmesi.

### 2.4. BBG.RouteOpt.WebUI
Kullanıcı arayüzü ve yetki denetimli MVC controller yapısı:
- `Controllers/WarehousesController.cs`: Depo CRUD HTTP endpoint'leri (`[HasPermission]`).
- `Controllers/WarehouseLayoutsController.cs`: 2D yerleşim haritası ve AJAX kaydetme endpoint'leri.
- `Controllers/PickingLocationsController.cs`: Toplama noktası CRUD, durum değiştirme, uygun hücre AJAX ve hücre lokasyon AJAX endpoint'leri (`[HasPermission]`).
- `Controllers/ProductsController.cs`: Ürün CRUD, durum değiştirme ve dinamik lokasyon AJAX endpoint'leri (`[HasPermission]`).
- `Models/PickingLocations/PickingLocationViewModels.cs`: Liste, detay, oluşturma ve düzenleme ViewModel'leri.
- `Models/Products/ProductViewModels.cs`: Liste, detay, oluşturma ve düzenleme ViewModel'leri.
- `Views/PickingLocations/*`: Otika Light Mode & Stitch uyumlu `Index.cshtml`, `Details.cshtml`, `Create.cshtml`, `Edit.cshtml`.
- `Views/Products/*`: Otika Light Mode & Stitch uyumlu `Index.cshtml` (KPI kartları, filtreler), `Details.cshtml`, `Create.cshtml`, `Edit.cshtml`.
- `Views/WarehouseLayouts/Design.cshtml`: 2D yerleşim haritasında raf hücrelerini inceleme, bağlı toplama noktalarını listeleme ve ekleme/düzenleme modali entegrasyonu.
- `Models/Navigation/NavigationMenuProvider.cs`: "Ürünler" (`Products/Index`) ve "Toplama Noktaları" (`PickingLocations/Index`) canlı menü bağlantıları.

---

## 3. Tamamlanan ve Henüz Başlanmayan Özellikler

### 3.1. Tamamlanan Özellikler (Task 01 ve Task 02 Kapsamı)
- [x] Gerçek EF Core veri erişimi ile Depo Listeleme, Detay, Oluşturma, Düzenleme, Silme (`WarehousesController`).
- [x] 2D Depo Izgara Yerleşim Haritası ve Tekil Depot kuralı (`WarehouseLayoutsController`).
- [x] Toplama Noktaları Listeleme, Depoya göre filtreleme (`PickingLocations/Index`).
- [x] Toplama Noktası Detayı ve Bağlı Ürünlerin listelenmesi (`PickingLocations/Details`).
- [x] Yeni Toplama Noktası Tanımlama (`PickingLocations/Create` - GET/POST).
- [x] Toplama Noktası Düzenleme (`PickingLocations/Edit` - GET/POST).
- [x] Toplama Noktası Durum Değiştirme / Aktif-Pasif (`PickingLocations/ToggleStatus` - POST).
- [x] Güvenli Toplama Noktası Silme (`PickingLocations/Delete` - POST).
- [x] PL-01..PL-07 Doğrulama Kuralları (Depo eşleşmesi, StorageRack tipi, LocationCode benzersizliği, BFS erişilebilirliği, silme ve pasifleştirme korumaları).
- [x] Ürün Listeleme, Depo, Kategori, Durum ve SKU/Ad arama filtreleri (`Products/Index`).
- [x] Ürün Detayı (`Products/Details`) ve fiziksel özelliklerin (ağırlık, hacim, boyutlar) gösterimi.
- [x] Yeni Ürün Tanımlama (`Products/Create` - GET/POST) ve dinamik aktif lokasyon seçimi.
- [x] Ürün Düzenleme (`Products/Edit` - GET/POST) ve toplama noktası yeniden atama.
- [x] Ürün Durum Değiştirme / Aktif-Pasif (`Products/ToggleStatus` - POST).
- [x] Güvenli Ürün Silme (`Products/Delete` - POST) ve `OrderLine` koruması.
- [x] PR-01..PR-09 Doğrulama Kuralları (Depo bazlı SKU benzersizliği, tek lokasyon, aktif lokasyon zorunluluğu, çoklu ürün barındırma, negatif olmayan ölçüler, sipariş satırı dondurulmuş lokasyon koruması).
- [x] Depo yerleşim haritası (`WarehouseLayouts/Design.cshtml`) üzerinden raf hücrelerini inceleme ve toplama noktası yönetim modali.
- [x] Otika Light Mode & Stitch prototip kart/tablo tasarımı uyumu.
- [x] Rol tabanlı yetkilendirme (`Permissions.PickingLocations.*`, `Permissions.Products.*`) ve `[ValidateAntiForgeryToken]` koruması.

### 3.2. Gelecek Görevlere Bırakılan Kapsam Sınırları (Task 02 Dışı)
- [ ] **Sipariş Yönetimi (Order & OrderLine CRUD):** Sipariş oluşturma, kalem yönetimi ve önceliklendirme (Task 03).
- [ ] **Graf Oluşturma:** Depo ızgarasından yürünebilir rota grafı çıkarma (Task 04).
- [ ] **Dijkstra En Kısa Yol Algoritması:** Düğümler arası en kısa mesafe matrisi hesabı (Task 04).
- [ ] **Sezgisel Rota Optimizasyon Algoritmaları:** Nearest Neighbor (NN) ve 2-opt yerel arama (Task 05).
- [ ] **Deney ve Kıyaslama Motoru:** Sentetik siparişler ve toplu simülasyon koşuları (Task 06).
