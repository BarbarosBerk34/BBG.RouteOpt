# RouteOpt — Yetki Kataloğu ve Rol Matrisi (Permission Catalog & Role Matrix)

Bu doküman, RouteOpt uygulamasında tanımlanan tüm merkezi yetki sabitlerini (`Permissions`), yetki kataloğunu (`PermissionCatalog`), rol yetki matrisini ve RoleClaim yönetim kurallarını açıklamaktadır.

---

## 1. Yetki Yapısı ve İsimlendirme Standardı

RouteOpt yetki anahtarları `modul.islem` hiyerarşisinde küçük harfli ve nokta ayraçlı olarak tanımlanmıştır. Tüm yetkiler `BBG.RouteOpt.Application.Authorization.Permissions` statik sınıfında sabit olarak yer alır.

Claim Tipi:
```csharp
CustomClaimTypes.Permission = "permission"
```

---

## 2. Merkezi Yetki Kataloğu (32 Yetki)

| Modül / Grup | Yetki Anahtarı (`Key`) | Türkçe Görünen Ad (`DisplayName`) | Açıklama (`Description`) |
| :--- | :--- | :--- | :--- |
| **Dashboard** | `dashboard.view` | Dashboard Görüntüleme | Sistem özet göstergelerini ve istatistikleri görüntüleme yetkisi. |
| **Depo Yönetimi** | `warehouses.view` | Depoları Görüntüleme | Depo ve fiziki alan tanımlarını listeleme ve detaylarını inceleme yetkisi. |
| **Depo Yönetimi** | `warehouses.create` | Yeni Depo Oluşturma | Sisteme yeni depo ve depo şablonu ekleme yetkisi. |
| **Depo Yönetimi** | `warehouses.edit` | Depo Düzenleme | Mevcut depo bilgilerini ve yapılandırmalarını güncelleme yetkisi. |
| **Depo Yönetimi** | `warehouses.delete` | Depo Silme | Sistemdeki depoları arşivleme veya silme yetkisi. |
| **Depo Yönetimi** | `warehouseLayouts.view` | Depo Yerleşimlerini Görüntüleme | Depo grid, koridor ve hücre haritalarını inceleme yetkisi. |
| **Depo Yönetimi** | `warehouseLayouts.manage` | Depo Yerleşimlerini Yönetme | Depo koridor, hücre tipi ve topoloji yerleşimlerini düzenleme yetkisi. |
| **Ürün Yönetimi** | `products.view` | Ürünleri Görüntüleme | Ürün kataloğunu ve stok kalemlerini listeleme yetkisi. |
| **Ürün Yönetimi** | `products.create` | Yeni Ürün Tanımlama | Kataloğa yeni ürün ve SKU ekleme yetkisi. |
| **Ürün Yönetimi** | `products.edit` | Ürün Düzenleme | Ürün bilgilerini, boyutlarını ve özelliklerini güncelleme yetkisi. |
| **Ürün Yönetimi** | `products.delete` | Ürün Silme | Ürün kayıtlarını arşivleme veya sistemden kaldırma yetkisi. |
| **Ürün Yönetimi** | `pickingLocations.view` | Toplama Noktalarını Görüntüleme | Ürünlerin atandığı raf ve toplama adreslerini listeleme yetkisi. |
| **Ürün Yönetimi** | `pickingLocations.manage` | Toplama Noktalarını Yönetme | Hücrelere ürün atama ve toplama lokasyonlarını güncelleme yetkisi. |
| **Sipariş Yönetimi** | `orders.view` | Siparişleri Görüntüleme | Toplama siparişlerini ve sipariş kalemlerini inceleme yetkisi. |
| **Sipariş Yönetimi** | `orders.create` | Yeni Sipariş Oluşturma | Sisteme manuel veya toplu sipariş girişi yapma yetkisi. |
| **Sipariş Yönetimi** | `orders.edit` | Sipariş Düzenleme | Bekleyen sipariş bilgilerini ve önceliklerini güncelleme yetkisi. |
| **Sipariş Yönetimi** | `orders.cancel` | Sipariş İptal Etme | Henüz toplanmamış siparişleri iptal etme yetkisi. |
| **Rota Optimizasyonu** | `optimizations.view` | Optimizasyonları Görüntüleme | Rota optimizasyon çalışmalarını ve sonuç analizlerini inceleme yetkisi. |
| **Rota Optimizasyonu** | `optimizations.execute` | Optimizasyon Çalıştırma | Sipariş toplama algoritmalarını (TSP, Heuristic vb.) koşturma yetkisi. |
| **Deney Yönetimi** | `experiments.view` | Deneyleri Görüntüleme | Akademik deney senaryolarını ve kıyaslama raporlarını görüntüleme yetkisi. |
| **Deney Yönetimi** | `experiments.manage` | Deney Senaryolarını Yönetme | Yeni deney parametreleri ve senaryo setleri oluşturma yetkisi. |
| **Deney Yönetimi** | `experiments.execute` | Deney Çalıştırma | Toplu kıyaslama ve benzetim deneylerini başlatma yetkisi. |
| **Toplama İşlemleri** | `picking.view` | Toplama Rotalarını Görüntüleme | Operatör bazlı veya aktif toplama rotalarını görüntüleme yetkisi. |
| **Toplama İşlemleri** | `picking.start` | Toplamayı Başlatma | Sipariş toplama sürecini sahada aktif hale getirme yetkisi. |
| **Toplama İşlemleri** | `picking.complete` | Toplamayı Tamamlama | Sipariş toplama işlemini onaylayıp tamamlama yetkisi. |
| **Kullanıcı Yönetimi** | `users.view` | Kullanıcıları Görüntüleme | Sistem kullanıcılarını ve rollerini listeleme yetkisi. |
| **Kullanıcı Yönetimi** | `users.create` | Kullanıcı Oluşturma | Sisteme yeni kullanıcı ekleme ve ilk rol atamasını yapma yetkisi. |
| **Kullanıcı Yönetimi** | `users.edit` | Kullanıcı Düzenleme | Kullanıcı bilgilerini, rollerini ve parolasını güncelleme yetkisi. |
| **Kullanıcı Yönetimi** | `users.deactivate` | Kullanıcı Durumunu Yönetme (Aktif/Pasif) | Kullanıcı hesaplarını askıya alma veya yeniden aktifleştirme yetkisi. |
| **Rol Yönetimi** | `roles.view` | Rolleri Görüntüleme | Sistemdeki rolleri ve atanmış kullanıcı sayılarını listeleme yetkisi. |
| **Rol Yönetimi** | `roles.manage` | Rol Tanımlarını Yönetme | Yeni özel rol oluşturma, rol adı ve açıklamalarını düzenleme yetkisi. |
| **Rol Yönetimi** | `roles.permissions.manage` | Rol İzinlerini Yönetme | Rollere ait yetki/izin (RoleClaim) matrisini güncelleme yetkisi. |

---

## 3. Rol Yetki Matrisi (Başlangıç Dağılımı)

| Yetki Anahtarı | `Admin` (32 Yetki) | `WarehouseManager` (19 Yetki) | `Researcher` (11 Yetki) | `Picker` (4 Yetki) |
| :--- | :---: | :---: | :---: | :---: |
| `dashboard.view` | ✅ | ✅ | ✅ | ✅ |
| `warehouses.view` | ✅ | ✅ | ✅ | ❌ |
| `warehouses.create` | ✅ | ✅ | ❌ | ❌ |
| `warehouses.edit` | ✅ | ✅ | ❌ | ❌ |
| `warehouses.delete` | ✅ | ✅ | ❌ | ❌ |
| `warehouseLayouts.view` | ✅ | ✅ | ✅ | ❌ |
| `warehouseLayouts.manage` | ✅ | ✅ | ❌ | ❌ |
| `products.view` | ✅ | ✅ | ✅ | ❌ |
| `products.create` | ✅ | ✅ | ❌ | ❌ |
| `products.edit` | ✅ | ✅ | ❌ | ❌ |
| `products.delete` | ✅ | ✅ | ❌ | ❌ |
| `pickingLocations.view` | ✅ | ✅ | ✅ | ❌ |
| `pickingLocations.manage` | ✅ | ✅ | ❌ | ❌ |
| `orders.view` | ✅ | ✅ | ✅ | ❌ |
| `orders.create` | ✅ | ✅ | ❌ | ❌ |
| `orders.edit` | ✅ | ✅ | ❌ | ❌ |
| `orders.cancel` | ✅ | ✅ | ❌ | ❌ |
| `optimizations.view` | ✅ | ✅ | ✅ | ❌ |
| `optimizations.execute` | ✅ | ✅ | ✅ | ❌ |
| `experiments.view` | ✅ | ❌ | ✅ | ❌ |
| `experiments.manage` | ✅ | ❌ | ✅ | ❌ |
| `experiments.execute` | ✅ | ❌ | ✅ | ❌ |
| `picking.view` | ✅ | ❌ | ❌ | ✅ |
| `picking.start` | ✅ | ❌ | ❌ | ✅ |
| `picking.complete` | ✅ | ❌ | ❌ | ✅ |
| `users.view` | ✅ | ❌ | ❌ | ❌ |
| `users.create` | ✅ | ❌ | ❌ | ❌ |
| `users.edit` | ✅ | ❌ | ❌ | ❌ |
| `users.deactivate` | ✅ | ❌ | ❌ | ❌ |
| `roles.view` | ✅ | ❌ | ❌ | ❌ |
| `roles.manage` | ✅ | ❌ | ❌ | ❌ |
| `roles.permissions.manage` | ✅ | ❌ | ❌ | ❌ |

---

## 4. Yetkilerin Veritabanında Saklanması (`RoleClaim`)

RouteOpt mimarisinde kullanıcılar yetkilerini doğrudan kullanıcı iddiaları (UserClaim) üzerinden değil, **rollerine atanmış `RoleClaim` kayıtları** üzerinden devralır.

- **Tablo:** `RoleClaim` (`IdentityRoleClaim<Guid>`)
- **`ClaimType`:** `"permission"`
- **`ClaimValue`:** Katalogda tanımlı geçerli yetki anahtarı (örn: `warehouses.view`)
- **`RoleId`:** İlgili rolün benzersiz Guid değeri

### Kurallar:
1. **Wildcard Yasağı:** Veritabanına `warehouses.*` gibi joker karakterli kayıtlar yazılmaz. Her yetki açık ve tekil olarak kaydedilir.
2. **Katalog Bütünlüğü:** Katalogda tanımlı olmayan yetki anahtarları `RoleClaim` tablosuna eklenemez.
3. **Tekrarsız Kayıt:** Bir role aynı yetki birden fazla kez eklenemez (`distinct`).
4. **Kullanıcıya Doğrudan Permission Vermeme:** Başlangıç tohumlamasında ve kullanıcı yönetiminde kullanıcılara doğrudan permission claim'i eklenmez; roller atanır.
