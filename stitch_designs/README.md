# Stitch Tasarım Prototipleri

Bu klasör, RouteOpt arayüzü için geliştirme öncesinde hazırlanan tasarım prototiplerini içerir. Prototipler Google Stitch ile üretilmiştir. Her ekran klasöründe iki dosya bulunur:

- `screen.png`: ekran görüntüsü.
- `code.html`: statik HTML çıktısı.

Bu dosyalar **tasarım prototipidir, gerçek uygulama ekranı değildir.**

- Gerçek ekranlar ASP.NET Core MVC Razor görünümleri ve Otika teması ile ayrıca geliştirilmiştir (`BBG.RouteOpt.WebUI/Views`).
- Prototiplerdeki örnek veriler, metinler ve bazı bileşenler uygulamada bulunmayabilir.
- Orijinal 25 dosya (12 ekran × 2 dosya + `DESIGN.md`) değiştirilmeden korunmuştur.

## Durum tanımları

| Durum | Anlamı |
|---|---|
| Implemented | Tasarımdaki işlev uygulamada karşılığı olan bir ekranla gerçekleştirilmiştir. Görsel ayrıntılar farklı olabilir. |
| Partially Implemented | Ekran uygulamada vardır, ancak tasarımdaki işlevlerin bir bölümü gerçekleştirilmemiştir. |
| Design Only | Yalnızca tasarım olarak vardır; uygulamada karşılığı yoktur. |

## Envanter

Tüm ekran klasörleri `stitch_routeopt_depo_yerle_imi_y_netimi/` altındadır.

| Tasarım klasörü | İçerik | Durum | Uygulamadaki karşılık |
|---|---|---|---|
| `depo_yerle_imi_y_netimi_18x12_izgara_edit_r` | Depo yerleşimi ızgara editörü | Implemented | `WarehouseLayouts/Design` |
| `r_nler_ve_toplama_noktalar_final` | Ürünler ve toplama noktaları | Implemented | `Products`, `PickingLocations` |
| `sipari_y_netimi_final` | Sipariş yönetimi | Implemented | `Orders` |
| `rota_optimizasyonu_final_revize` | Rota optimizasyonu başlatma | Implemented | `Optimizations/Create` |
| `rota_detaylar_ve_toplama_s_ras` | Rota detayı ve toplama sırası | Implemented | `Optimizations/Details` |
| `optimizasyon_ge_mi_i_final_revize` | Optimizasyon geçmişi | Implemented | `Optimizations/Index` |
| `kullan_c_y_netimi_7_kullan_c_g_ncellemesi` | Kullanıcı yönetimi | Implemented | `Users` |
| `rol_ve_yetki_y_netimi` | Rol ve yetki yönetimi | Implemented | `Roles` |
| `depo_ve_rota_genel_bak_revize` | Depo ve rota genel bakış paneli | Partially Implemented | `Home/Index` (panel) |
| `hesap_ve_g_venlik_final_revize` | Hesap ve güvenlik ayarları | Partially Implemented | `Account` (parola değiştirme) |
| `deney_senaryolar_final_revize` | Deney senaryoları | Design Only | Menü `Home/ComingSoon` sayfasına yönlenir |
| `deney_al_t_rmalar_ve_sonu_lar_final_revize` | Deney çalıştırmaları ve sonuçları | Design Only | Menü `Home/ComingSoon` sayfasına yönlenir |
| `logistics_dispatch_warehouse_console/DESIGN.md` | Tasarım sistemi notları (renk, tipografi, bileşen) | Design Only | Uygulama Otika temasını kullanır |

## Deney Yönetimi hakkında

Deney senaryoları ve sonuçları için entity'ler ve veritabanı tabloları mevcuttur (`ExperimentScenarios`, `ExperimentRuns`, `ExperimentResults`). Bu tablolar için servis, controller ve ekran gerçekleştirilmemiştir. İlgili iki tasarım bu nedenle **Design Only** olarak sınıflandırılmıştır.

Ayrıntılı gereksinim durumu için [Docs/RequirementTraceability.md](../Docs/RequirementTraceability.md) belgesine bakın.
