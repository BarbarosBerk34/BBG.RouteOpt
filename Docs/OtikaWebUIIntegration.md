# RouteOpt — Otika Light Mode WebUI Entegrasyonu

Bu doküman, RouteOpt projesinde ASP.NET Core MVC (WebUI) katmanına gerçekleştirilen Otika Admin Template Light Mode entegrasyonunu, mimari kararları, dosya yapısını ve sonraki adımları açıklamaktadır.

---

## 1. Otika Kaynak Klasörü ve Seçim Kriterleri

Otika Template kaynak dosyaları aşağıdaki konumda incelenmiştir:

`C:\Users\berkg\Downloads\themeforest-H5qemcFX-otika-bootstrap-4-admin-dashboard-template\otika\source`

Kaynak klasör yapısı:
- `source/dark`: Dark mode özgü sayfalar ve kaynaklar
- `source/light`: Light mode kaynakları ve derlenmiş HTML/assets yapıları (`app/` ve `scss/`)

Entegrasyon sürecinde kaynak klasörde hiçbir değişiklik yapılmamış; yalnızca `source/light/app` altındaki ilgili Light Mode bileşenleri ve asset'leri okunarak RouteOpt WebUI projesine taşınmıştır.

---

## 2. Kopyalanan Asset'ler ve Dizin Yapısı

Otika'nın hafif ve kararlı Light Mode deneyimi için ihtiyaç duyduğu çekirdek asset'ler `BBG.RouteOpt.WebUI/wwwroot/assets/otika` altına taşınmıştır:

```text
BBG.RouteOpt.WebUI/
└── wwwroot/
    └── assets/
        └── otika/
            ├── css/
            │   ├── app.min.css         # Bootstrap 4, fontawesome ve temel kütüphane stilleri
            │   ├── style.css           # Otika ana layout ve bileşen stilleri
            │   ├── components.css      # Kart, tablo, buton ve form bileşenleri
            │   └── custom.css          # RouteOpt akademik arayüz özelleştirmeleri
            ├── js/
            │   ├── app.min.js          # jQuery, Bootstrap 4, Popper.js, Feather Icons, NiceScroll
            │   ├── scripts.js          # Otika layout kontrolü (Light Mode optimize edilmiş)
            │   └── custom.js           # Sayfa içi özel script alanı
            ├── fonts/
            │   ├── nunito-*            # Nunito tipografi font ailesi
            │   ├── webfonts/           # Font Awesome 5 Free webfontları (fa-solid, fa-regular, fa-brands)
            │   └── material/           # Material Icons font dosyaları
            ├── img/
            │   ├── banner/             # Dashboard istatistik kartı görselleri (1.png - 4.png)
            │   ├── logo.png            # RouteOpt marka logosu
            │   ├── user.png            # Profil avatar görseli
            │   └── favicon.ico         # Uygulama simgesi
            └── bundles/
                └── (Yardımcı script ve stil kütüphaneleri)
```

### Asset Yönetim İlkeleri:
- **Çakışma Önleme**: Varsayılan ASP.NET Core MVC şablonuyla gelen Bootstrap 5 ve jQuery kütüphaneleri Otika'nın Bootstrap 4 temelli yapısıyla karıştırılmamış, tüm referanslar `~/assets/otika/...` üzerinden yalıtılmıştır.
- **Yükleme Sırası**: CSS dosyaları `app.min.css` -> `style.css` -> `components.css` -> `custom.css` sırasıyla yüklenmektedir.
- **Yerel Bağımlılık**: CDN'e bağımlı harici font veya script kullanılmamış, tüm bağımlılıklar yerel dosyalardan sunulmaktadır.
- **Derleme Sistemi**: Gereksiz npm, webpack veya harici ön uç derleme araçları kurulmamış, doğrudan statik dosya sunumu tercih edilmiştir.

---

## 3. Yalnızca Light Mode Yaklaşımı ve Arındırılan Bileşenler

Uygulama tek tema kuralına göre yapılandırılmıştır: **Otika Light Mode**.

Bilinçli olarak yapılan düzenlemeler:
1. **Setting Sidebar Kaldırıldı**: Canlı demo amacıyla Otika'da bulunan sağ taraftaki tema/renk değiştirme paneli (`settingSidebar`) ve ayar çarkı butonu kaldırılmıştır.
2. **Dark Mode Bağımlılıkları Dışarıda Bırakıldı**: `source/dark` dizinindeki koyu tema şablonları projeye dahil edilmemiştir.
3. **localStorage Temizlendi**: `scripts.js` dosyasından `localStorage.getItem("theme")`, `localStorage.setItem("theme", ...)` ve ilgili sidebar renk depolama mantıkları çıkarılmıştır. Böylece tarayıcı önbelleğinde eski koyu tema tercihi bulunsa dahi arayüz kesin olarak Light Mode'da açılmaktadır.
4. **Zorunlu Light Mode Sınıfları**: `<body>` elemanına sunucu ve istemci tarafında `light light-sidebar theme-white` sınıfları atanmıştır.
5. **Korumalı Etkileşimler**: Sidebar'ın daraltılması (`sidebar-mini`), mobilde gizlenip açılması (`collapse-btn`), alt menü açılır/kapanır (`menu-toggle`) akışı ve tam ekran modu (`fullscreen-btn`) tamamen çalışır durumda tutulmuştur.

---

## 4. Razor Layout ve Partial View Mimarisi

Otika'nın tek parça HTML yapısı, ASP.NET Core MVC Razor mimarisine uygun olarak modüler partial view'lara bölünmüştür:

```text
BBG.RouteOpt.WebUI/
└── Views/
    ├── Shared/
    │   ├── _Layout.cshtml          # Ana Razor layout şablonu (@RenderBody, Section'lar)
    │   ├── _Navbar.cshtml          # Üst navigasyon çubuğu, sidebar tetikleyici, kullanıcı menüsü
    │   ├── _Sidebar.cshtml         # Sol dinamik navigasyon menüsü ve marka alanı
    │   ├── _Footer.cshtml          # Alt bilgi ve telif alanı
    │   ├── _Styles.cshtml          # Ortak CSS stil referansları
    │   └── _Scripts.cshtml         # Ortak JavaScript kütüphane ve script referansları
    ├── Home/
    │   ├── Index.cshtml            # RouteOpt Dashboard (Gösterge Paneli)
    │   └── ComingSoon.cshtml       # Henüz geliştirilmemiş modüller için ortak yer tutucu ekran
    ├── _ViewImports.cshtml         # Tag Helper ve Model ad alanları
    └── _ViewStart.cshtml           # Varsayılan _Layout ataması
```

### Layout Özellikleri:
- `@RenderBody()` ile içerik alanı sarılmıştır.
- Sayfaya özel ek stiller ve scriptler için `@await RenderSectionAsync("Styles", required: false)` ve `@await RenderSectionAsync("Scripts", required: false)` tanımlanmıştır.
- Statik dosya referanslarında `asp-append-version="true"` kullanılarak tarayıcı önbellek tutarlılığı sağlanmıştır.
- `Program.cs` üzerinde `app.UseStaticFiles()` eklenerek `wwwroot` altındaki tüm Otika asset'lerinin sorunsuz sunulması garanti altına alınmıştır.

---

## 5. RouteOpt Sidebar Menü Yapısı ve Merkezi Model

Sidebar menü tanımları, ileride rol ve permission tabanlı filtrelemeyi kolaylaştırmak amacıyla `BBG.RouteOpt.WebUI.Models.Navigation` ad alanı altında merkezi olarak tanımlanmıştır:

- `MenuItemViewModel`: Başlık, controller, action, route parametreleri, feather ikonu, çocuk menüler ve `RequiredPermission` alanını içerir.
- `MenuGroupViewModel`: Menü başlığı ve elemanlarını barındırır.
- `NavigationMenuProvider`: Menü ağacını tek merkezden üretir.

### Tanımlanan Menü Ağacı:

| Menü Grubu | Ana Menü Elemanı | İkon (Feather) | Alt Menü Elemanları | Durum |
| :--- | :--- | :--- | :--- | :--- |
| **Dashboard** | Genel Bakış | `monitor` | — | Aktif (`Home/Index`) |
| **Depo & Ürün Yönetimi** | Depo Yönetimi | `box` | Depolar<br>Depo Yerleşimleri | Coming Soon |
| **Depo & Ürün Yönetimi** | Ürün Yönetimi | `package` | Ürünler<br>Toplama Noktaları | Coming Soon |
| **Sipariş & Operasyon** | Sipariş Yönetimi | `shopping-cart` | Siparişler | Coming Soon |
| **Sipariş & Operasyon** | Toplama İşlemleri | `truck` | Toplama Rotaları | Coming Soon |
| **Optimizasyon & Araştırma** | Rota Optimizasyonu | `shuffle` | Optimizasyon Çalışmaları<br>Optimizasyon Sonuçları | Coming Soon |
| **Optimizasyon & Araştırma** | Deney Yönetimi | `sliders` | Deney Senaryoları<br>Deney Sonuçları | Coming Soon |
| **Sistem Yönetimi** | Sistem Yönetimi | `settings` | Kullanıcılar<br>Roller | Coming Soon |

### Aktif Menü Belirleme ve Bağlantı Güvenliği:
- `_Sidebar.cshtml` içerisinde geçerli `Controller`, `Action` ve `page` parametreleri kontrol edilerek ilgili alt menüye ve üst gruba `active` / `toggled` sınıfları dinamik olarak uygulanır.
- Bozuk bağlantı (404) oluşturulmamıştır; henüz geliştirilmemiş tüm sayfalar `HomeController.ComingSoon` aksiyonuna parametrik olarak bağlanmıştır.

---

## 6. Dashboard (Gösterge Paneli)

`Views/Home/Index.cshtml`, Otika'nın Light Mode kart ve tablo bileşenleri kullanılarak akademik projenin işlevlerine uygun şekilde tasarlanmıştır:

1. **İstatistik Kartları (`card-statistic-4`)**:
   - **Toplam Depo**: `—` (Alt etiket: *Henüz veri yok*)
   - **Toplam Ürün**: `—` (Alt etiket: *Henüz veri yok*)
   - **Toplam Sipariş**: `—` (Alt etiket: *Henüz veri yok*)
   - **Optimizasyon Çalışmaları**: `—` (Alt etiket: *Henüz veri yok*)
2. **Son Optimizasyonlar Tablosu**:
   - Kolonlar: `#`, `Çalışma Adı`, `Depo`, `Algoritma Modeli`, `Sipariş Sayısı`, `Toplam Mesafe`, `Durum`, `Tarih`.
   - Henüz optimizasyon çalışması bulunmadığı için tablo gövdesinde Otika `empty-state` bileşeniyle dürüst ve temiz bir yer tutucu sunulur: *"Henüz veri yok - Sistemde kayıtlı bir rota optimizasyonu çalışması bulunmamaktadır."*
3. **Akademik Proje & Sistem Durumu Kartları**:
   - Clean Architecture ve .NET 10 katman durumu.
   - Otika Light Mode, Identity ve optimizasyon motorunun hazırlık seviyesi.

---

## 7. Identity Entegrasyonuna Hazırlık Alanları

Mevcut Identity altyapısına dokunulmadan `_Navbar.cshtml` içerisinde aşağıdaki arayüz alanları hazır hale getirilmiştir:

- **Oturum Açmış Kullanıcı Bilgisi**: `User.Identity?.IsAuthenticated` durumu kontrol edilmekte; oturum açıksa kullanıcının adı, açık değilse akademik varsayılan *"Araştırmacı"* unvanı gösterilmektedir.
- **Kullanıcı Profil Menüsü**: *Kullanıcı Profili* ve *Sistem Ayarları* seçenekleri.
- **Çıkış İşlemi Alanı**: Güvenli çıkış (*Logout*) bağlantı alanı.
- **Merkezi Yetkilendirme Hazırlığı**: Menü modelindeki `RequiredPermission` alanları (`Warehouse.View`, `Optimization.Studies.View`, vb.), sonraki aşamada `IAuthorizationService` veya `ClaimsPrincipal` tabanlı filtreleme eklenmesini doğrudan destekleyecek şekilde tasarlanmıştır.

---

## 8. Sonraki Geliştirme Adımları

1. **Identity Login & Logout Görünümleri**: Otika'nın Light Mode `auth-login.html` ve `auth-register.html` sayfaları uyarlanarak Razor view'lara dönüştürülmesi.
2. **Permission Bazlı Menü Filtreleme**: `NavigationMenuProvider` çıktısının kullanıcının claim veya rollerine göre filtrelenmesi için bir ViewComponent veya Service yazılması.
3. **Modül CRUD Ekranları**: Depo, ürün, sipariş ve rota ekranlarının Otika form ve tablo bileşenleriyle geliştirilmesi.
4. **Veritabanı Entegrasyonu**: Dashboard istatistik kartlarının CQRS/MediatR sorgularıyla gerçek verilere bağlanması.
