# RouteOpt – Web Tabanlı Rota Optimizasyonu ve Karar Destek Sistemi

RouteOpt, ızgara tabanlı bir depo yerleşimi üzerinde sipariş toplama rotalarını hesaplayan ve karşılaştıran bir web uygulamasıdır. Uygulama depo yerleşimini ağırlıklı bir grafa dönüştürür ve en kısa yolları Dijkstra algoritmasıyla hesaplar. Ardından üç yöntemle elde edilen rotaları aynı mesafe matrisi üzerinde karşılaştırır: başlangıç sırası (Baseline), Nearest Neighbor ve Nearest Neighbor + 2-opt.

## Akademik proje bilgileri

| Alan | Bilgi |
|---|---|
| Üniversite | Ahmet Yesevi Üniversitesi |
| Program | Yönetim Bilişim Sistemleri Lisans Programı |
| Ders | Lisans Uygulama Projesi (TYBS-408) |
| Dönem | 2026–2027 Güz Dönemi |
| Hazırlayan | Barbaros Berk Gelenbe (öğrenci no: 222131064) |
| Danışman | Prof. Dr. İbrahim Türkoğlu |

Akademik proje raporu bu depoda yer almaz. Rapordaki ölçüm sonuçları ve gereksinim durumları 14.12.2026 tarihli değerlendirmeye dayanır. Bu README ve public GitHub deposu teslim aşamasında hazırlanmıştır; tarihsel değerlendirmenin parçası değildir.

## Problem tanımı ve amaç

Sipariş toplama, depo operasyonlarında yürüme mesafesinin büyük bölümünü oluşturur. Matematiksel karşılığı, yürünebilir koridorlarla kısıtlanmış bir Gezgin Satıcı Problemi türü olan sipariş toplama rotalama problemidir (Order Picking Routing Problem).

Projenin amaçları:

- Kullanıcının tanımladığı bir depo yerleşiminde siparişin toplama noktalarını ziyaret eden rotayı hesaplamak.
- Farklı yöntemlerin ürettiği rota uzunluklarını aynı model üzerinde karşılaştırılabilir biçimde sunmak.

## Proje kapsamı

- **Kapsamda:**
  - Tek depolu, ızgara tabanlı yerleşim.
  - Tek toplayıcı ve tek sipariş için rota hesaplama.
  - Sonuçların kalıcı olarak kaydı.
  - Rol ve izin tabanlı erişim.
- **Kapsam dışı:**
  - Çok toplayıcılı veya dalga (wave) planlama.
  - Gerçek zamanlı konum takibi.
  - Üretim ortamı dağıtımı.
  - Deney Yönetimi modülünün servis ve ekranları.

## Gerçekleştirilen özellikler

- Depo tanımlama ve ızgara yerleşim editörü: koridor, raf, engel, Depot ve paketleme hücreleri.
- Yerleşim kaydında doğrulama: ızgara sınırları, tekrarlanan hücreler, tek Depot ve toplama noktası koruması.
- Ürün ve toplama noktası yönetimi.
- Çok kalemli sipariş oluşturma, düzenleme, iptal ve durum yönetimi.
- Depo grafı oluşturma ve Depot'tan BFS ile erişilebilirlik analizi.
- Dijkstra ile en kısa yol ve çalıştırma başına bir kez oluşturulan mesafe matrisi.
- Dinamik programlama ile yaklaşım düğümü seçimi ve rota değerlendirmesi.
- Baseline, Nearest Neighbor ve Best-Improvement 2-opt algoritmaları ile sonuç karşılaştırması.
- Optimizasyon sonuçlarının kaydı:
  - RepeatableRead transaction ve `sp_getapplock` kilidi.
  - RowVersion ve imza kontrolü.
  - IdempotencyKey ve girdi snapshot'ı.
- Optimizasyon geçmişi ve SVG rota haritası.
- ASP.NET Core Identity, 5 rol ve 32 işlem izniyle yetkilendirme.

## Planlanan özellikler

Aşağıdaki özellikler gerçekleştirilmemiştir:

- Deney Yönetimi: senaryo tanımlama, toplu çalıştırma, çalışma durumu takibi.
  - Entity'ler ve veritabanı tabloları mevcuttur.
  - Servis, controller ve ekranlar yoktur; menü bağlantıları "Yakında" sayfasına yönlenir.
- Sonuçların CSV olarak dışa aktarılması.
- Depo şablonu yönetimi ve yerleşim arşivleme.
- Kalıcı otomatik test projesi.

Gereksinim bazında durum için [Docs/RequirementTraceability.md](Docs/RequirementTraceability.md) belgesine bakın.

## Teknolojiler

| Katman | Teknoloji |
|---|---|
| Çalışma zamanı | .NET 10 (`net10.0`) |
| Web | ASP.NET Core MVC, Razor, Otika Bootstrap teması, JavaScript (SVG) |
| Kimlik | ASP.NET Core Identity, izin tabanlı politika sağlayıcı |
| Veri | Entity Framework Core 10, SQL Server (varsayılan örnek: LocalDB) |
| Diyagramlar | PlantUML 1.2024.7 |

## Yazılım mimarisi

Çözüm (`BBG.RouteOpt.slnx`) beş projeden oluşur:

| Proje | Sorumluluk | Bağımlılık |
|---|---|---|
| `BBG.RouteOpt.Domain` | Entity'ler ve enum'lar | — |
| `BBG.RouteOpt.Application` | Servis arayüzleri, DTO'lar, graf ve rota algoritmaları | Domain |
| `BBG.RouteOpt.Persistence` | EF Core DbContext, migration'lar, kalıcılık servisleri, Identity | Application, Domain |
| `BBG.RouteOpt.Infrastructure` | Harici servisler için ayrılmış boş proje | Application |
| `BBG.RouteOpt.WebUI` | Controller'lar, görünümler, yetkilendirme, DI kompozisyon kökü | Application, Persistence, Infrastructure |

Algoritmalar `Application` projesindedir ve EF Core ile ASP.NET'e bağımlı değildir.

## Algoritmalar

Bir optimizasyon çalıştırması şu adımlardan oluşur:

1. **Graf:** Yürünebilir hücreler düğüm, yatay ve dikey komşuluklar kenar olur. Depot'tan BFS ile erişilebilirlik doğrulanır.
2. **Mesafe matrisi:** Siparişteki benzersiz toplama noktaları ve Depot için Dijkstra (`PriorityQueue`) ile bir kez oluşturulur.
3. **Rota değerlendirme:** Her toplama noktasının birden fazla yaklaşım düğümü olabilir. Dinamik programlama verilen ziyaret sırası için en kısa sürekli rotayı hesaplar.
4. **Baseline:** Sipariş kalemlerinin başlangıç sırası değerlendirilir.
5. **Nearest Neighbor:** Her adımda en yakın ziyaret edilmemiş nokta seçilir.
6. **2-opt:** NN ziyaret sırasından başlar, en iyi iyileştirmeyi uygular. İyileşme eşiğin altına düştüğünde veya 1000 iterasyonda durur.

Algoritmalar sıralı çalışır. Herhangi bir algoritmanın sonucu uygulanamazsa çalıştırma kaydedilmez.

## UML diyagramları

Güncel diyagramlar [diagrams/final](diagrams/final) altındadır:

- [`sources`](diagrams/final/sources): PlantUML kaynakları.
- [`svg`](diagrams/final/svg): vektörel çıktılar.
- [`png`](diagrams/final/png): 300 DPI raster çıktılar.

Eski V5 diyagramları [diagrams/original](diagrams/original) altında tarihsel kayıt olarak korunur. Ayrıntılar ve yeniden üretme komutları için [diagrams/README.md](diagrams/README.md) belgesine bakın.

| Diyagram | Tür |
|---|---|
| [Kullanım senaryoları](diagrams/final/png/uc_routeopt.png) | UML Use Case |
| [Katmanlar](diagrams/final/png/arch_layers.png) | Paket bağımlılıkları |
| [Çalışma zamanı akışı](diagrams/final/png/arch_runtime.png) | Bileşen/iletişim şeması (UML dışı) |
| [Veritabanı şeması](diagrams/final/png/erd_implemented.png) | ERD (UML dışı) |
| [Rota optimizasyonu sınıfları](diagrams/final/png/class_routing.png) | UML Class |
| [Domain entity'leri](diagrams/final/png/class_domain_entities.png) | UML Class |
| [Optimizasyon çalıştırma](diagrams/final/png/seq_optimization_execute.png) | UML Sequence |
| [Yerleşim kaydetme](diagrams/final/png/seq_layout_save.png) | UML Sequence |
| [Optimizasyon etkinlik akışı](diagrams/final/png/activity_optimization.png) | UML Activity |

## Stitch tasarım prototipleri

[stitch_designs](stitch_designs) klasörü geliştirme öncesinde hazırlanan arayüz prototiplerini içerir. Prototipler gerçek uygulama ekranı değildir. Her tasarımın uygulamadaki karşılığı (Implemented, Partially Implemented, Design Only) [stitch_designs/README.md](stitch_designs/README.md) belgesinde listelenmiştir.

## Repository yapısı

```text
BBG.RouteOpt.slnx               Çözüm dosyası
Directory.Build.props           Ortak derleme ayarları
BBG.RouteOpt.Domain/            Entity ve enum'lar
BBG.RouteOpt.Application/       Servis arayüzleri, DTO'lar, algoritmalar
BBG.RouteOpt.Persistence/       DbContext, migration'lar, servisler, seed
BBG.RouteOpt.Infrastructure/    Boş proje
BBG.RouteOpt.WebUI/             MVC uygulaması (wwwroot: Otika teması ve kütüphaneler)
Docs/                           Teknik dokümantasyon ve izlenebilirlik matrisi
Scripts/Migrations/             EF Core ile üretilmiş idempotent veritabanı kurulum scripti
diagrams/                       UML ve mimari diyagramlar (original/, final/)
stitch_designs/                 Arayüz tasarım prototipleri
```

## Kurulum ve çalıştırma

### Ön koşullar

- Windows işletim sistemi
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server Express LocalDB. Visual Studio veya SQL Server Express kurulumuyla gelir.
- EF Core CLI aracı:

```powershell
dotnet tool install --global dotnet-ef
```

### LocalDB yapılandırması

`BBG.RouteOpt.WebUI/appsettings.json` dosyasındaki varsayılan bağlantı dizesi, Windows kimlik doğrulamasıyla yerel LocalDB örneğini kullanır:

```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=RouteOpt;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True;"
```

LocalDB bulunmayan ortamlarda bu değeri kendi SQL Server örneğinize göre değiştirebilirsiniz. Depoya gerçek sunucu adı, kullanıcı adı veya parola eklemeyin.

LocalDB örneğini kontrol edin ve gerekirse başlatın:

```powershell
sqllocaldb info MSSQLLocalDB
```

```powershell
sqllocaldb start MSSQLLocalDB
```

### Veritabanı ve uygulama

Depo kök dizininden derleyin:

```powershell
dotnet restore BBG.RouteOpt.slnx
```

```powershell
dotnet build BBG.RouteOpt.slnx -c Release
```

Veritabanı şeması iki yoldan biriyle kurulabilir. İkisi aynı iki migration'ı (`20261118125323_InitialCreate`, `20261123175348_RenameIdentityTables`) uygular. Aynı veritabanında yalnızca birini kullanmanız yeterlidir.

**Seçenek A – EF Core CLI ile migration uygulama.** Bu komut `RouteOpt` veritabanı yoksa oluşturur:

```powershell
dotnet ef database update --project BBG.RouteOpt.Persistence --startup-project BBG.RouteOpt.WebUI --context RouteOptDbContext
```

**Seçenek B – Hazır SQL scriptini SQL Server Management Studio (SSMS) ile çalıştırma.** Script: [`Scripts/Migrations/RouteOpt_Migration.sql`](Scripts/Migrations/RouteOpt_Migration.sql)

1. SSMS ile SQL Server örneğine bağlanın. LocalDB için sunucu adı `(localdb)\MSSQLLocalDB`, kimlik doğrulama Windows Authentication'dır.
2. Script veritabanı oluşturmaz ve `USE` ifadesi içermez. Hedef veritabanını önceden oluşturun (ör. Object Explorer'da *Databases → New Database…* ile `RouteOpt`).
3. Script dosyasını açın ve araç çubuğundaki veritabanı listesinden hedef veritabanını seçin. Yanlışlıkla `master` üzerinde çalıştırmamaya dikkat edin.
4. Scripti çalıştırın (*Execute* / F5).

Script idempotenttir. Her migration, `__EFMigrationsHistory` tablosunda kaydı yoksa uygulanır. Bu nedenle tekrar çalıştırmak veya EF Core CLI ile kurulmuş bir veritabanında çalıştırmak mevcut şemayı yeniden oluşturmaz. Script, EF Core ile şu komutla üretilmiştir ve elle düzenlenmemelidir:

```powershell
dotnet ef migrations script 0 --idempotent --project BBG.RouteOpt.Persistence --startup-project BBG.RouteOpt.WebUI --context RouteOptDbContext --output Scripts/Migrations/RouteOpt_Migration.sql
```

Uygulamayı çalıştırın:

```powershell
dotnet run --project BBG.RouteOpt.WebUI --launch-profile https
```

Uygulama `https://localhost:7205` adresinde açılır.

### Demo hesapları

Geliştirme ortamında uygulama başlangıçta demo rolleri, kullanıcıları ve örnek verileri oluşturur. Bu davranış `appsettings.Development.json` içindeki `SeedSettings` bölümüyle yönetilir.

Demo hesapların parolaları sabit ve bilinen değerlerdir. Bu hesaplar yalnızca yerel geliştirme ve akademik değerlendirme içindir; üretim ortamında kullanılmamalıdır. Parolalar bu belgede yayımlanmamıştır.

## Test ve doğrulama

- Depoda kalıcı bir otomatik test projesi yoktur. Başarılı bir derleme otomatik test sonucu yerine geçmez.
- Akademik raporda iki ayrı doğrulama kümesi bulunur:
  - Geliştirme sürecinde uygulanan **85 tarihsel test senaryosu**.
  - 14.12.2026'da yeniden çalıştırılan **76 kontrol**.
  - Bu iki küme farklıdır ve toplanmaz.
- 14.12.2026 değerlendirmesine göre 80 gereksinimin durumu:

| Durum | Adet |
|---|---:|
| Gerçekleştirildi ve doğrulandı (G+D) | 38 |
| Gerçekleştirildi (G) | 21 |
| Kısmen (K) | 9 |
| Gerçekleştirilmedi (Y) | 9 |
| Revizyon gerekiyor (R) | 3 |

Buna göre gerçekleştirim oranı %73,75, bağımsız doğrulama oranı %47,50'dir.

## Deneysel sonuçlar

Deneysel sonuçlar akademik raporun 6. bölümünde yer alır. Bu sonuçlar:

- Kontrollü test depolarında Baseline, Nearest Neighbor ve 2-opt rotalarının toplam mesafelerini ve hesaplama sürelerini karşılaştırır.
- Raporda tanımlanan senaryolar ve ölçüm koşullarıyla sınırlıdır.
- Gerçek bir depo operasyonundaki zaman, maliyet veya verimlilik kazancı olarak yorumlanmamalıdır.

## Sınırlılıklar

- Deney Yönetimi modülü, CSV dışa aktarma ve şablon yönetimi gerçekleştirilmemiştir.
- Kalıcı otomatik test projesi yoktur.
- Uç noktalar: üç AJAX GET uç noktası (`OrdersController.GetProductsByWarehouse`, `OrdersController.GetNextOrderNumber`, `ProductsController.GetLocationsByWarehouse`) yalnızca oturum açmayı gerektirir; ayrıca işlem izni denetlemez.
- Bilinen güvenlik açıkları (teknik borç):
  - `Directory.Build.props` içinde NuGet güvenlik denetimi (`NuGetAudit`) kapalıdır.
  - `Microsoft.AspNetCore.Identity.EntityFrameworkCore 10.0.1` ve `System.Security.Cryptography.Pkcs 9.0.4` paketlerinde bilinen güvenlik açıkları vardır.
  - Bağımlılıklar bu teslim kapsamında güncellenmemiştir.
- Önceki SQL Server bağlantı bilgisi: daha önceki bir yapılandırmada gerçek bağlantı bilgisi bulunuyordu.
  - Bu bilgi güncel yapılandırmadan kaldırılmıştır, ancak git geçmişinde yer almaya devam eder.
  - İlgili parolanın değiştirilmesi önerilir.
- Otika teması (`wwwroot/otika`) üçüncü taraf bir temadır. Public depoda yeniden dağıtım hakkı bu teslim kapsamında doğrulanmamıştır.
- Depoya ayrı bir lisans dosyası eklenmemiştir.

## Geliştirici bilgileri

- **Hazırlayan:** Barbaros Berk Gelenbe, Ahmet Yesevi Üniversitesi Yönetim Bilişim Sistemleri Lisans Programı (öğrenci no: 222131064).
- **Danışman:** Prof. Dr. İbrahim Türkoğlu.
- **GitHub:** https://github.com/BarbarosBerk34/BBG.RouteOpt
