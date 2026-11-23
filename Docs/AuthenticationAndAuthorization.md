# RouteOpt — Kimlik Doğrulama ve Yetkilendirme Mimarisi (Authentication & Authorization)

Bu doküman, RouteOpt projesinde uygulanan ASP.NET Core Identity kimlik doğrulama, permission claim tabanlı yetkilendirme (SiteFlow referans mimarisi), oturum tazeliği stratejisi, kullanıcı/rol yönetimi ve güvenlik kurallarını kapsamlı olarak açıklar.

---

## 1. Mimari Genel Bakış ve Clean Architecture Uyumu

RouteOpt, depo içi sipariş toplama güzergâhlarını optimize eden akademik bir ASP.NET Core MVC uygulamasıdır. Yetkilendirme mimarisi Clean Architecture prensiplerine tam uyumlu olarak katmanlara ayrılmıştır:

- **`BBG.RouteOpt.Domain`**:
  - ASP.NET Core Identity veya harici kütüphane bağımlılığı içermez.
  - Saf iş kurallarını ve domain entity'lerini barındırır.
- **`BBG.RouteOpt.Application`**:
  - `CustomClaimTypes`, `PermissionDefinition`, `Permissions`, `PermissionCatalog`, `SystemRoles`, `IPermissionEvaluator` ve `PermissionEvaluator` bileşenlerini barındırır.
  - Domain ve UI arasında teknoloji bağımsız yetki sözleşmesini kurar.
- **`BBG.RouteOpt.Persistence`**:
  - `AppUser : IdentityUser<Guid>` ve `AppRole : IdentityRole<Guid>` modellerini barındırır.
  - Entity Framework Core Fluent API ile `User`, `Role`, `UserRole`, `RoleClaim`, `UserClaim`, `UserLogin`, `UserToken` tablolarını yapılandırır (varsayılan `AspNet` önekleri kaldırılmıştır).
  - Başlangıç tohumlama verilerini (`IdentitySeedData`) yönetir.
- **`BBG.RouteOpt.WebUI`**:
  - `AccountController`, `UsersController`, `RolesController` ve Otika Light Mode Razor görünümlerini içerir.
  - Custom Policy-Based Authorization altyapısını (`PermissionRequirement`, `PermissionAuthorizationHandler`, `PermissionPolicyProvider`, `[HasPermission]`) ve `AppUserClaimsPrincipalFactory` sınıfını sunar.

---

## 2. Identity Modelleri ve Veritabanı Yapılandırması

### 2.1. Kullanıcı Modeli (`AppUser`)
```csharp
public class AppUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
```
- **Birincil Anahtar (PK):** `Guid`
- **`FullName`:** Zorunlu (`IsRequired()`), maksimum 150 karakter. Kullanıcı yönetimi ekranlarında ve üst navigasyon çubuğu profil alanında gösterilir.
- **`IsActive`:** Zorunlu (`IsRequired()`), veritabanı varsayılan değeri `true` (`HasDefaultValue(true)`). Pasif kullanıcıların oturum açması ve yetki kullanması engellenir.
- **`UserName`:** Benzersiz, normalize edilmiş Identity standardı (`NormalizedUserName`).
- **`Email`:** İsteğe bağlı (`RequireUniqueEmail = false`), boş bırakılabilir.

### 2.2. Rol Modeli (`AppRole`)
```csharp
public class AppRole : IdentityRole<Guid>
{
    public string DisplayName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```
- **Birincil Anahtar (PK):** `Guid`
- **`Name`:** Teknik rol anahtarı (örn: `Admin`, `WarehouseManager`). Yetkilendirme kontrollerinde ve claim eşleştirmelerinde kullanılır.
- **`DisplayName`:** Zorunlu (`IsRequired()`), maksimum 100 karakter. Kullanıcı arayüzünde gösterilen Türkçe ad (örn: "Sistem Yöneticisi", "Depo Yöneticisi").
- **`Description`:** İsteğe bağlı, maksimum 500 karakter. Rolün görev kapsamını açıklar.

---

## 3. SiteFlow Referanslı Permission Claim Yetkilendirme Mimarisi

RouteOpt, SiteFlow referans mimarisinden esinlenerek geliştirilen **Permission Claim Tabanlı Authorization** modelini kullanır:

```
[İstemci / Tarayıcı]
         │ (HTTP Request / Cookie)
         ▼
[Authentication Middleware] ──► ClaimsPrincipal oluşturulur (Roles, RoleClaims -> Permission Claims)
         │
         ▼
[Authorization Middleware]
         │
         ▼
[PermissionAuthorizationHandler]
         │
         ▼
[IPermissionEvaluator.HasPermission]
    ├── 1. Geçersiz / Boş / Katalog Dışı Key Kontrolü ──► [Reddet]
    ├── 2. Pasif Kullanıcı (IsActive == False) Kontrolü ──► [Reddet]
    ├── 3. Admin Rolü Kontrolü (IsInRole(Admin)) ────────► [ONAYLA (Admin Bypass)]
    └── 4. ClaimTypes.Permission == PermissionKey ───────► [ONAYLA / Reddet]
```

### 3.1. Admin Full Bypass Yaklaşımı
`PermissionEvaluator` servisi uyarınca `Admin` rolüne sahip kullanıcılar, veritabanındaki RoleClaim kayıtlarından bağımsız olarak `PermissionCatalog` içerisindeki tüm geçerli sistem yetkilerine doğrudan erişim hakkına sahiptir. Bu yaklaşım SiteFlow standartlarıyla birebir uyumludur ve yönetim kilitlenmelerini önler.

### 3.2. Deklaratif Controller Yetkilendirmesi (`[HasPermission]`)
Controller ve Action seviyelerinde okunabilir ve tip güvenli yetkilendirme uygulanır:

```csharp
[Authorize]
public class UsersController : Controller
{
    [HttpGet]
    [HasPermission(Permissions.Users.View)]
    public async Task<IActionResult> Index() { ... }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.Users.Create)]
    public async Task<IActionResult> Create(CreateUserViewModel model) { ... }
}
```

### 3.3. Dinamik Policy Sağlayıcı (`PermissionPolicyProvider`)
Her permission için tek tek `builder.Services.AddAuthorization(options => options.AddPolicy(...))` kaydı yapmaya gerek kalmaksızın, `PermissionPolicyProvider` çalışma zamanında talep edilen `permission` için dinamik `AuthorizationPolicy` üretir ve `PermissionRequirement` ile bağlar.

---

## 4. Kimlik Doğrulama (Authentication) Akışı ve Güvenlik

### 4.1. Login Akışı (`AccountController.Login`)
1. **Anonim Erişim:** Yalnızca giriş yapmamış kullanıcılara açıktır; oturum açmış kullanıcı doğrudan Dashboard'a yönlendirilir.
2. **Kullanıcı Varlığını İfşa Etmeme:** Yanlış kullanıcı adı veya parola girildiğinde sistem `"Kullanıcı adı veya parola hatalı."` genel hata mesajını döner; kullanıcının veritabanında var olup olmadığı bilgisi dışarı sızdırılmaz.
3. **Pasif Hesap Kontrolü:** `user.IsActive == false` ise parola kontrolü yapılmaksızın giriş engellenir ve hesap askıya alma mesajı gösterilir.
4. **Brute-Force ve Lockout Koruması:** `lockoutOnFailure: true` ile Identity'nin başarısız deneme sayacı çalıştırılır. Belirlenen deneme sınırına ulaşıldığında hesap geçici olarak kilitlenir (`result.IsLockedOut`).
5. **Anti-Forgery Doğrulaması:** Tüm POST isteklerinde `@Html.AntiForgeryToken()` zorunludur.
6. **Open Redirect Koruması:** Giriş sonrası `returnUrl` parametresi yalnızca `Url.IsLocalUrl(returnUrl)` doğrulaması başarılıysa işletilir; harici yönlendirmeler engellenir.

### 4.2. Güvenli Logout (`AccountController.Logout`)
- **Yalnızca POST:** Güvenlik gereği GET istekleriyle oturum kapatılamaz (CSRF / Prefetch saldırılarına karşı koruma).
- `_signInManager.SignOutAsync()` çağrılarak sunucu ve istemci tarafındaki authentication cookie temizlenir ve kullanıcı `/Account/Login` sayfasına yönlendirilir.

### 4.3. Parola Değiştirme (`AccountController.ChangePassword`)
- Oturum açmış kullanıcının kendi parolasını güvenli biçimde değiştirmesini sağlar.
- Mevcut parola doğrulanır, yeni parola en az 6 karakter olarak kontrol edilir.
- Parola güncellendiğinde `SignInManager.RefreshSignInAsync(user)` çağrılarak kullanıcının mevcut oturumu yeni güvenlik damgasıyla tazelenir.

---

## 5. Oturum ve Permission Güncelliği Stratejisi

Kullanıcı yetkileri veya rolleri güncellendiğinde eski cookie oturumlarının süresiz olarak yetkili kalmasını önlemek için aşağıdaki çok katmanlı strateji uygulanmıştır:

1. **`SecurityStampValidatorOptions.ValidationInterval`:**
   `Program.cs` üzerinde doğrulama aralığı **30 saniye** olarak yapılandırılmıştır:
   ```csharp
   builder.Services.Configure<SecurityStampValidatorOptions>(options =>
   {
       options.ValidationInterval = TimeSpan.FromSeconds(30);
   });
   ```
2. **`UpdateSecurityStampAsync` Tetikleyicisi:**
   Aşağıdaki işlemler gerçekleştiğinde ilgili kullanıcı veya kullanıcıların `SecurityStamp` değeri anında yenilenir:
   - Kullanıcının rolleri değiştirildiğinde (`UsersController.Edit`),
   - Kullanıcı aktif/pasif yapıldığında (`UsersController.ToggleStatus`),
   - Kullanıcının parolası sıfırlandığında (`UsersController.ResetPassword`),
   - Bir rolün yetki matrisi (RoleClaim) güncellendiğinde (`RolesController.Permissions`).
3. **`PermissionEvaluator` Seviyesinde Doğrudan IsActive Kontrolü:**
   Kullanıcının `IsActive` claim'i `"False"` ise veritabanı sorgusu beklemeden tüm yetki kontrolleri derhal reddedilir.
4. **Gereksiz Veritabanı Sorgularından Kaçınma:**
   Her HTTP isteğinde tüm veritabanı izinlerinin baştan sorgulanması yerine, Identity'nin optimize edilmiş `ClaimsPrincipal` önbelleği ve 30 saniyelik güvenlik damgası kontrolü kullanılarak yüksek performans ve güvenlik dengesi sağlanmıştır.

---

## 6. Kullanıcı ve Rol Yönetimi Ekranları

Otika Admin Template Light Mode tasarımıyla geliştirilen yönetim ekranları:

| Ekran | Rota | Yetki | İşlevler |
| :--- | :--- | :--- | :--- |
| **Kullanıcı Listesi** | `/Users/Index` | `users.view` | Ad Soyad, kullanıcı adı, roller, aktiflik durumu ve işlem butonları. |
| **Yeni Kullanıcı** | `/Users/Create` | `users.create` | Kullanıcı adı, Ad Soyad, e-posta, ilk parola, çoklu rol seçimi, aktiflik durumu. |
| **Kullanıcı Düzenle** | `/Users/Edit/{id}` | `users.edit` | Bilgi güncelleme, rol atama/kaldırma, durum değişikliği. |
| **Parola Sıfırla** | `/Users/ResetPassword/{id}` | `users.edit` | Yönetici tarafından yeni parola belirleme ve oturumları sonlandırma. |
| **Durum Değiştir** | `/Users/ToggleStatus/{id}` | `users.deactivate` | Kullanıcıyı tek tıkla aktif/pasif yapma. |
| **Rol Listesi** | `/Roles/Index` | `roles.view` | Rol adı, teknik kod, açıklama, kullanıcı sayısı, sistem rolü rozeti. |
| **Yeni Rol** | `/Roles/Create` | `roles.manage` | Yeni özel rol ve teknik kod tanımlama. |
| **Rol Düzenle** | `/Roles/Edit/{id}` | `roles.manage` | Görünen ad ve açıklama güncelleme (sistem rol kodları kilitlidir). |
| **Yetki Matrisi** | `/Roles/Permissions/{id}` | `roles.permissions.manage` | Modül bazlı gruplandırılmış checkbox matrisi üzerinden yetkileri toplu ve atomik kaydetme. |

---

## 7. Kritik Admin Güvenlik Kuralları

1. **Son Aktif Admin Koruması:**
   Sistemde tek bir aktif `Admin` kullanıcısı kaldığında:
   - Bu kullanıcı `UsersController.ToggleStatus` veya `UsersController.Edit` üzerinden pasifleştirilemez.
   - Bu kullanıcının `Admin` rolü kaldırılamaz.
   Böylece sistemin sahipsiz kalması sunucu tarafında engellenmiştir.
2. **Yetki Yükseltme (Privilege Escalation) Koruması:**
   Oturum açmış kullanıcı `Admin` rolüne sahip değilse, kullanıcı oluştururken veya düzenlerken başkasına `Admin` rolü atayamaz.
3. **Admin Rolü Yetki Koruması:**
   `RolesController.Permissions` ekranında `Admin` rolünün tüm yetkilerinin kaldırılarak sistemin kilitlenmesi engellenmiştir.
4. **Sistem Rollerinin Değiştirilemezliği:**
   `Admin`, `WarehouseManager`, `Researcher` ve `Picker` rollerinin teknik kodları (`Name`) arayüzden düzenlenemez veya silinemez.
5. **Hard-Delete Kullanıcı Silmenin Bulunmaması:**
   Veri bütünlüğü ve akademik denetim izlenebilirliği (Audit) amacıyla kullanıcı silme (Hard-Delete) geliştirilmemiş; hesap dondurma (IsActive = false) yaklaşımı benimsenmiştir.
