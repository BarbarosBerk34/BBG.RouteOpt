# RouteOpt Diyagramları

Bu klasör iki diyagram kümesi içerir:

```text
diagrams/
├── README.md
├── original/        V5 dönemine ait tarihsel diyagramlar (değiştirilmeden korunur)
└── final/
    ├── sources/     PlantUML kaynakları (.puml), ortak stil (_style.iuml) ve Use Case betiği (uc_routeopt.py)
    ├── svg/         Vektörel çıktılar
    ├── png/         300 DPI raster çıktılar
    └── render.ps1   Yeniden üretme betiği
```

## Güncel diyagramlar (`final/`)

| Dosya | Tür | Akademik rapor | İçerik |
|---|---|---|---|
| `uc_routeopt` | UML Use Case | Şekil 2.1 | 13 kullanım senaryosu, beş rol aktörü ve soyut Kullanıcı aktörü; izin tabanlı aktör eşlemesi |
| `arch_layers` | UML paket gösterimi | Şekil 3.1 | Beş projenin derleme zamanı bağımlılıkları |
| `arch_runtime` | Bileşen/iletişim şeması (UML dışı) | Şekil 3.2 | Optimizasyon isteğinin numaralı çalışma zamanı akışı |
| `erd_implemented` | ERD, crow's foot (UML dışı) | Şekil 3.3 | Gerçekleştirilmiş 12 domain tablosu ve ilişkileri |
| `class_routing` | UML Class | Şekil 3.4 | Rota optimizasyonu arayüzleri, gerçekleştirimleri ve bağımlılıkları |
| `seq_optimization_execute` | UML Sequence | Şekil 3.5 | Optimizasyon çalıştırma ve transaction içinde kayıt |
| `activity_optimization` | UML Activity | Şekil 3.6 | Baseline → NN → 2-opt sıralı akışı, karar ve birleşim düğümleri |
| `class_domain_entities` | UML Class | Yalnızca depo | Domain entity'leri ve çoklukları |
| `seq_layout_save` | UML Sequence | Yalnızca depo | Depo yerleşimi kaydetme ve doğrulama |

### Tasarım ilkeleri

- **Akademik sadeleştirme:** Diyagramlar kaynak kodun bire bir görsel karşılığı değildir. Parametre listeleri ve akışı açıklamayan öznitelikler çıkarılmıştır.
- **Kodla doğrulama:** Gösterilen türler, ilişkiler ve akış adımları kaynak kodla karşılaştırılarak doğrulanmıştır.
- **Algoritma sırası:**
  - Baseline ve Nearest Neighbor paralel değil, sıralı çalışır.
  - 2-opt yalnızca NN ziyaret sırasından başlar.
  - Mesafe matrisi çalıştırma başına bir kez oluşturulur.
- **Uygulanamaz sonuç:** NN uygulanamazsa 2-opt çalışmaz. Herhangi bir sonucun uygulanamaz olması tüm çalıştırmanın kaydını engeller (`OptimizationPersistenceService`).
- **Deney Yönetimi:** `ExperimentScenarios`, `ExperimentRuns` ve `ExperimentResults` tabloları ile entity'leri mevcuttur; servis ve ekranları yoktur. Diyagramlarda «servis yok» stereotipiyle işaretlenmiştir.
- **Sınıflandırma:** ERD ve çalışma zamanı şeması UML diyagramı olarak sınıflandırılmamıştır.

### Görsel standartlar

- A4 dikey sayfada 15,5 cm kullanılabilir genişliğe göre boyutlandırılmıştır.
- Temel yazı boyutu 14 px, yani %100 ölçekte 10,5 pt'dir. Sayfaya sığdırıldığında en küçük yazı 9 pt'nin altına düşmez.
- Sequence diyagramlarında veritabanı transaction'ı UML `critical` fragment'ı ile değil, Begin/Commit/Rollback mesajlarıyla gösterilir. Erken dönüşler `break` fragment'ıyla ifade edilir.
- Beyaz arka plan, siyah-beyaz (monochrome) baskı uyumlu.
- PNG çıktılar 300 DPI ile üretilir. SVG çıktılar vektöreldir.
- Türkçe karakterler UTF-8 ile işlenir: Ç ç Ğ ğ İ ı Ö ö Ş ş Ü ü.

## Yeniden üretme

PlantUML ikili dosyası depoya eklenmez.

| Araç | Sürüm | Not |
|---|---|---|
| PlantUML | 1.2024.7 | https://github.com/plantuml/plantuml/releases |
| Java | 11 veya üzeri | ELK yerleşimi Java 11+ gerektirir. Üretimde Temurin 21 kullanılmıştır. |
| Graphviz | Gerekmez | Sınıf, ERD ve mimari diyagramlarında yerleşik ELK yerleşimi kullanılır. |
| Python | 3.10 veya üzeri, Pillow | Yalnızca Use Case diyagramı için; Windows Arial yazı tipini kullanır. |

Depo kök dizininden tüm diyagramları yeniden üretmek için:

```powershell
powershell -ExecutionPolicy Bypass -File diagrams/final/render.ps1 -PlantUmlJar C:\araclar\plantuml-1.2024.7.jar -Java "C:\Program Files\Eclipse Adoptium\jdk-21\bin\java.exe"
```

Tek diyagram için `-Names "class_routing"` (virgülle birden fazla) eklenebilir. Betik her kaynak için şu komutları çalıştırır:

```powershell
java -DPLANTUML_LIMIT_SIZE=16384 -jar plantuml-1.2024.7.jar -charset UTF-8 -tsvg -o ..\svg <kaynak>.puml
```

```powershell
java -DPLANTUML_LIMIT_SIZE=16384 -jar plantuml-1.2024.7.jar -charset UTF-8 -tpng -Sdpi=300 -o ..\png <kaynak>.puml
```

`-charset UTF-8` parametresi Türkçe karakterlerin doğru işlenmesi için zorunludur.

Use Case diyagramı (Şekil 2.1) PlantUML ile değil, aynı geometriden SVG ve 300 DPI PNG üreten `sources/uc_routeopt.py` betiğiyle çizilir. PlantUML yerleşim motorları aktörleri sistem sınırının iki yanına dağıtmaya ve bağlantıları elips sınırlarında sonlandırmaya izin vermediği için bu yol seçilmiştir:

```powershell
python diagrams/final/sources/uc_routeopt.py
```

## Tarihsel diyagramlar (`original/`)

`original/` klasöründeki 16 dosya (8 PlantUML kaynağı ve 8 PNG), V5 rapor taslağı döneminde üretilmiş tarihsel tasarımlardır. İçerikleri değiştirilmeden bu klasöre taşınmıştır. Güncel uygulamayı temsil etmezler:

- PNG dosyalarında Türkçe karakterler bozuk görünür. Üretim sırasında `-charset UTF-8` kullanılmamıştır.
- `sequence_diagram_b` kodda bulunmayan sınıflara başvurur.
- `activity_diagram` Baseline ile Nearest Neighbor'ı paralel gösterir.
- `layered_architecture` algoritmaları Infrastructure katmanına yerleştirir.
- `erd_implemented` sipariş ve optimizasyon tablolarını içermez.
- `use_case_diagram` raporla farklı UC numaraları kullanır.

Güncel karşılıkları `final/` altındadır.

### SHA-256 değerleri

| Dosya | SHA-256 |
|---|---|
| `activity_diagram.png` | `0149CE49651EA21B8FEFC0BDEFF14EB761774AEEFEC1E9A685D9FF323E35E723` |
| `activity_diagram.puml` | `FF8E8E3DB25712487BE8AB8A698F52CF31893139880EE3A637553AC348B57007` |
| `class_diagram.png` | `07221A07E334CBC2C83FF36D463E7E7E079E765A803ACD854D0A7D3C5F33A7A6` |
| `class_diagram.puml` | `C9DECCC9E514AD02BEB5A8EF82B92EB0FA9A1960D9BB414BBABBDB23AC4FA9FA` |
| `erd_implemented.png` | `7C064EB872659F447405D1686355DE1C9B53DEE85526B850AFBA129A7C96DF16` |
| `erd_implemented.puml` | `8FC5DEB8063D09B769BAA0F6826C75CF6E55DE5EFD7257CD7EE8A169F2259527` |
| `erd_target.png` | `ADCA6CE2D5994141FBF3BD24B55ACAB4164DE0F7FB7A49793920979315DA9603` |
| `erd_target.puml` | `1D9FC7ED7ED459BDCAF094111E6D36A103C616219903F766F3B205A00D1F80EE` |
| `layered_architecture.png` | `B8D0507497F17578672423EC19EB04DFFBC9E1FD3EAA0BBB1F190589C6035B07` |
| `layered_architecture.puml` | `E951D36CDF1D763D5C6845342766571B11BD69301D410C9B83FE537C6248C210` |
| `sequence_diagram_a.png` | `5EDDEF0EB15B9D3D93EE4AB1A669156ECB240B3083DA70AE5700E709CE0B3EE4` |
| `sequence_diagram_a.puml` | `4AD02616FB6B5C897A992A6F91B60EB2954227CCBE80C08EDF5E480D7F2490B0` |
| `sequence_diagram_b.png` | `3F9BBCEF3FEB360786C1F4FC5ADA270743FDB9DA0914E9D1BDE20199EADE6591` |
| `sequence_diagram_b.puml` | `265CA05C7C848381498D09A7A52BEAB4DFC6DFD47DC7EB73C89493C0CB21A7BE` |
| `use_case_diagram.png` | `5760CABDDB07A07AC794C3D814B877860CF8FF17975910A2D37975DE4D4D6EAE` |
| `use_case_diagram.puml` | `A75E57AFE8398EB6118A5B7190B2795A1A7784A1104BD73609D869EB8C15865F` |
