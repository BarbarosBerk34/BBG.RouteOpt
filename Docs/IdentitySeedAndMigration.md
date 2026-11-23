# RouteOpt — Identity Tohumlama ve İlk Migration (Seed & InitialCreate Migration)

Bu doküman, RouteOpt projesinde oluşturulan `InitialCreate` migration'ının içeriğini, EF Core şemasını, sabit ID'li başlangıç verilerini ve tohumlama stratejisini detaylandırmaktadır.

---

## 1. Migration Genel Bilgileri

- **Migration Adı:** `InitialCreate`
- **Oluşturulan Dosya Adı:** `BBG.RouteOpt.Persistence/Migrations/20261118125323_InitialCreate.cs`
- **Model Snapshot:** `BBG.RouteOpt.Persistence/Migrations/RouteOptDbContextModelSnapshot.cs`
- **Hedef Proje (Project):** `BBG.RouteOpt.Persistence`
- **Başlangıç Projesi (Startup Project):** `BBG.RouteOpt.WebUI`
- **Migration Komutu:**
  ```powershell
  dotnet ef migrations add InitialCreate --project BBG.RouteOpt.Persistence --startup-project BBG.RouteOpt.WebUI
  ```

> [!CAUTION]
> **MİGRATİON KESİNLİKLE VERİTABANINA UYGULANMAMIŞTIR.**
> Proje gereksinimleri ve güvenlik kısıtları uyarınca:
> - `dotnet ef database update` komutu **çalıştırılmamıştır**.
> - `Database.Migrate()` veya `EnsureCreated()` metotları çağrılmamıştır.
> - SQL Server üzerinde herhangi bir şema oluşturma veya yazma işlemi gerçekleştirilmemiştir.
> - Veritabanına uygulanması işlemi sonraki geliştirme veya DevOps aşamasına bırakılmıştır.

---

## 2. Şema Yapısı ve Tablolar

Migration hem Domain hem de ASP.NET Core Identity varlıklarını eksiksiz içerir:

### 2.1. Domain Tabloları
- `WarehouseTemplates` (Depo Şablonları)
- `Warehouses` (Depo Tanımları)
- `WarehouseCells` (Depo Izgara ve Hücre Tanımları)
- `PickingLocations` (Toplama Noktaları ve Raf Adresleri)
- `Products` (Ürün Kataloğu ve Boyutları)
- `Orders` (Siparişler - `RowVersion: byte[] [concurrency token]` alanı içerir)
- `OrderLines` (Sipariş Kalemleri)
- `OptimizationRuns` (Optimizasyon Çalıştırmaları)
- `OptimizationResults` (Optimizasyon Rota Çıktıları)
- `ExperimentScenarios` (Deney Senaryoları)
- `ExperimentRuns` (Deney Koşuları)
- `ExperimentResults` (Deney Kıyaslama Sonuçları)

### 2.2. Identity Tabloları (Varsayılan `AspNet` Önekleri Kaldırılmıştır)
| Tablo Adı | Entity Tipi | Özel Alanlar ve Kurallar |
| :--- | :--- | :--- |
| **`User`** | `AppUser` | `FullName` (nvarchar(150), zorunlu), `IsActive` (bit, zorunlu, default `true`), `CreatedAt`, `UpdatedAt`. |
| **`Role`** | `AppRole` | `DisplayName` (nvarchar(100), zorunlu), `Description` (nvarchar(500), isteğe bağlı), `CreatedAt`. |
| **`UserRole`** | `IdentityUserRole<Guid>` | Composite PK: `(UserId, RoleId)`. |
| **`RoleClaim`** | `IdentityRoleClaim<Guid>` | Rol yetkileri (`ClaimType = "permission"`). |
| **`UserClaim`** | `IdentityUserClaim<Guid>` | Kullanıcı özel claim kayıtları. |
| **`UserLogin`** | `IdentityUserLogin<Guid>` | Harici kimlik sağlayıcı kayıtları. |
| **`UserToken`** | `IdentityUserToken<Guid>` | Güvenlik token kayıtları. |

---

## 3. Sabit Başlangıç Rolleri (`Role` Seed)

Tekrarlanabilir ve çakışmasız tohumlama için sabit `Guid` değerleri kullanılmıştır:

| Rol Adı (`Name`) | NormalizedName | DisplayName | Sabit Guid (`Id`) | ConcurrencyStamp | Açıklama |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **`Admin`** | `ADMIN` | Sistem Yöneticisi | `11111111-1111-1111-1111-111111111111` | `30000000-0000-0000-0000-000000000001` | Kullanıcıları, rolleri, yetkileri ve tüm sistem modüllerini yönetir. |
| **`WarehouseManager`** | `WAREHOUSEMANAGER` | Depo Yöneticisi | `22222222-2222-2222-2222-222222222222` | `30000000-0000-0000-0000-000000000002` | Depoları, ürünleri, toplama noktalarını ve siparişleri yönetir. |
| **`Researcher`** | `RESEARCHER` | Araştırmacı | `33333333-3333-3333-3333-333333333333` | `30000000-0000-0000-0000-000000000003` | Rota optimizasyonlarını ve akademik deneyleri yürütür, sonuçları analiz eder. |
| **`Picker`** | `PICKER` | Toplama Personeli | `44444444-4444-4444-4444-444444444444` | `30000000-0000-0000-0000-000000000004` | Yetkili olduğu toplama rotalarını görüntüler ve sipariş toplama işlemlerini gerçekleştirir. |

---

## 4. Sabit Başlangıç Kullanıcıları (`User` Seed)

Başlangıç kullanıcılarının parolaları ASP.NET Core Identity `PasswordHasher<AppUser>` ile önceden hesaplanmış olup, migration içerisine sabit PBKDF2 formatında hash değerleri yazılmıştır.

| UserName | FullName | Rolü | Sabit Guid (`Id`) | Sabit SecurityStamp | İlk Parola |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **`admin`** | Sistem Yöneticisi | Admin | `aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa` | `10000000-0000-0000-0000-000000000001` | `admin_123*-*` |
| **`warehousemanager`** | Depo Yöneticisi | WarehouseManager | `bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb` | `10000000-0000-0000-0000-000000000002` | `warehousemanager_123*-*` |
| **`researcher`** | Araştırmacı | Researcher | `cccccccc-cccc-cccc-cccc-cccccccccccc` | `10000000-0000-0000-0000-000000000003` | `researcher_123*-*` |
| **`picker`** | Depo Toplama Personeli | Picker | `dddddddd-dddd-dddd-dddd-dddddddddddd` | `10000000-0000-0000-0000-000000000004` | `picker_123*-*` |

### Sabit PasswordHash Değerleri:
- **`admin`:** `AQAAAAIAAYagAAAAENig/FW4y6NnDSOuhEY7a+PWWaRJmQqr5Ny1Bu/JDHxFY8KezTrCawyKsa5Nj1P/JA==`
- **`warehousemanager`:** `AQAAAAIAAYagAAAAEFItkRWL5FclpDWvtD7ozAYbcVaFdJZ8ZwQAZF7OXvQx4zsBQABIXP8WuRJvwHaU0w==`
- **`researcher`:** `AQAAAAIAAYagAAAAEMeMlMO48hzQ5SyBx1c9ObbPCv0w+UDVMEy079qpq5TsspA9L+49EATvp0NefT0a5A==`
- **`picker`:** `AQAAAAIAAYagAAAAEG2iHyaNpryhOtspkCUkS9brtvpZAiDMdEpRXPkAqwTsRzv4wCVxmR1woSmdDeUAkg==`

> [!NOTE]
> Bu hesaplar akademik geliştirme ve doğrulama ortamı içindir. Uygulama canlıya alınmadan önce bu parolaların değiştirilmesi önerilir. Kullanıcılar giriş yaptıktan sonra üst menüdeki "Parola Değiştir" ekranından kendi parolalarını değiştirebilirler.

---

## 5. Başlangıç Yetki Kayıtları (`RoleClaim` Seed)

Veritabanında `RoleClaim` tablosuna toplam **66 adet** tekil kayıt tohumlanmıştır. Her kayıt için sıralı, sabit tam sayı birincil anahtar (`Id = 1, 2, ..., 66`) atanmıştır:

1. **Admin Rolü (`Id: 1 – 32`):**
   Katalogda yer alan 32 iznin tamamı tek tek oluşturulmuştur.
2. **WarehouseManager Rolü (`Id: 33 – 51`):**
   `dashboard.view`, `warehouses.*` (4 izin), `warehouseLayouts.*` (2 izin), `products.*` (4 izin), `pickingLocations.*` (2 izin), `orders.*` (4 izin), `optimizations.view`, `optimizations.execute` olmak üzere toplam 19 izin.
3. **Researcher Rolü (`Id: 52 – 62`):**
   `dashboard.view`, `warehouses.view`, `warehouseLayouts.view`, `products.view`, `pickingLocations.view`, `orders.view`, `optimizations.view`, `optimizations.execute`, `experiments.view`, `experiments.manage`, `experiments.execute` olmak üzere toplam 11 izin.
4. **Picker Rolü (`Id: 63 – 66`):**
   `dashboard.view`, `picking.view`, `picking.start`, `picking.complete` olmak üzere toplam 4 izin.

---

## 6. Seed Tutarlılığı ve Geri Alınabilirlik (Up & Down)

Migration dosyasında:
- `Up()` metodu: Tabloları oluşturur, indeksleri tanımlar ve `InsertData` ile rolleri, kullanıcıları, kullanıcı-rol bağlantılarını ve rol claim'lerini sırasıyla ekler.
- `Down()` metodu: İlişkisel bağımlılıkların (FK) ters sıralamasıyla tabloları kaldırır.
- Tüm seed kayıtları sabit ID'lerle oluşturulduğu için migration'ın geri alınması veya yeniden oluşturulması durumunda veri çakışması yaşanmaz.
