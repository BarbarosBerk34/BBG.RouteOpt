# RouteOpt — Bütünleşik Demo Veri Tohumlama Kılavuzu (Demo Data Seeding)

Bu doküman, RouteOpt akademik rota optimizasyon sisteminde Task 03 kapsamında geliştirilen deterministik, idempotent ve ilişkisel olarak tam tutarlı **Demo Veri Tohumlama (DemoDataSeeder)** altyapısını, veri kataloğunu, ortam izolasyonunu ve güvenlik önlemlerini açıklamaktadır.

---

## 1. Tohumlama Mimarisi ve Yaşam Döngüsü

Demo veri tohumlama altyapısı, uygulamanın Development (Geliştirme) ve Test ortamlarında ek bir konfigürasyona veya manuel veri girişine ihtiyaç duymadan, tüm ekranlarının ve iş kurallarının eksiksiz test edilebilmesi amacıyla tasarlanmıştır.

```text
Uygulama Başlangıcı (Program.cs)
       │
       ▼
Development veya Test Ortamı mı?
       ├── [Hayır - Production] ──► Seeding Kesinlikle Engellenir (Log Warning & Return)
       │
       └── [Evet]
              │
              ▼
       "SeedSettings:EnableDemoData" == true mu?
              ├── [Hayır] ──► Seeding Atlanır (Log Info & Return)
              │
              └── [Evet]
                     │
                     ▼
              Veritabanına Bağlanılabiliyor mu? (CanConnectAsync)
                     ├── [Hayır] ──► Hata Fırlatmadan Atlar (Log Warning & Return)
                     │
                     └── [Evet]
                            │
                            ▼
                     Sıralı Idempotent Tohumlama Adımları:
                     1. SeedRolesAsync()
                     2. SeedUsersAsync()
                     3. SeedWarehousesAndLayoutsAsync()
                     4. SeedPickingLocationsAsync()
                     5. SeedProductsAsync()
                     6. SeedOrdersAsync()
```

### 1.1. Servis Sözleşmesi ve Kayıt
- **Arayüz:** `BBG.RouteOpt.Application.Common.IDemoDataSeeder`
- **İmplementasyon:** `BBG.RouteOpt.Persistence.Seeding.DemoDataSeeder`
- **Yaşam Döngüsü:** `AddScoped<IDemoDataSeeder, DemoDataSeeder>()` ile IoC konteynerine kaydedilir.
- **Tetikleme:** `BBG.RouteOpt.WebUI/Program.cs` içerisinde `app.Services.CreateScope()` açılarak uygulama ayağa kalkarken asenkron olarak yürütülür.

---

## 2. İdempotency (Tekrarlanabilirlik) Garantisi

Seeder'ın en kritik mimari özelliği **tam idempotent** olmasıdır. Uygulama her yeniden başlatıldığında veya seeder tekrar tekrar çalıştırıldığında:

1. **Rol Kontrolü:** `_roleManager.FindByNameAsync(roleName)` ile rol aranır; varsa tekrar eklenmez. Yalnızca eksik olan claim'ler tamamlanır.
2. **Kullanıcı Kontrolü:** `_userManager.FindByNameAsync(userName)` ile kullanıcı aranır; mevcutsa dokunulmaz.
3. **Depo ve Yerleşim Kontrolü:** `_dbContext.Warehouses.FirstOrDefaultAsync(w => w.Code == code)` ile kontrol edilir. Depo mevcutsa ve hücreleri tanımlıysa yerleşim baştan oluşturulmaz.
4. **Toplama Noktası Kontrolü:** `wh.PickingLocations.Any()` ile kontrol edilir; depoda lokasyonlar tanımlıysa atlanır.
5. **Ürün Kontrolü:** `wh.Products.Any()` ile kontrol edilir; depoda ürünler mevcutsa atlanır.
6. **Sipariş Kontrolü:** Sipariş numarası bazında `_dbContext.Orders.AnyAsync(o => o.OrderNumber == orderNum)` ile kontrol edilir; aynı sipariş numarası asla mükerrer eklenmez.

Bu sayede geliştiriciler veritabanını sıfırlamak zorunda kalmadan uygulamayı güvenle yeniden derleyip başlatabilir.

---

## 3. Üretim Ortamı Güvenlik Korumaları ve Ortam İzolasyonu

1. **Ortam Kısıtı (Environment Guard):**
   `DemoDataSeeder.cs` içerisinde en başta ortam denetlenir:
   ```csharp
   if (!_environment.IsDevelopment() && !_environment.IsEnvironment("Test"))
   {
       _logger.LogWarning("DemoDataSeeder yalnızca Development ve Test ortamlarında çalıştırılabilir. Üretim ortamında seeding engellendi.");
       return;
   }
   ```
2. **Konfigürasyon Bayrağı (Feature Toggle):**
   `appsettings.Development.json` içerisinde `"SeedSettings:EnableDemoData": true` bayrağı ile açılıp kapatılabilir.
3. **Parola Güvenliği:**
   Kod tabanında hiçbir sabit (hardcoded) parola tutulmaz. Parola konfigürasyondan okunur:
   ```json
   "SeedSettings": {
     "EnableDemoData": true,
     "DefaultPassword": "<yerel-demo-parolası>"
   }
   ```
4. **Veritabanı Çökme Koruması:**
   Başlangıçta veritabanı sunucusuna erişilemiyorsa uygulama çökertilmez; `CanConnectAsync` ile bağlantı kontrol edilir, erişilemiyorsa uyarı logu basılarak uygulama başlatılmaya devam edilir.

---

## 4. Bütünleşik Demo Veri Kataloğu

### 4.1. 5 Sistem Rolü ve İzinleri
| Rol Adı | Görünen Ad | İzin Sayısı | Temel Görev Kapsamı |
| :--- | :--- | :---: | :--- |
| **`Admin`** | Sistem Yöneticisi | 32 (Tümü) | Kullanıcı, rol, yetki ve tüm CRUD/optimizasyon yönetimi. |
| **`WarehouseManager`** | Depo Yöneticisi | 19 | Depolar, yerleşimler, toplama noktaları, ürünler ve sipariş yönetimi. |
| **`Researcher`** | Araştırmacı | 11 | Rota optimizasyonları ve deney simülasyonları yürütme, salt okunur CRUD. |
| **`Picker`** | Toplama Personeli | 4 | Toplama rotalarını görüntüleme, toplama başlatma ve tamamlama. |
| **`Viewer`** | Görüntüleyici | 7 | Tüm ekranları salt okunur görüntüleme; butonlar ve düzenlemeler kilitlidir. |

### 4.2. 7 Demo Kullanıcı
| Kullanıcı Adı | Ad Soyad | E-Posta | Rol | Durum | Test Amacı |
| :--- | :--- | :--- | :--- | :---: | :--- |
| **`berk.gelenbe`** | Berk Gelenbe | `berk.gelenbe@routeopt.local` | Admin | Aktif | Tam sistem yöneticisi testi |
| **`efe.uzunkaya`** | Efe Uzunkaya | `efe.uzunkaya@routeopt.local` | Researcher | Aktif | Araştırma ve optimizasyon koşu testi |
| **`sude.yilmaz`** | Sude Yılmaz | `sude.yilmaz@routeopt.local` | Researcher | Aktif | Karşılaştırma senaryoları testi |
| **`deniz.hancer`** | Deniz Hançer | `deniz.hancer@routeopt.local` | Picker | Aktif | Sipariş toplama ve tamamlama akışı testi |
| **`mert.demir`** | Mert Demir | `mert.demir@routeopt.local` | WarehouseManager | Aktif | Depo, ürün ve sipariş yönetimi testi |
| **`ayse.kaya`** | Ayşe Kaya | `ayse.kaya@routeopt.local` | Viewer | Aktif | Salt okunur yetki kısıtı testi |
| **`selin.arslan`** | Selin Arslan | `selin.arslan@routeopt.local` | Picker | **Pasif** | Pasif kullanıcı giriş engeli testi |

### 4.3. 3 Depo ve Deterministik Izgara Yerleşimleri
Her depoda tam olarak **1 adet Depot**, koridorlar (`Walkway`), depolama rafları (`StorageRack`), engeller (`Obstacle`) ve paketleme istasyonları (`PackingStation`) bulunur. Hücrelerin tamamı topolojik olarak tutarlı ve BFS erişilebilirdir:

| Depo Kodu | Depo Adı | Izgara Boyutu | Toplam Hücre | Depot Koordinatı | Fiziksel Ölçüler |
| :--- | :--- | :---: | :---: | :---: | :--- |
| **`WH-001`** | Merkez Depo | 12 x 16 | 192 | Satır 0, Sütun 0 | 24.0 m x 32.0 m |
| **`WH-002`** | Bölge Deposu | 10 x 12 | 120 | Satır 0, Sütun 0 | 20.0 m x 24.0 m |
| **`WH-003`** | Büyük Dağıtım Deposu | 20 x 24 | 480 | Satır 0, Sütun 0 | 40.0 m x 48.0 m |

### 4.4. Toplama Noktaları (45 Adet)
- **Dağılım:** Her depo için 15 adet, toplam 45 adet toplama noktası.
- **Topoloji:** Yalnızca `StorageRack` hücrelerine atanmıştır.
- **BFS Erişilebilirliği:** Her noktanın en az bir komşusunda yürünebilir koridor vardır ve o koridor Depot'a kesintisiz 4 yönlü bağlıdır (PL-05 kuralı sağlanmıştır).
- **Çoklu Adres Testi:** Bazı hücrelere 2. seviye kat adresleri (`S01`, `S02`) atanarak 1 hücre -> N lokasyon desteği doğrulanmıştır.

### 4.5. Ürün Kataloğu (72 Adet)
- **Dağılım:** `WH-001` için 24 adet, `WH-002` için 18 adet, `WH-003` için 30 adet.
- **Gerçekçi Parametreler:** Elektronik, Gıda, Kırtasiye, Hırdavat, Tekstil, Kozmetik kategorilerinde gerçekçi ağırlık (kg), hacim ($m^3$) ve boyutlar ($cm$).
- **SKU & Barkod:** Depo bazında benzersiz SKU kodları (`WH-001-SKU-1001`) ve EAN-13 uyumlu barkodlar.
- **Pasif Ürün Örneği:** Her depoda 5. ürün pasif (`IsActive = false`) bırakılmıştır (PR-02 ve PR-09 testleri için).

### 4.6. Siparişler ve Kalemler (25 Adet)
Siparişler, yaşam döngüsünün ve arayüz filtrelerinin eksiksiz sınanabilmesi amacıyla tam olarak aşağıdaki dağılımla tohumlanmıştır:

| Hedef Durum | Sipariş Sayısı | Sipariş Numaraları | Kalem Sayısı Aralığı | Açıklama |
| :--- | :---: | :--- | :---: | :--- |
| **`Ready`** (Hazır) | **15** | `SIP-2026-0001` .. `SIP-2026-0015` | 2 – 6 kalem | Düzenlenebilir, toplanmaya hazır siparişler |
| **`InProgress`** (Toplama Başladı) | **5** | `SIP-2026-0016` .. `SIP-2026-0020` | 2 – 5 kalem | Toplama personeli atanmış, işlemde olan siparişler |
| **`Completed`** (Tamamlandı) | **3** | `SIP-2026-0021` .. `SIP-2026-0023` | 3 – 5 kalem | Tamamlanmış, kalemleri toplanmış (`IsPicked = true`), kilitli siparişler |
| **`Cancelled`** (İptal Edildi) | **2** | `SIP-2026-0024` .. `SIP-2026-0025` | 2 – 4 kalem | Gerekçeli iptal edilmiş siparişler |
| **TOPLAM** | **25** | — | — | — |

Her sipariş kalemi için:
- Ürünün o anki lokasyonu `OrderLine.PickingLocationId` alanına dondurulmuştur (OR-06).
- Başlangıç sıra numarası kesintisiz ardışık (`InitialSequence = 1, 2, ..., N`) atanmıştır (OR-05).
- Tekrarlanan ürün bulunmaz (OR-07).
