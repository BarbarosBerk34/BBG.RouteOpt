# RouteOpt — Ürün Yönetimi (Product Management)

Bu doküman, RouteOpt akademik rota optimizasyon sisteminde tamamlanan **Ürün (Product / SKU) Yönetimi** altyapısını, mimarisini, sunucu tarafı iş kurallarını (PR-01 .. PR-09), Stitch prototip arayüz entegrasyonunu ve WebUI bileşenlerini detaylandırmaktadır.

---

## 1. Mimari Yapı ve Sorumluluk Dağılımı

Ürün yönetimi, Clean Architecture katmanları boyunca şu bileşenlerle hayata geçirilmiştir:

```text
BBG.RouteOpt.Domain/
└── Entities/Product.cs                       # Ürün varlık modeli (SKU, fiziksel ölçüler, PickingLocationId)

BBG.RouteOpt.Application/
└── Products/
    ├── IProductService.cs                    # Ürün servis sözleşmesi
    ├── ProductDto.cs                         # Ürün listeleme ve tablo DTO
    ├── ProductSummaryDto.cs                  # Toplama noktası ve ilişkili yerlerde özet DTO
    ├── ProductDetailDto.cs                   # Topolojik ve lokasyon detaylı ürün DTO
    ├── CreateProductDto.cs                   # Yeni ürün girdi modeli
    ├── UpdateProductDto.cs                   # Ürün güncelleme girdi modeli
    └── ProductFilterDto.cs                   # Çok kriterli arama ve filtreleme DTO

BBG.RouteOpt.Persistence/
├── Services/ProductService.cs                # EF Core CRUD ve PR-01..PR-09 kural yürütücüsü
└── Configurations/ProductConfiguration.cs    # Fluent API ilişkisel kısıtları

BBG.RouteOpt.WebUI/
├── Controllers/ProductsController.cs         # MVC Controller ([Authorize], [HasPermission])
├── Models/Products/ProductViewModels.cs      # Liste (KPI kartları), detay, oluşturma ve düzenleme modelleri
└── Views/Products/
    ├── Index.cshtml                          # Stitch & Otika uyumlu KPI kartlı ürün tablosu
    ├── Details.cshtml                        # Teknik, fiziksel ölçü ve lokasyon eşleşme kartları
    ├── Create.cshtml                         # Dinamik aktif toplama noktası seçicili form
    └── Edit.cshtml                           # Lokasyon transferi ve özellik güncelleme formu
```

---

## 2. Domain Modeli ve Kardinalite

`Product` entity'si aşağıdaki temel alanları içerir:

| Alan | Tip | Kısıt / Açıklama |
| :--- | :--- | :--- |
| `Id` | `Guid` | Birincil anahtar (PK). |
| `WarehouseId` | `Guid` | Bağlı olduğu depo (FK, `DeleteBehavior.Restrict`). |
| `PickingLocationId` | `Guid` | Bağlı olduğu toplama noktası (FK, `DeleteBehavior.Restrict`). |
| `Sku` | `string` | Stok Kodu / SKU (Zorunlu, max 50 karakter). |
| `Name` | `string` | Ürün adı (Zorunlu, max 150 karakter). |
| `Barcode` | `string?` | Barkod (EAN/UPC, opsiyonel, max 50). |
| `Description` | `string?` | Açıklama (Opsiyonel, max 500). |
| `Category` | `string?` | Kategori (Opsiyonel, max 100). |
| `Weight` | `double` | Ağırlık (kg, negatif olamaz, min: 0). |
| `Volume` | `double` | Hacim (m³, negatif olamaz, min: 0). |
| `Width` | `double` | Genişlik (cm, negatif olamaz, min: 0). |
| `Height` | `double` | Yükseklik (cm, negatif olamaz, min: 0). |
| `Depth` | `double` | Derinlik (cm, negatif olamaz, min: 0). |
| `IsActive` | `bool` | Aktiflik bayrağı (Varsayılan: `true`). |

### Kardinalite ve İlişkiler:
- `Product` (N) <---> (1) `Warehouse`: Ürün tek bir depoya aittir.
- `Product` (N) <---> (1) `PickingLocation`: Her ürünün tam olarak bir fiziksel toplama noktası vardır (`DeleteBehavior.Restrict`).
- `Product` (1) <---> (N) `OrderLine`: Sipariş kalemleri ürünü referans alır (`DeleteBehavior.Restrict`).

---

## 3. Sunucu Tarafı Doğrulamalar ve İş Kuralları (PR-01 .. PR-09)

`ProductService` içerisinde uygulanan kontroller:

### PR-01 — SKU Benzersizliği
`(WarehouseId, Sku)` kombinasyonu depo içinde benzersiz olmalıdır. Aynı SKU farklı depolarda bulunabilir:
> *"Bu depoda '{Sku}' stok kodlu bir ürün zaten mevcuttur."*

### PR-02 — Tek Toplama Noktası
Her ürünün zorunlu olarak tam bir `PickingLocationId` değeri bulunmalıdır. Paralel veya çoklu lokasyon modeli oluşturulmamıştır.

### PR-03 — Depo ve Lokasyon Eşleşmesi
Seçilen toplama noktasının `WarehouseId`'si ile ürünün `WarehouseId`'si birebir aynı olmalıdır. Farklı depoya ait toplama noktası seçilemez:
> *"Seçilen toplama noktası belirtilen depoya ait değildir."*

### PR-04 — Aktif Toplama Noktası
Yeni ürün kaydında veya ürünün toplama noktası değiştirildiğinde, hedef toplama noktası aktif (`IsActive == true`) olmalıdır:
> *"Ürün yalnızca aktif durumdaki bir toplama noktasına bağlanabilir (PR-04)."*

### PR-05 — Çoklu Ürün Desteği
Bir toplama noktasına birden fazla ürün atanabilir; sistem aynı adreste çoklu SKU bulunmasını engellemez.

### PR-06 — Fiziksel Değerlerin Geçerliliği
Ağırlık, hacim, genişlik, yükseklik ve derinlik sayısal değerleri negatif olamaz (`>= 0`):
> *"Ağırlık, hacim ve boyut değerleri negatif olamaz (PR-06)."*

### PR-07 — Silme Koruması (`DeleteBehavior.Restrict`)
Geçmiş sipariş satırlarında (`OrderLine`) yer alan ürünlerin silinmesi iş kuralları gereği kesinlikle engellenir:
> *"Bu ürün {N} adet sipariş satırında yer almaktadır ve silinemez (PR-07)."*

### PR-08 — Dondurulmuş Fiziksel Lokasyon Koruması
Bir ürünün toplama noktası değiştirildiğinde (lokasyon transferi), geçmiş sipariş satırlarındaki (`OrderLine.PickingLocationId`) dondurulmuş fiziksel referanslar değiştirilmez; sadece `Product.PickingLocationId` güncellenir.

### PR-09 — Aktiflik / Pasiflik Tutarlılığı
- Bağlı olduğu toplama noktası pasif olan bir ürün aktifleştirilemez:
  > *"Bağlı olduğu toplama noktası ({LocationCode}) pasif olan bir ürün aktifleştirilemez (PR-09)."*
- Aktif ürün bağlı olan bir toplama noktasının pasifleştirilmesi `PL-07` gereği engellenir.

---

## 4. WebUI ve Stitch Prototip Tasarım Entegrasyonu

`Views/Products/Index.cshtml` ekranı `stitch_routeopt_depo_yerle_imi_y_netimi/r_nler_ve_toplama_noktalar_final/code.html` prototipine uygun olarak Otika Light Mode bileşenleriyle zenginleştirilmiştir:

1. **4 Adet KPI / İstatistik Kartı:**
   - **Toplam Ürün:** Depoda/sistemde kayıtlı toplam ürün adedi.
   - **Eşleşmiş (Lokasyon Aktif):** Toplama noktası aktif olan ürün adedi.
   - **Pasif Lokasyonlu:** Toplama noktası pasifleşmiş olan ve ilgi gerektiren ürün adedi.
   - **Aktif Ürünler:** Satışa/toplamaya hazır aktif ürün adedi.
2. **Çoklu Arama ve Filtreleme Barı:**
   - Depo seçimi dropdown'ı.
   - Kategori filtresi dropdown'ı.
   - SKU veya Ürün Adı canlı metin arama kutusu.
   - Filtre temizleme butonu.
3. **Ürün Listesi Tablosu:**
   - SKU kodu ve Barkod rozeti.
   - Ürün adı ve açıklama.
   - Depo kodu rozeti.
   - Kategori rozeti.
   - Toplama noktası kodu (`LocationCode`) ve ızgara koordinatı (`R:..., C:...`), toplama noktası detayına tıklanabilir link.
   - Fiziksel ölçüler (Ağırlık ve GxYxD boyutları).
   - Aktif/Pasif durum rozeti.
   - İşlemler menüsü: Detay, Düzenleme, Durum Değiştirme (Aktif/Pasif), Güvenli Silme Modalı.

---

## 5. HTTP Endpoint Kataloğu ve İzinler

Tüm uç noktalar `Permissions.Products` izinleriyle korunmaktadır:

| Metot | URL | İzin Anahtarı | İşlem |
| :--- | :--- | :--- | :--- |
| `GET` | `/Products` | `products.view` | Filtrelenebilir ürün listesi ve KPI sayaçları. |
| `GET` | `/Products/Details/{id}` | `products.view` | Ürün detay sayfası ve fiziki ölçü kartları. |
| `GET` | `/Products/Create` | `products.create` | Yeni ürün formu (dinamik aktif lokasyon seçicili). |
| `POST` | `/Products/Create` | `products.create` | Yeni ürün kaydetme (PR-01..PR-06 denetimli). |
| `GET` | `/Products/Edit/{id}` | `products.edit` | Ürün düzenleme formu (lokasyon transferli). |
| `POST` | `/Products/Edit/{id}` | `products.edit` | Güncelleme kaydetme (PR-08 denetimli). |
| `POST` | `/Products/ToggleStatus/{id}` | `products.edit` | Durum değiştirme (PR-09 denetimli). |
| `POST` | `/Products/Delete` | `products.delete` | Güvenli silme (PR-07 denetimli modal formu). |
| `GET` | `/Products/GetLocationsByWarehouse` | `[Authorize]` | AJAX: Depoya ait aktif toplama noktalarını döner. |
