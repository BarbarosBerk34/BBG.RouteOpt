# RouteOpt — Sipariş ve Sipariş Kalemi Yönetimi (Order & OrderLine Management)

Bu doküman, RouteOpt sisteminde siparişlerin (`Order`) ve sipariş kalemlerinin (`OrderLine`) veri mimarisini, servis katmanını, DTO ve ViewModel tasarımlarını, 12 temel iş kuralını (OR-01 .. OR-12), eş zamanlılık (`RowVersion`) yönetimini ve Stitch ekran entegrasyonunu detaylandırmaktadır.

---

## 1. Mimari Genel Bakış

Sipariş yönetimi modülü, rotalama algoritmalarının girdi havuzunu oluşturmak ve gerçek depo operasyonlarını modellemek üzere Clean Architecture katmanlı mimarisine tam uyumlu olarak inşa edilmiştir:

```text
BBG.RouteOpt.Domain/
├── Entities/Order.cs                     # Sipariş başlığı, yaşam döngüsü metotları, RowVersion
└── Entities/OrderLine.cs                 # Sipariş kalemi, miktar, snapshot lokasyon, 1..N sıra

BBG.RouteOpt.Application/
├── Orders/
│   ├── IOrderService.cs                  # Sipariş servis sözleşmesi
│   ├── OrderDto.cs                       # OrderDto, OrderDetailDto, OrderLineDto, OrderProductLookupDto
│   └── CreateOrderDto.cs                 # CreateOrderDto, UpdateOrderDto, OrderFilterDto, vb.
└── Common/ServiceResult.cs               # Sonuç ve hata kapsülleme nesnesi

BBG.RouteOpt.Persistence/
├── Context/RouteOptDbContext.cs          # DbContext ve Fluent API konfigürasyonları
└── Services/OrderService.cs              # EF Core CRUD, OR-01..12 kontrolleri, Concurrency & Transaction

BBG.RouteOpt.WebUI/
├── Controllers/OrdersController.cs       # MVC Controller ([Authorize], [HasPermission], [ValidateAntiForgeryToken])
├── Models/Orders/OrderViewModels.cs      # OrderListViewModel, OrderDetailsViewModel, Create/Edit ViewModels
└── Views/Orders/
    ├── Index.cshtml                      # Stitch KPI kartları, filtreler ve sipariş listesi
    ├── Details.cshtml                    # Sipariş özet metrikleri, kalem tablosu ve zaman çizelgesi
    ├── Create.cshtml                     # Dinamik kalem motoru ve canlı ağırlık/hacim hesaplayıcı
    └── Edit.cshtml                       # Sadece Ready siparişler için kalem düzenleme formu
```

---

## 2. Veri Modeli ve Varlık İlişkileri

### 2.1. Order (Sipariş)
- `WarehouseId` (Guid, zorunlu): Siparişin toplanacağı deponun kimliği.
- `OrderNumber` (nvarchar(50), zorunlu, benzersiz): Sipariş numarası (örn. `SIP-2026-0001`).
- `Status` (OrderStatus, `protected set`): Yaşam döngüsü durumu (`Ready = 1`, `InProgress = 2`, `Completed = 3`, `Cancelled = 4`).
- `Priority` (int, zorunlu): Toplama önceliği (1: Düşük, 2: Normal, 3: Yüksek, 4: Acil).
- `OrderDate` (DateTime, zorunlu): Siparişin sisteme giriş tarihi.
- `PickingStartedAt` (DateTime?, `protected set`): Toplama başlama zamanı (`StartPicking()` ile atanır).
- `PickingCompletedAt` (DateTime?, `protected set`): Toplama tamamlanma zamanı (`CompletePicking()` ile atanır).
- `CompletedByUserId` (Guid?, `protected set`): Toplamayı tamamlayan personelin kimliği.
- `RowVersion` (byte[]?, concurrency token): Eş zamanlı çakışmaları yakalamak için veritabanı satır sürüm damgası.
- `Notes` (nvarchar(1000)?, opsiyonel): Sipariş notları veya iptal gerekçeleri.

### 2.2. OrderLine (Sipariş Kalemi)
- `OrderId` (Guid, zorunlu): Bağlı olduğu sipariş.
- `ProductId` (Guid, zorunlu): Toplanacak ürün.
- `PickingLocationId` (Guid, zorunlu): Kalemin toplanacağı fiziksel adres (**Lokasyon snapshot'ı / OR-06**).
- `Quantity` (int, zorunlu): Toplanacak ürün adedi (Pozitif tam sayı / OR-04).
- `InitialSequence` (int, zorunlu): Kalemin sipariş içindeki başlangıç satır sırası (**1..N kesintisiz / OR-05**).
- `IsPicked` (bool): Toplama personelinin bu kalemi fiziksel olarak sepete koyup koymadığı.
- `PickedAt` (DateTime?): Kalemin toplandığı zaman damgası.

---

## 3. Servis Sözleşmesi ve DTO Yapısı

### 3.1. IOrderService
```csharp
public interface IOrderService
{
    Task<List<OrderDto>> GetAllAsync(OrderFilterDto? filter = null, CancellationToken cancellationToken = default);
    Task<OrderDetailDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ServiceResult<Guid>> CreateAsync(CreateOrderDto dto, string? currentUserName = null, CancellationToken cancellationToken = default);
    Task<ServiceResult> UpdateAsync(UpdateOrderDto dto, string? currentUserName = null, CancellationToken cancellationToken = default);
    Task<ServiceResult> CancelAsync(Guid id, string? reason = null, string? currentUserName = null, CancellationToken cancellationToken = default);
    Task<List<OrderProductLookupDto>> GetAvailableProductsByWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default);
    Task<string> GenerateNextOrderNumberAsync(Guid warehouseId, CancellationToken cancellationToken = default);
}
```

### 3.2. DTO ve Hesaplanan Alanlar
- **`OrderDto`:** Liste görünümü için özet metrikler (`DistinctProductCount`, `TotalItemCount`, `TotalWeight`, `TotalVolume`).
- **`OrderDetailDto`:** Detay sayfası için sipariş başlık bilgileri, zaman damgaları, `RowVersionBase64` ve detaylı `OrderLineDto` koleksiyonu.
- **`OrderLineDto`:** Kalemin ürün bilgileri (`Sku`, `Name`, `Weight`, `Volume`), lokasyon bilgileri (`LocationCode`, `CoordinateText`, `XCoordinate`, `YCoordinate`) ve satır bazlı toplam ağırlık/hacim değerleri.
- **`OrderProductLookupDto`:** Dinamik sipariş satırı seçiminde kullanılan ürün arama nesnesi. Yalnızca seçilen depoya ait, aktif ve erişilebilir StorageRack hücresine bağlı ürünleri getirir.

---

## 4. İş Kuralları Matrisi (OR-01 .. OR-12)

| Kural Kodu | Kural Adı | Kural Tanımı ve Denetim Yeri | İhlal Durumunda Sonuç |
| :--- | :--- | :--- | :--- |
| **OR-01** | Depo Tutarlılığı | Siparişin `WarehouseId`'si ile siparişteki ürünlerin ve toplama noktalarının `WarehouseId`'si birebir aynı olmalıdır. | Sipariş kaydı/güncellemesi reddedilir: `'{Sku}' ürünü siparişin deposuna ait değildir.` |
| **OR-02** | Aktif Ürün Kuralı | Siparişe yalnızca aktif (`Product.IsActive = true`) ürünler eklenebilir. Pasif ürünler lookup'a gelmez ve sunucu tarafında engellenir. | İşlem engellenir: `'{Sku}' ürünü pasif durumdadır.` |
| **OR-03** | Geçerli & Erişilebilir Toplama Noktası | Sipariş kaleminin toplama noktası aktif olmalı (`PickingLocation.IsActive = true`), `StorageRack` hücresine bağlı olmalı ve `WarehouseAccessibilityValidator` BFS kontrolünden geçmelidir. | İşlem engellenir: `'{Sku}' ürününün toplama noktasına Depot üzerinden erişilemiyor.` |
| **OR-04** | Pozitif Miktar | Sipariş kalemindeki `Quantity` değeri 0'dan büyük pozitif tam sayı (`Quantity >= 1`) olmalıdır. | İşlem engellenir: `'{Sku}' için miktar 0'dan büyük olmalıdır.` |
| **OR-05** | Kesintisiz Sıra (1..N) | Kalemlerin `InitialSequence` değerleri sipariş oluşturulurken veya düzenlenirken 1'den başlayarak ardışık ve kesintisiz atanır. | Sistem otomatik olarak 1..N dizilimini normalize eder. |
| **OR-06** | Lokasyon Snapshot (Dondurma) | Kalem kaydedildiği anda `OrderLine.PickingLocationId`, ürünün o anki toplama noktası kimliği olarak sabitlenir. Ürünün ileride başka lokasyona taşınması eski siparişin satırını etkilemez. | Domain seviyesinde snapshot güvencesi sağlanır. |
| **OR-07** | Sipariş İçi Tekil Ürün | Aynı siparişte aynı ürün birden fazla satır olarak eklenemez. Miktar artırımı tek satır üzerinde yapılmalıdır. | İşlem engellenir: `Aynı siparişte aynı ürün birden fazla satır olarak eklenemez.` |
| **OR-08** | Düzenleme Durumu Kısıtı | Yalnızca `Ready` durumundaki siparişler düzenlenebilir. `InProgress`, `Completed` veya `Cancelled` durumundaki siparişler düzenlenemez. | İşlem engellenir: `Yalnızca 'Hazır' durumundaki siparişler düzenlenebilir.` |
| **OR-09** | Kalem Yaşam Döngüsü Kısıtı | Toplama başladığında (`InProgress`), tamamlandığında veya iptal edildiğinde kalemler üzerinde ekleme, silme veya miktar değişikliği yapılamaz. | Controller `Edit` GET/POST action'larında kilitlenir. |
| **OR-10** | İptal Kısıtı | `Completed` durumundaki siparişler kesinlikle iptal edilemez (BR-020). Yalnızca `Ready` ve `InProgress` durumundaki siparişler gerekçeli iptal edilebilir. | İşlem engellenir: `Tamamlanmış bir sipariş iptal edilemez.` |
| **OR-11** | Atomik Transaction | Sipariş ve tüm sipariş kalemleri tek bir veritabanı transaction'ı (`BeginTransactionAsync`) içerisinde kaydedilir. Kalemlerden biri başarısız olursa tüm işlem geri alınır (rollback). | Veritabanında hiçbir zaman kalemsiz veya yarım kalmış sipariş oluşmaz. |
| **OR-12** | Eş Zamanlılık (Concurrency) | Düzenleme işlemlerinde `RowVersion` doğrulanır. Eş zamanlı iki kullanıcının aynı siparişi güncellemesi veya toplayıcının siparişi başlatması durumunda `DbUpdateConcurrencyException` yakalanır. | Kullanıcıya anlaşılır hata mesajı verilir ve sayfa yenilemesi istenir. |

---

## 5. Eş Zamanlılık (Concurrency) ve Hata Yönetimi

1. **RowVersion Damgası:**
   `Order` entity'sinde bulunan `byte[]? RowVersion` alanı SQL Server üzerinde `rowversion` / `timestamp` tipiyle tutulur.
2. **Düzenleme Formuna Token İletimi:**
   `OrdersController.Edit` GET action'ı siparişi çekerken `RowVersion` baytlarını Base64 metnine dönüştürür (`Convert.ToBase64String(order.RowVersion)`) ve forma `<input type="hidden" asp-for="RowVersionBase64" />` olarak yerleştirir.
3. **Kaydetme Anında Doğrulama:**
   Kullanıcı formu gönderdiğinde, `OrderService.UpdateAsync` metodu Base64 token'ını bayt dizisine çevirir ve EF Core Change Tracker'a bildirir:
   ```csharp
   _dbContext.Entry(order).Property(o => o.RowVersion).OriginalValue = dto.RowVersion;
   ```
4. **Çakışma Yakalama:**
   Eğer veritabanındaki `RowVersion` değişmişse, EF Core `SaveChangesAsync` çağrısında `DbUpdateConcurrencyException` fırlatır. Servis bu hatayı yakalar ve kullanıcıya:
   *"Sipariş bilgileri başka bir kullanıcı veya işlem tarafından güncellendi. Lütfen sayfayı yenileyip tekrar deneyiniz."*
   şeklinde dostane bir hata mesajı döndürür.

---

## 6. WebUI ve Stitch Ekran Tasarımı

Arayüz Otika Light Mode (`light light-sidebar theme-white`) ve sağlanan Stitch sipariş prototipleriyle tam uyumlu olarak tasarlanmıştır.

### 6.1. Sipariş Listesi (`Views/Orders/Index.cshtml`)
- **Stitch KPI Kartları:** Sayfanın üst kısmında 5 adet özet kart bulunur:
  - Toplam Sipariş Sayısı
  - Hazır (Ready) Siparişler
  - Toplama Aşamasında (InProgress) Olanlar
  - Tamamlanan (Completed) Siparişler
  - İptal Edilen (Cancelled) Siparişler
- **Arama ve Filtreleme:** Depo seçimi, Durum seçimi, Öncelik seçimi ve Sipariş Numarası / Not arama kutusu.
- **Sipariş Tablosu:** Sipariş Numarası, Depo, Tarih, Durum Rozeti, Öncelik Rozeti, Ürün/Kalem Sayısı, Toplam Ağırlık/Hacim ve Yetki denetimli İşlem Butonları (İncele, Düzenle, İptal Et).
- **İptal Modali:** Bootstrap modali üzerinden kullanıcıdan iptal gerekçesi alınarak güvenli POST işlemi yürütülür.

### 6.2. Sipariş Detayı (`Views/Orders/Details.cshtml`)
- **Başlık ve Metrik Kartları:** Sipariş Numarası, Durum, Öncelik, Depo Adı, Sipariş Tarihi, Kalem Sayısı, Toplam Adet, Toplam Ağırlık (kg), Toplam Hacim ($m^3$).
- **Sipariş Kalemleri Tablosu:** Sıra No (`InitialSequence`), Ürün SKU, Ürün Adı, Toplama Lokasyon Kodu, Izgara Koordinatı (Satır, Sütun, X, Y), Adet, Birim Ağırlık, Toplam Ağırlık, Birim Hacim, Toplam Hacim, Toplanma Durumu.
- **Yaşam Döngüsü Zaman Çizelgesi (Timeline):** Sipariş Oluşturuldu -> Toplama Başlatıldı -> Toplama Tamamlandı aşamalarının tarih ve kullanıcı bilgileriyle görsel gösterimi.

### 6.3. Sipariş Oluşturma (`Views/Orders/Create.cshtml`)
- **Dinamik Kalem Motoru:** İstemci tarafında çalışan etkileşimli JavaScript satır yöneticisi.
- **Canlı Depo Değişimi:** Depo seçildiğinde AJAX ile bir sonraki sipariş numarası otomatik doldurulur ve ilgili depodaki aktif ve erişilebilir ürünler yüklenir. Depo değiştiğinde önceki kalemler tutarlılık (OR-01) gereği temizlenir.
- **Anlık Toplam Hesaplayıcı:** Kalem eklendiğinde veya miktarı değiştirildiğinde toplam kalem, toplam ürün adedi, toplam ağırlık (kg) ve toplam hacim ($m^3$) anında güncellenir.
- **Çift Doğrulama:** Hem istemci tarafında (tekrarlanan ürün engeli, miktar kontrolü) hem sunucu tarafında (OR-01..OR-07) tam doğrulama yapılır.

### 6.4. Sipariş Düzenleme (`Views/Orders/Edit.cshtml`)
- Yalnızca `Ready` durumundaki siparişlerde açılır.
- Mevcut kalemler dinamik JavaScript dizisine aktarılır; kullanıcı yeni kalem ekleyebilir, mevcut kalemlerin miktarını değiştirebilir veya kalem silebilir.
- Gizli `RowVersionBase64` token'ı ile eş zamanlı çakışmalar engellenir.

---

## 7. Yetkilendirme ve Güvenlik

Sipariş ekranları ve endpoint'leri Identity tabanlı `Permissions.Orders.*` izinleriyle korunur:

| Yetki Anahtarı | İzin Tanımı | Atanmış Varsayılan Roller |
| :--- | :--- | :--- |
| `orders.view` | Siparişleri ve detaylarını listeleme/görüntüleme | `Admin`, `WarehouseManager`, `Researcher`, `Viewer` |
| `orders.create` | Yeni sipariş ve kalemlerini tanımlama | `Admin`, `WarehouseManager` |
| `orders.edit` | `Ready` siparişleri ve kalemlerini düzenleme | `Admin`, `WarehouseManager` |
| `orders.cancel` | Siparişleri gerekçeli iptal etme | `Admin`, `WarehouseManager` |

Tüm POST action'ları `[ValidateAntiForgeryToken]` özniteliği ile CSRF saldırılarına karşı korunmaktadır.
