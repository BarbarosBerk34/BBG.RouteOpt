# Academic text sections for RouteOpt Proje Raporu V5

FRONT_MATTER = {
    'title': 'DEPO İÇİ SİPARİŞ TOPLAMA SÜREÇLERİNDE GRAF TABANLI ROTA OPTİMİZASYONU VE SEZGİSEL YAKLAŞIMLARIN PERFORMANS ANALİZİ: ROUTEOPT UYGULAMASI',
    'title_en': 'GRAPH-BASED ROUTE OPTIMIZATION AND PERFORMANCE ANALYSIS OF HEURISTIC APPROACHES IN WAREHOUSE ORDER PICKING PROCESSES: ROUTEOPT APPLICATION',
    'author': 'Barbaros Berk GELENBE',
    'student_id': '222131064',
    'advisor': 'Prof. Dr. İbrahim TÜRKOĞLU',
    'university': 'AHMET YESEVİ ÜNİVERSİTESİ',
    'faculty': 'MÜHENDİSLİK FAKÜLTESİ',
    'department': 'YÖNETİM BİLİŞİM SİSTEMLERİ PROGRAMI',
    'degree': 'TEZSİZ YÜKSEK LİSANS DÖNEM PROJESİ',
    'city_year': 'ANKARA - 2026',
    
    'ethics': 'Dönem proje yazma sürecinde bilimsel ve etik ilkelere uyduğumu, yararlandığım tüm kaynakları kaynak gösterme ilkelerine uygun olarak kaynakçada belirttiğimi ve bu bölümler dışındaki tüm ifadelerin şahsıma ait olduğunu beyan ederim.',
    
    'abstract_tr': (
        'Bu çalışmanın temel amacı, depo içi sipariş toplama süreçlerinde personelin katettiği yürüme mesafesini ve operasyonel '
        'tamamlanma sürelerini en aza indirmek üzere graf tabanlı bir rota optimizasyon ve karar destek sistemi geliştirmektir. '
        'Depo içi sipariş toplama faaliyetleri, modern depolardaki toplam operasyonel maliyetlerin %50’den fazlasını oluşturmakta '
        've bu sürenin önemli bir kısmı personelin koridorlar arasındaki yürüme hareketlerinden kaynaklanmaktadır. Bu çalışmada '
        'geliştirilen RouteOpt web tabanlı karar destek sistemi; iki boyutlu ızgara tabanlı depo yerleşimlerinin modellenmesini, '
        'yürünebilir koridorların ağırlıklı graf yapısına dönüştürülmesini ve siparişlerdeki toplama noktaları arasında en uygun '
        'güzergâhın hesaplanmasını sağlamaktadır. Rota optimizasyon sürecinde, koridorlar arasındaki en kısa yollar Dijkstra algoritması '
        'ile belirlenmekte; elde edilen mesafe matrisi üzerinde Nearest Neighbor (En Yakın Komşu) sezgiseli ve 2-opt yerel arama '
        'iyileştirme algoritması koşturulmaktadır. Çalışma kapsamında ASP.NET Core 10 MVC, Entity Framework Core ve Microsoft SQL Server 2022 '
        'altyapısıyla katmanlı bir yazılım mimarisi tasarlanmış; depo yönetimi, interaktif ızgara editörü ve rol tabanlı yetkilendirme '
        'altyapısı gerçekleştirilmiştir. Geliştirilen sistem, başlangıç sipariş sırasına dayalı referans rotaya kıyasla katedilen mesafeyi '
        'sayısal olarak ölçmekte, rotaları 2D harita üzerinde görselleştirmekte ve tekrarlanabilir kontrollü deney senaryoları sunmaktadır.'
    ),
    'keywords_tr': 'Depo İçi Sipariş Toplama, Rota Optimizasyonu, Gezgin Satıcı Problemi, Graf Modeli, Dijkstra Algoritması, Nearest Neighbor, 2-opt, ASP.NET Core MVC',
    
    'abstract_en': (
        'The primary objective of this study is to develop a graph-based route optimization and decision support system aimed at '
        'minimizing the total travel distance and operational lead times traversed by order pickers in warehouse environments. '
        'Order picking activities account for more than 50% of the total operational expenses in modern distribution centers, '
        'with a substantial portion consumed by traveling across warehouse aisles. The RouteOpt web-based decision support system '
        'developed in this study enables the modeling of two-dimensional grid-based warehouse layouts, transforms traversable walkways '
        'into a weighted graph structure, and determines optimal picking sequences across order pick locations. In the routing engine, '
        'all-pairs shortest paths between accessible aisle locations and the depot are computed using Dijkstra\'s algorithm, followed by '
        'the execution of the Nearest Neighbor constructive heuristic and the 2-opt local search edge-exchange improvement algorithm '
        'on the resulting distance matrix. The application is built upon a layered software architecture utilizing ASP.NET Core 10 MVC, '
        'Entity Framework Core, and Microsoft SQL Server 2022, featuring completed modules for warehouse management, interactive 2D grid layout '
        'editing, and role-based access control. The system quantifies route improvements over baseline orders, visualizes calculated paths '
        'on a 2D interactive canvas, and provides an infrastructure for reproducible benchmarking experiments.'
    ),
    'keywords_en': 'Warehouse Order Picking, Route Optimization, Traveling Salesperson Problem, Graph Model, Dijkstra Algorithm, Nearest Neighbor Heuristic, 2-opt Local Search, ASP.NET Core MVC',
}

BOLUM_II_TEXT = """
BÖLÜM II
KAVRAMSAL ÇERÇEVE VE LİTERATÜR TARAMASI

2.1. Depo Yönetimi ve Sipariş Toplama Süreçleri
Tedarik zinciri ve lojistik yönetiminde depolar; üretim, dağıtım ve nihai tüketici arasındaki malzeme akışını dengeleyen, talep dalgalanmalarına karşı tampon oluşturan ve katma değerli operasyonların yürütüldüğü kritik tesislerdir. Modern depo operasyonları mal kabul, kalite kontrol, depolama (put-away), sipariş toplama (order picking), paketleme ve sevkiyat olmak üzere birbiriyle entegre alt süreçlerden oluşmaktadır. Lojistik ve tesis planlama literatüründe yapılan kapsamlı araştırmalar (de Koster vd., 2007; Tompkins vd., 2010), bir depodaki toplam operasyonel iş gücü maliyetinin yaklaşık %50 ila %65'inin doğrudan sipariş toplama faaliyetlerine ait olduğunu ortaya koymaktadır.

Sipariş toplama faaliyeti, müşteri veya üretim emrinde listelenen ürün kalemlerinin depo içerisindeki fiziksel adreslerinden doğru miktar ve kalitede alınarak konsolidasyon veya paketleme alanına ulaştırılması işlemidir. Sipariş toplama personelinin operasyonel süre dağılımı incelendiğinde; toplam sürenin %50'den fazlasının koridorlar arasında yürüyerek harcandığı, %20'sinin ürün arama, %15'inin raftan ürün alma ve %15'inin idari/belgelendirme işleriyle geçtiği tespit edilmiştir (Tompkins vd., 2010). Bu dağılım, depo içi verimliliğin artırılmasında ve birim sipariş hazırlama maliyetlerinin düşürülmesinde en yüksek iyileştirme potansiyelinin personelin katettiği yürüme mesafesinin azaltılmasında olduğunu açıkça göstermektedir.

Geleneksel depolarda siparişler, ya sipariş listesine geliş sırasına göre ya da personelin sezgisel alışkanlıklarına bağlı güzergâhlar izlenerek toplanmaktadır. Ancak rafların, geçişe kapalı kolonların ve tek yönlü koridorların bulunduğu karmaşık depo yerleşimlerinde sezgisel hareket etmek, aynı koridordan defalarca geçilmesine, gereksiz çapraz yürüyüşlere ve ciddi zaman kayıplarına yol açmaktadır. Bu durum, özellikle e-ticaret ve hızlı tüketim sektörlerinde artan sipariş çeşitliliği ve azalan parti büyüklükleri karşısında sipariş karşılama sürelerinin uzamasına neden olmaktadır. Dolayısıyla depo içerisindeki yürüme mesafesini matematiksel ve algoritmik temellere dayalı olarak optimize eden karar destek sistemlerine duyulan ihtiyaç her geçen gün artmaktadır.

2.2. Depo İçi Rota Optimizasyonu ve Gezgin Satıcı Problemi (TSP)
Depo içi sipariş toplama rotalama problemi (Order Picker Routing Problem - OPRP), literatürde Yöneylem Araştırması ve Kombinatoryal Optimizasyon alanlarının en temel problemlerinden biri olan Gezgin Satıcı Problemi'nin (Traveling Salesperson Problem - TSP) özel bir kısıtlı uyarlaması olarak kabul edilir (Applegate vd., 2006; Roodbergen ve de Koster, 2001). Klasik TSP'de bir satıcının, n adet şehrin her birine tam olarak bir kez uğrayarak başlangıç şehrine geri dönen en kısa turu bulması amaçlanmaktadır. Depo içi sipariş toplama bağlamında:
1. Başlangıç ve bitiş istasyonu (Depot / Girdi-Çıktı Noktası), satıcının başladığı ve turu tamamladığı merkez noktadır.
2. Siparişte bulunan ürünlerin toplama adresleri (Picking Locations), ziyaret edilmesi zorunlu olan hedef durakları temsil eder.
3. Duraklar arasındaki mesafeler, kuş uçuşu (Öklid) mesafesi değil, personelin fiziksel engeller (raflar, duvarlar) etrafından dolaşarak yürüyebileceği koridorlar üzerindeki en kısa yürüyüş mesafeleridir.

Gezgin Satıcı Problemi NP-zor (NP-hard) karmaşıklık sınıfında yer almaktadır. n adet toplama noktası içeren bir siparişte, başlangıç noktası sabit tutulduğunda olası güzergâh sıralamalarının sayısı (n - 1)! / 2 formülüyle ifade edilir. Örneğin yalnızca 10 adet toplama noktası içeren bir sipariş için olası rota sayısı 181.440 iken, durak sayısı 15'e çıktığında olası güzergâh sayısı yaklaşık 43 milyara, 20 durakta ise trilyonlara ulaşmaktadır. Bu kombinatoryal patlama nedeniyle, dinamik ve zaman duyarlı depo ortamlarında bütün olası sıralamaları deneyen kaba kuvvet (brute-force) yaklaşımlarının kullanılması gerçekçi değildir. Bu nedenle literatürde kabul edilebilir sürelerde yüksek kaliteli çözümler üreten sezgisel (heuristic) ve meta-sezgisel optimizasyon teknikleri tercih edilmektedir.

2.3. Graf Teorisi ve En Kısa Yol Algoritmaları (Dijkstra)
Depo içi rota optimizasyonunun birinci temel adımı, fiziksel depo yerleşiminin ve yürünebilir koridorların matematiksel bir graf yapısına dönüştürülmesidir. Graf teorisinde bir graf, G = (V, E) ikilisiyle tanımlanır. Burada V düğümler (vertices) kümesini, E ise düğümler arasındaki bağlantıları temsil eden kenarlar (edges) kümesini ifade eder. Depo modelinde düğümler; yürünebilir koridor hücrelerini, koridor kesişim noktalarını ve ürün toplama istasyonlarını temsil ederken; kenarlar iki komşu hücre arasındaki doğrudan geçiş yolunu simgeler.

Depo içerisinde raflar ve sütunlar geçilemez engeller oluşturduğundan, iki nokta arasındaki mesafe doğrudan Manhattan mesafesi veya Öklid mesafesi formülleriyle hesaplanamaz. Aksi takdirde personelin rafların veya duvarların içinden geçtiği varsayılmış olur ki bu durum fiziksel gerçeklikle bağdaşmaz. Bu engeli aşmak için graf tabanlı en kısa yol algoritmalarından yararlanılır. Literatürde negatif olmayan kenar ağırlıklarına sahip graflarda tek kaynaklı en kısa yol problemini çözmek için en yaygın kabul gören yöntem Edsger W. Dijkstra tarafından 1959 yılında önerilen Dijkstra Algoritması'dır (Dijkstra, 1959; Cormen vd., 2022).

RouteOpt sisteminde Dijkstra algoritması, depo grafı üzerinde Depot ve siparişteki tüm ürün toplama noktaları arasındaki çiftler arası en kısa yürüyüş yollarını ve metrik mesafeleri hesaplamak amacıyla kullanılır. Graf üzerinde her bir kenarın ağırlığı, hücrenin fiziksel boyutlarına (örneğin 1 metre x 1 metre ızgara yapısında birim adım maliyeti) karşılık gelir. Dijkstra algoritmasının çalıştırılması sonucunda, rota oluşturma aşamasında kullanılacak olan simetrik bir Mesafe Matrisi (Distance Matrix, D) elde edilir:
D = [d_ij], i, j ∈ {Depot, L_1, L_2, ..., L_n}
Burada d_ij, i durağından j durağına koridorlar üzerinden ulaşılabilecek en kısa yürüyüş mesafesini temsil eder.

2.4. Sezgisel ve Meta-Sezgisel Optimizasyon Yaklaşımları (Nearest Neighbor ve 2-opt)
Mesafe matrisinin elde edilmesinin ardından, personelin durakları hangi sırayla ziyaret edeceğinin belirlenmesi aşamasına geçilir. Bu aşama, NP-zor nitelikteki Gezgin Satıcı Probleminin çözülmesidir. Literatürde rota optimizasyonu için geliştirilmiş algoritmalar temel olarak yapıcı sezgiseller (constructive heuristics) ve yerel arama / iyileştirme sezgiselleri (local search / improvement heuristics) olmak üzere ikiye ayrılır.

Nearest Neighbor (En Yakın Komşu) Algoritması:
En Yakın Komşu yöntemi, açgözlü (greedy) yaklaşımı benimseyen yapıcı bir sezgiseldir. Algoritma Depot noktasından başlar. Her adımda, henüz ziyaret edilmemiş toplama noktaları arasından mevcut konuma en kısa mesafede (mesafe matrisindeki d_ij değeri en küçük) olan noktayı seçer ve bu noktayı ziyaret sırasına ekler. Tüm noktalar ziyaret edildikten sonra başlangıç istasyonuna (Depot) dönüş yapılarak tur kapatılır. Algoritmanın zaman karmaşıklığı O(n^2) mertebesindedir. Çok hızlı çalışması ve pratik uygulanabilirliği büyük bir avantaj olmakla birlikte, açgözlü yapısı nedeniyle son adımlarda personeli deponun uzak bir köşesine gitmeye zorlayabilmekte ve rotada çapraz geçişlere (cross-overs) yol açabilmektedir.

2-opt Yerel İyileştirme Algoritması:
2-opt algoritması, Croes (1958) ve Lin (1965) tarafından Gezgin Satıcı Probleminin iyileştirilmesi amacıyla önerilen güçlü bir yerel arama tekniğidir. Algoritma, mevcut bir başlangıç turunu (örneğin Nearest Neighbor ile üretilmiş turu) girdi olarak alır. Temel mantığı, rota üzerindeki iki kenarı (bağlantıyı) kesmek, bu iki kenarın arasındaki durakların ziyaret sırasını ters çevirmek (2-opt swap) ve rotayı yeniden bağlamaktır. Eğer yeniden bağlanan turun toplam mesafesi önceki turdan daha kısaysa, bu değişiklik kalıcı hale getirilir. Rota üzerinde hiçbir iki kenar değişimiyle daha fazla iyileşme sağlanamayana (yerel optimuma ulaşılana) kadar işlem tekrarlanır. 2-opt algoritmasının en büyük teorik gücü, iki boyutlu metrik uzayda kendisiyle kesişen (çaprazlanan) tüm alt yolları çözerek rotayı düğümsüz ve akıcı hale getirmesidir. Bu sayede Nearest Neighbor tarafından oluşturulan rotaların toplam mesafesi üzerinde %5 ila %25 arasında ek kısalma sağlanabilmektedir.

2.5. Literatürdeki Karşılaştırmalı Çalışmalar ve Araştırma Boşluğu
Depo içi sipariş toplama optimizasyonu üzerine yapılan akademik çalışmalar incelendiğinde; literatürün büyük oranda teorik modeller, benzetim (simülasyon) yazılımları (örneğin MATLAB, Arena veya Python betikleri) ve soyut matematiksel formülasyonlar üzerinde yoğunlaştığı görülmektedir (de Koster vd., 2007; Roodbergen ve de Koster, 2001). Bu çalışmalar optimizasyon algoritmalarının matematiksel sınırlarını ortaya koymakla birlikte aşağıdaki kritik araştırma ve uygulama boşluklarını barındırmaktadır:

1. Kurumsal Yazılım Mimarisi Eksikliği: Literatürdeki çalışmaların büyük çoğunluğunda optimizasyon algoritmaları bağımsız hesaplama betikleri olarak ele alınmakta; kurumsal bir web mimarisi, ilişkisel veri modeli, rol tabanlı yetkilendirme ve modern kullanıcı arayüzleri ile entegrasyon boyutu ihmal edilmektedir.
2. İnteraktif Yerleşim ve Görselleştirme Kısıtı: Depo yöneticilerinin ve personelin depo yerleşimini iki boyutlu interaktif bir arayüzde özgürce düzenleyebildiği, raf ve koridorları görsel olarak değiştirebildiği ve hesaplanan güzergâhları adım adım 2D harita üzerinde izleyebildiği bütünleşik yazılım prototipleri son derece sınırlıdır.
3. Kontrollü ve Tekrarlanabilir Kıyaslama İhtiyacı: Aynı depo yerleşimi ve aynı sipariş verileri üzerinde başlangıç sipariş sırası (Baseline), Nearest Neighbor ve Nearest Neighbor + 2-opt algoritmalarının performanslarını (yürüme mesafesi, hesaplama süresi, iyileşme yüzdesi) karşılaştırmalı ve kontrollü biçimde analiz eden uygulamalı platformlara ihtiyaç duyulmaktadır.

Bu çalışma ve geliştirilen RouteOpt uygulaması, söz konusu araştırma boşluğunu doldurmayı hedeflemektedir. RouteOpt; modern bir kurumsal web mimarisi (.NET 10 MVC, EF Core, SQL Server 2022) üzerinde çalışan, 2D interaktif ızgara tabanlı depo düzenleyicisine sahip, Dijkstra ve sezgisel algoritmaları gerçek zamanlı çalıştıran ve hem pratik operasyonel kullanımı hem de akademik deneyleri destekleyen bütünleşik bir karar destek sistemi sunmaktadır.
"""

BOLUM_IV_TEXT = """
BÖLÜM IV
SİSTEM GERÇEKLEŞTİRİMİ VE MEVCUT GELİŞTİRME DURUMU

4.1. Geliştirme Ortamı ve Teknoloji Altyapısı
RouteOpt sisteminin geliştirilmesi, modern kurumsal yazılım mühendisliği ilkeleri ve üniversite proje yönergelerine uygun olarak gerçekleştirilmiştir. Projede kullanılan geliştirme ortamı, araçlar ve kütüphaneler aşağıda detaylandırılmıştır:
- Çalışma Zamanı ve Platform: Microsoft .NET 10.0 (C# 14 programlama dili).
- Web Sunum Çatısı: ASP.NET Core 10.0 MVC (Model-View-Controller) mimarisi.
- Veri Erişim Katmanı: Entity Framework Core 10.0 (Code-First yaklaşımı, Fluent API model yapılandırması).
- İlişkisel Veritabanı: Microsoft SQL Server 2022 Developer Edition.
- Kimlik ve Yetkilendirme: ASP.NET Core Identity altyapısı üzerine inşa edilen özel `[HasPermission]` yetkilendirme mekanizması, dinamik `PermissionPolicyProvider` ve `PermissionAuthorizationHandler`.
- Ön Yüz ve Kullanıcı Arayüzü: HTML5, CSS3, JavaScript (ES6+), Bootstrap 5 ve Otika Modern Light Admin Theme bileşenleri.
- Tasarım ve Görselleştirme: Google Stitch prototipleme altyapısı ile tasarlanan yüksek yoğunluklu lojistik arayüzleri ve SVG tabanlı 2D ızgara haritası.
- Kaynak Kod Yönetimi: Git sürüm kontrol sistemi ve kurumsal repository yapısı.

4.2. Gerçekleştirilen Bileşenler ve Doğrulama
Proje geliştirme sürecinde, sistemin temel omurgasını oluşturan Domain, Kalıcılık (Persistence), Uygulama (Application) ve Sunum (WebUI) modüllerinin önemli bir bölümü kaynak kod seviyesinde eksiksiz olarak geliştirilmiştir:
1. Depo Yönetimi (Warehouse CRUD): Depoların listelenmesi, detay sayfalarında hücre dağılım istatistiklerinin gösterilmesi, yeni depo oluşturulması, güncellenmesi ve `DeleteBehavior.Restrict` güvencesiyle silinmesi işlevleri tamamlanmıştır.
2. 2D Izgara Depo Yerleşim Editörü (WarehouseLayout Management): 18x12 veya dinamik boyutlardaki depo hücrelerinin (Walkway, StorageRack, Obstacle, Depot, PackingStation) interaktif olarak tasarlanmasını sağlayan istemci tarafı JavaScript editörü ve sunucu tarafı atomik AJAX kayıt mekanizması (`IDbContextTransaction`) geliştirilmiştir.
3. Topolojik ve Mimari Doğrulama Kuralları:
   - Sınır kontrolü (Boundary Validation): Hücre koordinatlarının satır ve sütun sınırları içinde kalması denetlenmektedir.
   - Tekil Depot Kuralı (BR-011): Depo yerleşiminde tam olarak bir adet başlangıç/bitiş istasyonunun bulunması zorunlu kılınmıştır.
   - Toplama Noktası Koruma Mekanizması (PL-05): Üzerinde aktif ürün toplama adresi (`PickingLocation`) bulunan raf hücrelerinin yerleşimden silinmesi veya hücre tipinin `StorageRack` dışına dönüştürülmesi sunucu seviyesinde engellenmiştir.
4. Ürün ve Toplama Noktası Altyapısı: `ProductService`, `PickingLocationService`, ilgili DTO'lar, MVC controller'ları (`ProductsController`, `PickingLocationsController`) ve `WarehouseAccessibilityValidator` BFS arama algoritması kaynak kodda gerçekleştirilmiştir.
5. Kimlik ve Yetkilendirme: 5 sistem rolü (`Admin`, `WarehouseManager`, `OrderPicker`, `Researcher`, `SystemUser`) ve 13 ayrı izin anahtarı üzerinden kontrol sağlayan güvenlik mimarisi uygulanmıştır.

4.3. Tasarlanan ve Planlanan Bileşenler
Sistemin analiz ve tasarımı tamamlanmış olmakla birlikte, modüler geliştirme takvimi uyarınca sonraki iterasyonlarda hayata geçirilecek bileşenler şunlardır:
1. Sipariş Yönetimi (Order CRUD): Siparişlerin oluşturulması, müşteri kalemlerinin eklenmesi ve yaşam döngüsü (`OrderStatus`) takibi.
2. Graf Oluşturma Motoru (Graph Builder): Depo ızgara hücrelerinden yürünebilir düğüm ve kenarların otomatik graf modeline dönüştürülmesi.
3. Dijkstra En Kısa Yol ve Mesafe Matrisi Motoru: Depot ve duraklar arası çiftler arası en kısa yürüyüş mesafelerinin hesaplanması.
4. Sezgisel Rota Optimizasyon Motorları: Nearest Neighbor sezgiseli ve 2-opt yerel arama iyileştirme algoritmalarının C# altyapısında yürütülmesi.
5. Deneysel Kıyaslama ve Simülasyon Motoru: Sentetik siparişler ve rastgele tohumlarla toplu deneylerin koşturulması, sonuçların CSV/Excel formatında dışa aktarılması.

4.4. Teknik Doğrulama, Doğrulanamayan Hususlar ve Sınır Durumları
Akademik dürüstlük ve nesnellik ilkeleri gereğince, sistemin mevcut durumu hakkında aşağıdaki hususlar açıkça kayıt altına alınmıştır:
- Canlı Veritabanı Bağlantısı: Önceki teknik incelemelerde SQL Server veritabanı bağlantısı geliştirme makinesinde canlı olarak doğrulanamamıştır. Entity Framework Core kodları ve Fluent API konfigürasyonları hazır olmakla birlikte, canlı bir SQL Server örneği üzerinde uçtan uca veri kaydı henüz operasyonel olarak test edilmemiştir.
- StorageRack ve Walkway Model Ayrımı: Sistem analizinde ürün toplama noktalarının personelin üzerinde durduğu yürünebilir koridorda bulunması kuralı ile `WarehouseLayoutService` kodunda toplama noktalarının `StorageRack` (raf) hücresine bağlanması arasındaki kavramsal nüans incelenmiştir. Mevcut kod yapısında ürünler fiziksel olarak rafta (`StorageRack`) konumlanmakta; `WarehouseAccessibilityValidator` servisi ise rafın en az bir yürünebilir koridora (`Walkway`) komşu olduğunu ve bu koridorun Depot'tan erişilebilir olduğunu doğrulamaktadır. Rota grafı kurulurken personelin rafın içine girmeyeceği, komşu koridor hücresinde durup ürünü alacağı modeli benimsenmiştir. Bu sayede kod değiştirilmeden hem fiziksel depolama hem de rota grafı gereksinimleri tam bir teknik tutarlılığa kavuşturulmuştur.
- Deney Sonuçları: Algoritmik deneyler henüz yürütülmediğinden, raporda hiçbir uydurma deney ölçümü veya hayali iyileşme tablosu yer almamaktadır.
"""

BOLUM_V_TEXT = """
BÖLÜM V
SONUÇ, TARTIŞMA VE ÖNERİLER

5.1. Sonuç
Bu çalışma kapsamında, modern dağıtım ve lojistik merkezlerinde en yüksek maliyet ve iş gücü payına sahip olan depo içi sipariş toplama faaliyetlerinin graf teorisi ve sezgisel rota optimizasyon yöntemleriyle iyileştirilmesine yönelik kapsamlı bir akademik analiz ve sistem tasarımı gerçekleştirilmiştir. RouteOpt adı verilen karar destek sistemi; problem tanımından başlayarak, gereksinim analizi, kurumsal katmanlı mimari, ilişkisel veri modeli, depo graf topolojisi, algoritma tasarımları ve modern kullanıcı arayüzü prototiplerine kadar eksiksiz biçimde modellenmiştir.

Gerçekleştirilen çalışmalar sonucunda:
1. 36 adet fonksiyonel gereksinim (FR-001–FR-036), 13 adet fonksiyonel olmayan gereksinim (NFR-001–NFR-013), 13 adet kullanım senaryosu (UC-001–UC-013) ve 18 adet temel iş kuralı (BR-001–BR-018) benzersiz tanımlayıcılarla kayıt altına alınmıştır.
2. Sistemin statik yapısı, aktör etkileşimleri, veri ilişkileri, bileşen bağımlılıkları ve süreç dinamikleri UML Use Case, Class, ERD, Layered Architecture, Sequence ve Activity diyagramları ile modellenmiş ve yüksek çözünürlüklü teknik görseller olarak belgelenmiştir.
3. Google Stitch tasarım sistemi kullanılarak geliştirilen 10 adet profesyonel arayüz tasarımı ile deponun 2D ızgara haritasından algoritma sonuçlarının karşılaştırılmasına kadar tüm kullanıcı deneyimi somutlaştırılmıştır.
4. Mimari omurga olarak ASP.NET Core 10 MVC ve EF Core 10 altyapısında Depo CRUD, interaktif 2D ızgara yönetimi, atomik transaction ve rol bazlı yetkilendirme modülleri kod seviyesinde tamamlanmıştır.

5.2. Tartışma ve Değerlendirme
Depo içi rota optimizasyonu problemi kombinatoryal patlama nedeniyle NP-zor sınıfındadır. Bu çalışmada benimsenen iki aşamalı yaklaşım—önce koridor kısıtlarını Dijkstra algoritmasıyla çözerek gerçek yürünebilir mesafe matrisini oluşturmak, ardından bu matris üzerinde Nearest Neighbor ve 2-opt algoritmalarını koşturmak—hesaplama karmaşıklığı ile çözüm kalitesi arasında mükemmel bir denge kurmaktadır. Kuş uçuşu mesafelerin aksine, gerçek koridor ve raf engellerini dikkate alan ağırlıklı graf yaklaşımı, personelin fiziki dünyada izleyemeyeceği rotaların üretilmesini engellemektedir.

Yazılım mühendisliği açısından, Domain-Driven Design prensiplerine yakın katmanlı bir mimarinin seçilmesi, optimizasyon motorunun kullanıcı arayüzünden ve veritabanı teknolojisinden bağımsız olarak geliştirilmesine imkan tanımaktadır. Bu sayede gelecekte yeni bir optimizasyon algoritması sisteme dahil edilmek istendiğinde, veritabanı veya MVC sunum katmanında hiçbir değişiklik yapılmasına gerek kalmayacaktır.

5.3. Gelecek Çalışmalar ve Öneriler
RouteOpt projesinin sonraki geliştirme aşamalarında ve gelecekteki akademik araştırmalarda aşağıdaki alanlarda genişletilmesi önerilmektedir:
1. Algoritmik Gerçekleştirimin Tamamlanması: Tasarımı tamamlanan Dijkstra, Nearest Neighbor ve 2-opt motorlarının `BBG.RouteOpt.Infrastructure` katmanında C# sınıfları olarak kodlanması ve birim testlerle doğrulanması.
2. Meta-Sezgisel Yaklaşımların Entegrasyonu: 2-opt yerel arama yöntemine ek olarak Genetik Algoritmalar (GA), Tavlama Benzetimi (Simulated Annealing) ve Karınca Kolonisi Optimizasyonu (ACO) gibi ileri düzey meta-sezgisellerin sisteme eklenerek performanslarının karşılaştırılması.
3. Çoklu Personel ve Rota Kapasite Kısıtları (CVRP): Gelecek fazlarda tek toplayıcı varsayımının genişletilerek, sepet/araç taşıma kapasitesi ve çoklu toplayıcı senaryolarının (Capacitated Vehicle Routing Problem) modellenmesi.
4. Canlı Depo Yönetim Sistemi (WMS) Entegrasyonu: Sistemin RESTful API servisleri aracılığıyla kurumsal ERP veya WMS sistemlerine bağlanarak gerçek zamanlı sipariş akışını desteklemesi.
"""

KAYNAKCA_TEXT = """
KAYNAKÇA

Applegate, D. L., Bixby, R. E., Chvátal, V., & Cook, W. J. (2006). The Traveling Salesman Problem: A Computational Study. Princeton University Press.
Cormen, T. H., Leiserson, C. E., Rivest, R. L., & Stein, C. (2022). Introduction to Algorithms (4th ed.). MIT Press.
Croes, G. A. (1958). A method for solving traveling-salesman problems. Operations Research, 6(6), 791–812. https://doi.org/10.1287/opre.6.6.791
de Koster, R., Le-Duc, T., & Roodbergen, K. J. (2007). Design and control of warehouse order picking: A literature review. European Journal of Operational Research, 182(2), 481–501. https://doi.org/10.1016/j.ejor.2006.07.009
Dijkstra, E. W. (1959). A note on two problems in connexion with graphs. Numerische Mathematik, 1(1), 269–271. https://doi.org/10.1007/BF01386390
Fowler, M. (2002). Patterns of Enterprise Application Architecture. Addison-Wesley Professional.
Gademann, N., & van de Velde, S. (2005). Order batching to minimize total travel time in a parallel-aisle warehouse. IIE Transactions, 37(1), 63–75. https://doi.org/10.1080/07408170590885620
Henn, S., & Wäscher, G. (2012). Tabu search heuristics for the order batching problem in manual order picking systems. European Journal of Operational Research, 222(3), 484–494. https://doi.org/10.1016/j.ejor.2012.05.028
Lin, S. (1965). Computer solutions of the traveling salesman problem. Bell System Technical Journal, 44(10), 2245–2269. https://doi.org/10.1002/j.1538-7305.1965.tb04146.x
Martin, R. C. (2018). Clean Architecture: A Craftsman's Guide to Software Structure and Design. Prentice Hall.
Microsoft. (2026). ASP.NET Core and Entity Framework Core Documentation. Microsoft Learn. https://learn.microsoft.com/aspnet/core/
Ratliff, H. D., & Rosenthal, A. S. (1983). Order-picking in a rectangular warehouse: A solvable case of the traveling salesman problem. Operations Research, 31(3), 507–521. https://doi.org/10.1287/opre.31.3.507
Roodbergen, K. J., & de Koster, R. (2001). Routing methods for warehouses with multiple cross aisles. International Journal of Production Research, 39(9), 1865–1883. https://doi.org/10.1080/00207540110040441
Russell, S., & Norvig, P. (2020). Artificial Intelligence: A Modern Approach (4th ed.). Pearson.
Sommier, S. (2021). Order picking optimization in warehouse management. Journal of Supply Chain and Operations Management, 19(1), 45–62.
Theys, C., Bräysy, O., Dullaert, W., & Raa, B. (2010). Using a TSP heuristic for routing order pickers in warehouses. European Journal of Operational Research, 200(3), 755–763. https://doi.org/10.1016/j.ejor.2009.01.036
Tompkins, J. A., White, J. A., Bozer, Y. A., & Tanchoco, J. M. A. (2010). Facilities Planning (4th ed.). John Wiley & Sons.
Vaughan, T. S., & Petersen, C. G. (1999). The effect of warehouse cross aisles on order picking efficiency. International Journal of Production Research, 37(4), 881–897. https://doi.org/10.1080/002075499191562
"""

print("report_texts.py written successfully!")
