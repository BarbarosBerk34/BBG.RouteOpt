# RouteOpt — Kimlik ve Yetkilendirme Mimarisi (Identity & Authorization)

Bu doküman, RouteOpt projesinde yapılandırılan ASP.NET Core Identity altyapısını, veritabanı tablo adlandırma kurallarını, rollerini ve yetkilendirme yaklaşımını açıklamaktadır.

---

## 1. Identity Modeli ve Katman Mimarisi

Clean Architecture ilkeleri uyarınca:
- **Domain Katmanı Bağımsızlığı**: Domain katmanı ASP.NET Core Identity sınıflarına (`IdentityUser`, `IdentityRole` vb.) kesinlikle bağımlı değildir.
- **Persistence Katmanı**: Özelleştirilmiş `AppUser` ve `AppRole` sınıfları doğrudan `BBG.RouteOpt.Persistence.Identity` ad alanı altında konumlandırılmıştır.
- **Birincil Anahtar Tipi**: Tüm Identity kullanıcı ve rol kayıtları `Guid` primary key tipine sahiptir.
- **Tek Organizasyon**: Proje analiz sınırları gereğince tek organizasyonlu bir yapıya sahiptir; `Organization` veya `OrganizationUser` gibi çoklu kiracı (multi-tenant) entity'leri yer almaz.

---

## 2. Veri Tabanı Tablo Adlandırmaları

Varsayılan ASP.NET Core Identity `AspNet` önekleri (prefix) kaldırılmış ve analiz raporu gereksinimlerine göre aşağıdaki tablo adları yapılandırılmıştır:

| Varsayılan Tablo Adı | RouteOpt Tablo Adı | Karşılık Gelen Identity Entity Tipi | Açıklama |
| :--- | :--- | :--- | :--- |
| `AspNetUsers` | **`User`** | `AppUser : IdentityUser<Guid>` | Sistem kullanıcıları (Ad-Soyad, e-posta, şifre karması vb.). |
| `AspNetRoles` | **`Role`** | `AppRole : IdentityRole<Guid>` | Rol tanımları (Rol adı ve açıklama). |
| `AspNetUserRoles` | **`UserRole`** | `IdentityUserRole<Guid>` | Kullanıcı-Rol çoktan-çoğa eşleşmesi. |
| `AspNetUserClaims` | **`UserClaim`** | `IdentityUserClaim<Guid>` | Kullanıcı hak/iddia (claim) tanımları. |
| `AspNetUserLogins` | **`UserLogin`** | `IdentityUserLogin<Guid>` | Dış kimlik sağlayıcı oturum bilgileri. |
| `AspNetUserTokens` | **`UserToken`** | `IdentityUserToken<Guid>` | İki adımlı doğrulama ve parola sıfırlama token'ları. |
| `AspNetRoleClaims` | **`RoleClaim`** | `IdentityRoleClaim<Guid>` | Rol hak/iddia (claim) tanımları. |

---

## 3. Sistem Rolleri (AppRoles)

Rol tanımları `AppRoles` statik sınıfı altında merkezi ve tekrar kullanılabilir biçimde tanımlanmıştır:

```csharp
namespace BBG.RouteOpt.Persistence.Identity;

public static class AppRoles
{
    public const string Admin = "Admin";
    public const string WarehouseManager = "WarehouseManager";
    public const string Researcher = "Researcher";
    public const string Picker = "Picker";

    public static readonly IReadOnlyList<string> All = new[]
    {
        Admin,
        WarehouseManager,
        Researcher,
        Picker
    };
}
```

### Rollerin Görev ve Sorumluluk Matrisi

| Rol | Görev Alanı | Akademik Sorumluluk Kapsamı |
| :--- | :--- | :--- |
| **`Admin`** | Sistem Yöneticisi | Kullanıcı ve rol yönetimi (FR-016, FR-017, FR-018). |
| **`WarehouseManager`** | Depo Yöneticisi | Depo yerleşimi, ürünler ve siparişlerin yönetimi (FR-003, FR-004, FR-024). |
| **`Researcher`** | Araştırmacı / Kullanıcı | Optimizasyon ve deney çalıştırma, algoritmaların karşılaştırılması (FR-013, FR-015, FR-029). |
| **`Picker`** | Sipariş Toplama Personeli | Yetkili olduğu rotaları görüntüleme, sipariş toplamasını başlatma ve tamamlama (FR-037, BR-022). |

---

## 4. Yetkilendirme Yaklaşımı ve Personel Atama Ayrımı

### 4.1. Personel Atama Sisteminin Bulunmaması
Son mimari karara göre:
- Sistemde **personel atama sistemi geliştirilmeyecektir**.
- Ayrı bir `Picker`, `Driver` veya `Employee` entity'si oluşturulmamıştır.
- İlk taslakta yer alan `Order.AssignedPickerId` alanı modelden tamamen kaldırılmıştır.

### 4.2. Rol Bazlı Erişim vs Kullanıcıya Özel Rota Erişimi
- **Rol Bazlı Yetki:** `Picker` rolündeki kullanıcılar, toplama ekranlarına ve operasyonel rotalara rol yetkisi çerçevesinde erişir (BR-017, BR-022).
- **Kullanıcıya Özel Rota Sahipliği Yoktur:** Modelde kullanıcı bazlı rota sahipliği (assigned picker) tutulmamaktadır. İlk sürümde toplayıcıların hangi rotaları listeleyebileceği veya hangi siparişleri görebileceği Application/WebUI katmanında rol ve işlem bazlı yetkilendirme (Policy / Role-based auth) ile belirlenecektir.
- Bu görev kapsamında bilinçli olarak herhangi bir authorization handler veya kullanıcıya özel filtreleme servisi geliştirilmemiştir.

### 4.3. Tamamlayan Kullanıcı İzlenebilirliği (Audit)
- `Order.CompletedByUserId` alanı (`Guid?`) korunmuştur.
- Sipariş toplama işlemi tamamlandığında işlemi gerçekleştiren kullanıcının kimliği doğrudan kaydedilir (`CompletePicking(Guid completedByUserId)`).
- Domain katmanı ile Identity katmanı arasındaki gevşek bağlılık (loose coupling) korunmuş; Domain entity'si üzerinde `AppUser` navigation property'si açılmamıştır.

---

## 5. İlgili Gereksinim ve İş Kuralları Notu

> **Tasarım Notu:**
> - **FR-016 – FR-018** ve **BR-017**, orijinal akademik analiz raporunun temel kimlik ve rol gereksinimleridir.
> - **FR-037** (toplama durumunun izlenmesi, başlatılması ve tamamlanması) ve **BR-019 – BR-022** (tekil aktif toplama, tamamlanan sipariş kısıtı, yetkili başlatma/tamamlama), analiz raporundaki ilk FR-001–FR-036 listesinden sonra kesinleştirilmiş mimari tasarım kararlarıdır.
