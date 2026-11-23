# RouteOpt — Veri Tabanı Migration ve EF Core Araçları Kılavuzu (Database Migration Guide)

Bu doküman, RouteOpt projesinde Entity Framework Core araçlarının yapılandırmasını, Visual Studio Package Manager Console (PMC) ve .NET Core CLI komutlarını, `Update-Database` tanınmama hatasının çözümünü ve veri tabanı tohumlama (seed) sırasını açıklamaktadır.

---

## 1. Mimari ve Proje Sorumlulukları

RouteOpt Clean Architecture prensiplerine uygun olarak tasarlanmıştır. EF Core bağımlılıkları sadece gerekli olan katmanlarda sınırlandırılmıştır:

| Proje | Katman / Sorumluluk | İlgili EF Core Paketleri | Sürüm |
| :--- | :--- | :--- | :--- |
| **`BBG.RouteOpt.Domain`** | Çekirdek Domain Entity'leri | *Bağımsız (EF Core paketi içermez)* | - |
| **`BBG.RouteOpt.Application`** | İş Kuralları ve Servis Arayüzleri | `Microsoft.Extensions.DependencyInjection.Abstractions` | `10.0.1` |
| **`BBG.RouteOpt.Persistence`** | **Migration & DbContext Projesi** (`RouteOptDbContext`, Fluent API, Migrations) | `Microsoft.AspNetCore.Identity.EntityFrameworkCore`<br>`Microsoft.EntityFrameworkCore.SqlServer`<br>`Microsoft.EntityFrameworkCore.Tools` | `10.0.1`<br>`10.0.1`<br>`10.0.1` |
| **`BBG.RouteOpt.Infrastructure`** | Dış Servis Entegrasyonları | *EF Core paketi içermez* | - |
| **`BBG.RouteOpt.WebUI`** | **Startup Projesi** (ASP.NET Core Web Application, IoC & Connection Strings) | `Microsoft.EntityFrameworkCore.Design` | `10.0.1` |

> [!IMPORTANT]
> - **DbContext:** `RouteOptDbContext` (`BBG.RouteOpt.Persistence.Context` ad alanında).
> - **Migration Projesi:** `BBG.RouteOpt.Persistence` (Mevcut migration: `20261118125323_InitialCreate`).
> - **Startup Projesi:** `BBG.RouteOpt.WebUI`.
> - **Bağlantı Dizesi Anahtarı:** `DefaultConnection` (`BBG.RouteOpt.WebUI/appsettings.json` altında tanımlıdır).

---

## 2. Gerekli Paket Konfigürasyonları

### 2.1. `BBG.RouteOpt.Persistence.csproj`

Migration projesi, hem SQL Server sağlayıcısını hem de Visual Studio PMC araçlarını (`Microsoft.EntityFrameworkCore.Tools`) içermelidir:

```xml
<ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.Identity.EntityFrameworkCore" Version="10.0.1" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.0.1" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="10.0.1">
        <PrivateAssets>all</PrivateAssets>
        <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
</ItemGroup>
```

### 2.2. `BBG.RouteOpt.WebUI.csproj`

Startup projesi, design-time derleme desteği sağlayan `Microsoft.EntityFrameworkCore.Design` paketini içermelidir:

```xml
<ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="10.0.1">
        <PrivateAssets>all</PrivateAssets>
        <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
</ItemGroup>
```

> [!NOTE]
> `PrivateAssets="all"` ve `IncludeAssets="runtime; build; native; contentfiles; analyzers; buildtransitive"` direktifleri, bu araçların derleme zamanı ve geliştirme oturumunda çalışmasını sağlarken yayımlanan (publish) dağıtım çıktısına gereksiz DLL yükü bindirmesini engeller.

---

## 3. "Update-Database : The term 'Update-Database' is not recognized" Hatasının Kök Nedeni ve Çözümü

### 3.1. Hatanın Kök Nedeni

1. **Eksik Paket:** Visual Studio Package Manager Console (PMC), `Update-Database`, `Add-Migration`, `Get-Migration` ve `Script-Migration` gibi cmdlet'leri `Microsoft.EntityFrameworkCore.Tools` NuGet paketi aracılığıyla sağlar. Bu paket solution projelerinin hiçbirinde bulunmadığı için Visual Studio PMC oturumunda EF Core PowerShell modülü yüklenememiştir.
2. **Host Kısıtı (`PowerShellHostName`):** `Microsoft.EntityFrameworkCore.Tools` paketinin manifestosu (`EntityFrameworkCore.psd1`) `PowerShellHostName = 'Package Manager Host'` kısıtına sahiptir. Bu nedenle standart Windows PowerShell, Terminal veya ConsoleHost oturumlarında `Import-Module` doğrudan çalışmaz; cmdlet'ler yalnızca Visual Studio'nun entegre Package Manager Console ana bilgisayarında aktif olur.

### 3.2. Adım Adım Çözüm Prosedürü

1. `BBG.RouteOpt.Persistence.csproj` dosyasına `Microsoft.EntityFrameworkCore.Tools` (10.0.1) paketi eklenir.
2. Bağımlılıkları geri yüklemek için restore çalıştırılır:
   ```powershell
   dotnet restore
   ```
3. **Visual Studio PMC Yeniden Başlatma:** Visual Studio içerisinde Package Manager Console penceresi açıksa kapatılıp yeniden açılmalıdır:
   - Menüden: `Tools -> NuGet Package Manager -> Package Manager Console` (Araçlar -> NuGet Paket Yöneticisi -> Paket Yöneticisi Konsolu).
   - Konsol yeniden açıldığında `Microsoft.EntityFrameworkCore.Tools` paketinin `init.ps1` betiği otomatik olarak tetiklenir ve `EntityFrameworkCore` modülü oturuma aktarılır.
4. PMC penceresinde `Get-Help Update-Database` yazılarak komutun başarıyla tanındığı doğrulanabilir.

---

## 4. Migration Çalıştırma Komutları

### 4.1. Visual Studio Package Manager Console (PMC) Komutları

Migration'ı veri tabanına uygulamak için Package Manager Console'da çalıştırılması gereken kesin komut:

```powershell
Update-Database -Project BBG.RouteOpt.Persistence -StartupProject BBG.RouteOpt.WebUI -Context RouteOptDbContext -Verbose
```

Yardımcı PMC komutları:

```powershell
# Cmdlet yardımını ve parametre detaylarını görüntüleme
Get-Help Update-Database

# Mevcut ve uygulanan migration'ları listeleme
Get-Migration -Project BBG.RouteOpt.Persistence -StartupProject BBG.RouteOpt.WebUI -Context RouteOptDbContext

# Veritabanına yazmadan uygulanacak SQL betiğini üretme ve inceleme
Script-Migration -Project BBG.RouteOpt.Persistence -StartupProject BBG.RouteOpt.WebUI -Context RouteOptDbContext
```

> [!TIP]
> Package Manager Console penceresinin üst kısmında bulunan **Default project** açılır menüsünden `BBG.RouteOpt.Persistence` seçilirse `-Project` parametresini belirtmek zorunlu olmaz; ancak çakışmaları önlemek için parametrelerin açıkça verilmesi önerilir.

### 4.2. .NET Core CLI Alternatifleri (Terminal / Komut Satırı)

Visual Studio dışında (VS Code, Rider, PowerShell veya Terminal ortamında) EF Core CLI kullanılabilir:

```powershell
# Migration listesini görüntüleme
dotnet ef migrations list --project BBG.RouteOpt.Persistence --startup-project BBG.RouteOpt.WebUI --context RouteOptDbContext

# Veritabanı şemasını güncelleme
dotnet ef database update --project BBG.RouteOpt.Persistence --startup-project BBG.RouteOpt.WebUI --context RouteOptDbContext --verbose

# Güvenli idempotent SQL betiği oluşturma (Doğrudan DB erişimi olmadan çalıştırmak için)
dotnet ef migrations script --project BBG.RouteOpt.Persistence --startup-project BBG.RouteOpt.WebUI --context RouteOptDbContext --idempotent --output migrations.sql
```

---

## 5. SQL Server Bağlantı Hatasının Ayrı Değerlendirilmesi

Önceki aşamalarda karşılaşılan SQL Server bağlantı hatası:

```text
Cannot open database "RouteOpt" requested by the login.
Login failed for user 'sa'.
```

veya:

```text
A network-related or instance-specific error occurred while establishing a connection to SQL Server.
(provider: Named Pipes Provider, error: 40 - Could not open a connection to SQL Server)
```

> [!WARNING]
> **ÖNEMLİ:** Bu hata `Update-Database` komutunun Visual Studio PMC tarafından tanınmaması probleminden **tamamen bağımsızdır**.
> - Paket tanımları ve design-time migration mekanizması eksiksiz yapılandırılsa bile, veritabanı motoruna erişim sağlanamadığı sürece `Update-Database` fiziksel olarak şemayı veritabanına uygulayamaz.
> - Bu durum migration araçlarının bozuk olduğunu değil; SQL Server örneğinin kapalı olduğunu, ağ erişim kısıtını, `RouteOpt` veri tabanının SQL Server'da henüz mevcut olmadığını veya `sa` kullanıcı bilgilerinin (`appsettings.json` içerisindeki `DefaultConnection`) SQL Server örneğiyle eşleşmediğini gösterir.

### Kontrol Listesi:
1. SQL Server servisinin (`MSSQLSERVER` veya `SQL Server Express`) çalıştığından emin olun.
2. `BBG.RouteOpt.WebUI/appsettings.json` içerisindeki sunucu adını (`NETGONB-ADMBBG`, `localhost` veya `(localdb)\mssqllocaldb`) yerel SQL Server örneğinizle eşleştirin.
3. SQL Server Authentication (Karma Mod) ve `sa` kullanıcısının şifresinin aktif olduğunu doğrulayın.

---

## 6. Development Demo Seed ve Çalıştırma Sırası

Veri tabanı yaşam döngüsü aşağıdaki katı sıralamaya uygun olarak işletilmelidir:

```mermaid
flowchart TD
    A["1. Paket ve Altyapı Düzeltmesi (FIX-01)<br/>Tools ve Design paketleri hazırlandı"] --> B["2. Migration Şeması Uygulaması<br/>Update-Database veya dotnet ef database update"]
    B --> C["3. Identity Tohumlama (Otomatik)<br/>InitialCreate ile Admin/Planner ve Rol Claim'leri eklenir"]
    C --> D["4. WebUI Başlatma (Development/Test)<br/>dotnet run veya VS F5"]
    D --> E["5. Demo Veri Tohumlama (IDemoDataSeeder)<br/>Depo, Raf, Ürün ve Sipariş kayıtları tohumlanır"]
```

### Tohumlama Aşamaları:
1. **Şema ve Identity Tohumu (Adım 2-3):** `Update-Database` çalıştırıldığında `RouteOptDbContext.OnModelCreating` içerisindeki `IdentitySeedData.SeedIdentityData(builder)` metodu sayesinde sistemin çalışması için gereken temel roller (`Admin`, `WarehouseManager`, `Operator`) ve başlangıç hesapları (`admin@routeopt.local`, `planner@routeopt.local`) veri tabanına yazılır.
2. **Uygulama Demo Verisi (Adım 4-5):** Veri tabanı şeması oluştuktan sonra `BBG.RouteOpt.WebUI` Development ortamında başlatıldığında `Program.cs` içerisindeki:
   ```csharp
   if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Test"))
   {
       using var scope = app.Services.CreateScope();
       var seeder = scope.ServiceProvider.GetRequiredService<IDemoDataSeeder>();
       await seeder.SeedAsync();
   }
   ```
   bloğu çalışarak `DemoDataSeeder` aracılığıyla fiziksel depo düzenini (`Warehouse`, `WarehouseCell`), toplama noktalarını (`PickingLocation`), ürün kataloğunu (`Product`) ve örnek siparişleri (`Order`, `OrderLine`) sisteme aktarır.
3. **Önkoşul:** Veri tabanı tabloları `Update-Database` ile oluşturulmadan WebUI başlatılırsa, `IDemoDataSeeder` tabloları bulamayacağı için hata günlüğüne (`logger.LogError`) kayıt düşülür ve uygulama tohumlama yapmadan devam eder. Bu nedenle önce migration uygulanmalı, ardından uygulama başlatılmalıdır.
