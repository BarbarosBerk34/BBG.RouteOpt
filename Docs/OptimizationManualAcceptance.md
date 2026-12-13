# RouteOpt — Bütünleşik Kullanıcı Manuel Kabul Kılavuzu (Task 05 + Task 06 + Task 07)

> [!IMPORTANT]
> Bu kılavuzdaki tüm kullanıcı manuel kabul testleri şu an **NOT TESTED (Kullanıcı Tarafından)** durumundadır. Otomatik teknik doğrulamalar (`U01–U30`, izole SQL Server eşzamanlılık/rollback/idempotency testleri ve HTTP yetkilendirme testleri) ile kullanıcının gerçekleştireceği manuel kabul birbirinden ayrıdır.

---

## 1. Başlatma ve Giriş Bilgileri

- **Solution:** `C:\Users\berkg\Projects\Dotnet\BBG.RouteOpt\BBG.RouteOpt.slnx`
- **Startup Project:** `BBG.RouteOpt.WebUI` | **Launch Profile:** `http` (`http://localhost:5080`)
- **Canlı URL (Manuel inceleme için açık bırakıldı):** `http://localhost:5080` (`SeedSettings__EnableDemoData=false`)
- **Admin Hesabı (`View` + `Execute`):** `berk.gelenbe` / `RouteOpt_Dev2026!`
- **Viewer Hesabı (Yalnızca `Optimizations.View`):** `ayse.kaya` / `RouteOpt_Dev2026!`
- **Picker Hesabı (`View` ve `Execute` yok):** `deniz.hancer` / `RouteOpt_Dev2026!`

---

## 2. Gayrettepe (`WH-34-0002`) S01–S06 ve Sistem Manuel Kabul Senaryoları

| Test | Ekran & Navigasyon | Seçilecek Sipariş / Hedef | Aksiyon | Beklenen Mesafeler / Sonuç | Beklenen İyileştirme | Harita, Yetki & Geçmiş Kontrolü | PASS / FAIL Kriteri | Durum |
| :---: | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :---: |
| **M01 (S01)** | `Sipariş Yönetimi → Siparişler` | `SIP-2026-0001` (1 ürün / 1 durak) | İşlemler → **Rota Optimize Et** → **Üç Algoritmayı Çalıştır** | B=`37,1436 m`, NN=`37,1436 m`, 2-opt=`37,1436 m` | `%0,00` | Depot `node_13_1` başlangıç/bitiş; 1 numaralı durak; geçmişte yeni `Run #` görünür; sipariş durumu `Hazır` kalır | Mesafeler birebir + sürekli SVG rota | **NOT TESTED** |
| **M02 (S02)** | `Siparişler → SIP-2026-0002 Detay` | `SIP-2026-0002` (3 ürün / 1 durak) | **Rota Optimize Et** → **Üç Algoritmayı Çalıştır** | B=NN=2-opt=`47,1438 m` | `%0,00` | Toplama tablosunda 3 ürün (`PRD-0001..0003`) tek durak (#1) altında gruplu | Durak=1 + mesafe birebir | **NOT TESTED** |
| **M03 (S03)** | `Rota Optimizasyonu → Optimizasyon Çalışmaları` | `WH-34-0002` → `SIP-2026-0003` (3 durak) | **Üç Algoritmayı Çalıştır** | B=NN=2-opt=`82,8588 m` | `%0,00` | 3 numaralı durak, raf üzerinden düz çizgi yok | 3/3 durak + sürekli koridor yolu | **NOT TESTED** |
| **M04 (S04)** | `Rota Optimizasyonu → Optimizasyon Çalışmaları` | `SIP-2026-0004` (5 durak) | **Üç Algoritmayı Çalıştır** | B=`90,0018 m`, NN=`85,7160 m`, 2-opt=`80,0016 m` | NN `+%4,76`, 2-opt **`+%11,11`** (ek `+%6,67`) | 2-opt `En İyi` rozetli, `1 iyileştirme / 2 tarama / 20 aday` | Mesafeler + iyileştirme % + geçmiş kaydı | **NOT TESTED** |
| **M05 (S05)** | `Rota Optimizasyonu → Optimizasyon Çalışmaları` | `SIP-2026-0007` (10 durak) | **Üç Algoritmayı Çalıştır** | B=`122,8596 m`, NN=`104,2878 m`, 2-opt=`95,7162 m` | NN `+%15,12`, 2-opt **`+%22,09`** (ek `+%8,22`) | 10 durak, `2 iyileştirme / 3 tarama / 135 aday`, algoritma sekmeleri DB'ye yazmadan geçiş yapar | Mesafeler + istemci tarafı sekme geçişi | **NOT TESTED** |
| **M06 (S06)** | `Rota Optimizasyonu → Optimizasyon Çalışmaları` | `SIP-2026-0008` (25 ürün / 17 durak) | **Üç Algoritmayı Çalıştır** | B=`178,5750 m`, NN=`144,2886 m`, 2-opt=`102,8592 m` | NN `+%19,20`, 2-opt **`+%42,40`** (ek **`+%28,71`**) | `4 iyileştirme / 5 tarama / 680 aday`; paralel çoklu geçiş okları (K3-A); `Baseline (92 adım)` / `NN (82)` / `2-opt (60)` geçişi | 17 durak + 0 engel ihlali + birebir mesafe | **NOT TESTED** |
| **M07 (Geçmiş & Tekrar)** | `Rota Optimizasyonu → Optimizasyon Sonuçları` | `SIP-2026-0008` ve `SIP-2026-0001` | **Detay**'a tıkla, filtreleri dene, geri dön | Kayıt sayısı artmaz; **Tekrar Optimize Et** yeni `Run #` üretir | — | Depo, sipariş numarası, tarih ve durum filtreleri çalışır; geçmiş kayıt snapshot üzerinden açılır | Yeni kayıt oluşmadan snapshot açılır | **NOT TESTED** |
| **M08 (Yetki & Durum)** | `Siparişler` + Viewer (`ayse.kaya`) + Picker (`deniz.hancer`) | `SIP-2026-0006` (`İptal Edildi`), `/Optimizations`, `/Optimizations/Create` | İptal siparişte buton yokluğu; Viewer ile `Index`/`Details` (200) ve `Create` (`AccessDenied`); Picker ile `Index`/`Create` (`AccessDenied`) | Engellenir / Rol bazlı ayrım | — | İptal siparişte "Rota Optimize Et" görünmez; Viewer yalnızca geçmişi görür, çalıştıramaz; Picker optimizasyon ekranlarına giremez | `View` ve `Execute` izinleri ayrık çalışır | **NOT TESTED** |
| **M09 (Task 01–04 Regresyon)** | Sidebar: `Depolar`, `Depo Yerleşimleri`, `Graf`, `Ürünler`, `Toplama Noktaları`, `Siparişler` | `WH-34-0002` | İlgili ekranları salt okunur aç ve gez | Tüm ekranlar `200 OK` ile hatasız açılır | — | Mevcut depo, yerleşim, graf (140 düğüm / 208 kenar), ürün (50), toplama noktası (20) ve sipariş (8) verileri eksiksiz | Sıfır konsol/sayfa hatası | **NOT TESTED** |

---

## 3. Notlar

- Optimizasyon çalıştırmak sipariş durumunu (`Ready`) **değiştirmez**.
- Aynı sayfadaki formun yanlışlıkla çift gönderilmesi `IdempotencyKey` + SQL Server `sp_getapplock` ile tek çalışmaya indirgenir; bilinçli yeni optimizasyon için her yeni `Create` veya **Tekrar Optimize Et** aksiyonu yeni bir `IdempotencyKey` üretir.
- Sipariş veya depo yerleşimi bir optimizasyon sonrasında değiştirilirse, geçmiş çalışmanın detay ekranında eski rota geometrisi ve mesafeleri bozulmadan korunur ve üst bilgi çubuğunda değişiklik uyarısı gösterilir.
