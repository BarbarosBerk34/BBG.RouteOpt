# RouteOpt — Depo Graf Modeli, Topoloji Doğrulama ve Görselleştirme (Warehouse Graph Model)

Bu doküman, RouteOpt akademik rota optimizasyon sisteminde Task 04 kapsamında geliştirilen **ağırlıklı, yönsüz depo graf modelini**, topoloji doğrulama motorunu, BFS erişilebilirlik analizini, istatistik hesaplama altyapısını ve 2D görselleştirme arayüzünü detaylandırmaktadır.

---

## 1. Mimari Genel Bakış

Graf altyapısı, depo ızgara hücrelerinden (`WarehouseCell`) rota algoritmalarının (Dijkstra, Nearest Neighbor, 2-opt) doğrudan tüketebileceği, bellek içi, yüksek performanslı ve EF Core'dan bağımsız bir topoloji üretir:

```text
BBG.RouteOpt.Application/
└── Graph/
    ├── GraphNode.cs                      # Yürünebilir koridor/depot graf düğümü
    ├── GraphEdge.cs                      # Yönsüz, ağırlıklı fiziksel mesafe kenarı
    ├── WarehouseGraph.cs                 # Salt-okunur graf modeli ve çift yönlü komşuluk listesi
    ├── WarehouseGraphOptions.cs          # Yürünebilirlik ve topoloji merkezi kuralları
    ├── GraphValidationResult.cs          # Topoloji geçerlilik, hata ve uyarı modeli
    ├── WarehouseGraphStatistics.cs       # Düğüm, kenar, uzunluk ve bileşen istatistikleri
    ├── WarehouseGraphDto.cs              # JSON ve MVC veri transfer nesneleri
    ├── IWarehouseGraphBuilder.cs         # Bağımsız, deterministik graf oluşturucu sözleşmesi
    ├── WarehouseGraphBuilder.cs          # 4 yönlü komşuluk ve BFS analiz motoru
    └── IWarehouseGraphService.cs         # Depo ID bazlı salt-okunur veri erişim sözleşmesi

BBG.RouteOpt.Persistence/
└── Services/WarehouseGraphService.cs     # EF Core asenkron sorgulama ve builder entegrasyonu

BBG.RouteOpt.WebUI/
├── Controllers/WarehouseLayoutsController.cs # /Graph, /GraphData, /ValidateGraph endpoint'leri
├── Models/WarehouseLayouts/WarehouseLayoutViewModels.cs # WarehouseLayoutGraphViewModel
└── Views/WarehouseLayouts/Graph.cshtml   # SVG overlay'li interaktif 2D graf görselleştirme ekranı
```

---

## 2. Graf Veri Modeli

### 2.1. GraphNode (Graf Düğümü)
Yalnızca yürünebilir depo hücreleri düğüm olarak modellenir:
- `Id` (string, deterministik): `$"node_{Row}_{Column}"` (Örn: `"node_0_0"`, `"node_3_4"`).
- `WarehouseCellId` (Guid): Veritabanındaki `WarehouseCell.Id` referansı.
- `Row`, `Column` (int): Izgara koordinatları.
- `X`, `Y` (double): Hücre merkezinin metre cinsinden fiziksel koordinatları.
- `CellType` (WarehouseCellType): Hücrenin tipi (`Walkway` veya `Depot`).
- `IsDepot` (bool): `CellType == WarehouseCellType.Depot` durumunda `true`.

### 2.2. GraphEdge (Graf Kenarı)
İki komşu yürünebilir düğüm arasındaki yönsüz ve ağırlıklı bağlantıdır:
- `FromNodeId` (string) ve `ToNodeId` (string): Kanonik alfabetik sırada tutulur (`string.CompareOrdinal(FromNodeId, ToNodeId) <= 0`).
- `Weight` (double): Metre cinsinden pozitif ve sonlu fiziksel mesafe.
- **Yönsüzlük ve Tekillik:** Aynı fiziksel koridor bağlantısı `Edges` koleksiyonunda yalnızca **1 kez** saklanır; `Equals` ve `GetHashCode` kanonik ID çifti üzerinden çalışır ve duplicate edge oluşumu imkansızdır.

### 2.3. WarehouseGraph (Graf Modeli)
Algoritmaların güvenle okuyabilmesi için tüm koleksiyonlar dış müdahalelere kapatılmıştır (`IReadOnlyDictionary`, `IReadOnlyList`):
- `WarehouseId` (Guid): Depo kimliği.
- `DepotNodeId` (string?): Başlangıç/bitiş noktası düğüm kimliği.
- `Nodes`: `IReadOnlyDictionary<string, GraphNode>`.
- `Edges`: `IReadOnlyList<GraphEdge>`.
- `AdjacencyList`: `IReadOnlyDictionary<string, IReadOnlyList<GraphNeighbor>>` (Çift yönlü hızlı erişim).
- `PickingLocationConnections`: `IReadOnlyDictionary<Guid, IReadOnlyList<string>>` (Her toplama noktasının erişebildiği koridor komşuları).

---

## 3. Düğüm ve Yürünebilirlik Kuralları

Hücre tipi bazında yürünebilirlik eşleştirmesi `WarehouseGraphOptions` üzerinden merkezi olarak yönetilir:

| Hücre Tipi | Graf Düğümü mü? | Açıklama |
| :--- | :---: | :--- |
| **`Walkway`** (Koridor) | ✅ **Evet** | Yalnızca `IsAccessible == true` ise düğüm olur. |
| **`Depot`** (Başlangıç) | ✅ **Evet** | Yalnızca `IsAccessible == true` ise düğüm olur; rotaların başlangıç/bitişidir. |
| **`StorageRack`** (Raf) | ❌ **Hayır** | Raflar yürünemez. Ürün toplama, rafın önündeki koridor düğümünden yapılır. |
| **`Obstacle`** (Engel/Kolon) | ❌ **Hayır** | Fiziksel engeller üzerinden geçiş veya kenar oluşturulamaz. |
| **`PackingStation`** (Paketleme) | ❌ **Hayır** | Task 04 kuralları gereği yürünemez kabul edilir. İleride gerekirse `WarehouseGraphOptions.IncludePackingStationsAsWalkable` bayrağı ile açılabilir. |

> [!IMPORTANT]
> `IsAccessible == false` olan bir hücre, tipi `Walkway` veya `Depot` olsa dahi graf düğümüne dönüştürülmez.

---

## 4. Dört Yönlü Komşuluk ve Fiziksel Mesafe Ağırlıkları

Yalnızca 4 ana yönde (yukarı, aşağı, sol, sağ) kenar kurulur:
- Yukarı: `(row - 1, column)`
- Aşağı: `(row + 1, column)`
- Sol: `(row, column - 1)`
- Sağ: `(row, column + 1)`

### Kurallar:
1. **Çapraz Geçiş Yasağı:** Çapraz komşuluklar arasında hiçbir zaman kenar oluşturulmaz.
2. **Duvar / Engel / Raf Bariyeri:** İki yürünebilir hücre arasında raf veya engel varsa doğrudan kenar kurulamaz.
3. **Fiziksel Mesafe Hesabı:**
   $$\text{CellWidth} = \frac{\text{Warehouse.Width}}{\text{Warehouse.ColumnCount}}$$
   $$\text{CellHeight} = \frac{\text{Warehouse.Length}}{\text{Warehouse.RowCount}}$$
   - **Yatay Kenar (Sol/Sağ):** $\text{Weight} = \text{CellWidth}$ (metre)
   - **Dikey Kenar (Yukarı/Aşağı):** $\text{Weight} = \text{CellHeight}$ (metre)
4. Ağırlıklar her zaman pozitif ve sonludur ($\text{Weight} > 0$, NaN ve sonsuz engellenmiştir).

---

## 5. Depot ve Toplama Noktası Bağlantıları

### 5.1. Depot Kuralları
- Her geçerli depo grafında **tam olarak 1 adet** Depot bulunmalıdır.
- Depot bulunmaması: Bloklayıcı topoloji hatasıdır.
- Birden fazla Depot bulunması: Bloklayıcı topoloji hatasıdır.
- Depot'un erişime kapalı olması (`IsAccessible = false`): Bloklayıcı topoloji hatasıdır.

### 5.2. Toplama Noktası Çoklu Yaklaşım Bağlantıları
Toplama noktaları (`PickingLocation`) doğrudan graf düğümü değildir. Bir depolama rafı (`StorageRack`) üzerinde bulunurlar.

> [!TIP]
> **Kritik Tasarım Kararı:** Toplama noktası tek bir sabit koridor düğümüne kilitlenmez. Raf hücresinin 4 yönündeki tüm yürünebilir komşu koridor düğümleri `PickingLocationConnections[loc.Id]` içerisinde saklanır. Bu sayede Task 05'te Dijkstra ve 2-opt algoritmaları toplayıcının koridora geliş yönüne göre en uygun yaklaşım düğümünü dinamik olarak seçebilir.

---

## 6. Erişilebilirlik Analizi ve Topoloji Doğrulama (BFS)

Merkezi graf motoru, Depot düğümünden başlayarak BFS (Breadth-First Search) ile topolojiyi doğrular:

```mermaid
flowchart TD
    Start([Depot Düğümü]) --> BFS[Depot'tan BFS Arama Başlat]
    BFS --> Reachable[Erişilebilir Düğümleri İşaretle]
    Reachable --> UnreachableCheck{Erişilemeyen Koridor Düğümü Var mı?}
    UnreachableCheck -- Evet --> Warn[Uyarı Olarak Kaydet: Bağlantısız Koridor]
    UnreachableCheck -- Hayır --> LocCheck[Toplama Noktalarını İncele]
    Warn --> LocCheck
    LocCheck --> LocReach{Aktif Lokasyonun Depot'tan Erişilebilir Komşusu Var mı?}
    LocReach -- Evet --> Valid[Toplama Noktası Erişilebilir]
    LocReach -- Hayır --> Err[Bloklayıcı Hata: Aktif Lokasyona Ulaşılamıyor]
    Valid --> FinalCheck{Hata Sayısı == 0?}
    Err --> FinalCheck
    FinalCheck -- Evet --> Ok([IsValid = True: Rota Motoruna Hazır])
    FinalCheck -- Hayır --> Fail([IsValid = False: Kullanım Engellendi])
```

### Hata ve Uyarı Ayrımı:
- **Uyarı (Warning):** Kullanılmayan bağlantısız koridor adacıkları tespit edildiğinde uyarı üretilir; ancak graf geçerliliği bozulmaz.
- **Bloklayıcı Hata (Error):** Depot eksikliği, çoklu depot veya **aktif bir toplama noktasına koridorlar üzerinden ulaşılamaması** durumunda `IsValid = false` olur ve graf rota optimizasyonuna sunulmaz.

---

## 7. Graf İstatistikleri (`WarehouseGraphStatistics`)

Her graf modeli için aşağıdaki topolojik parametreler hesaplanır:
1. `TotalCellCount`: Toplam ızgara hücre sayısı ($RowCount \times ColumnCount$).
2. `WalkableNodeCount`: Yürünebilir düğüm sayısı.
3. `UndirectedEdgeCount`: Tekil yönsüz kenar sayısı.
4. `ReachableNodeCount` & `UnreachableNodeCount`: Depot'tan erişilebilir/erişilemeyen düğüm sayıları.
5. `ActivePickingLocationCount` & `ReachablePickingLocationCount`: Aktif ve erişilebilir toplama noktası sayıları.
6. `ConnectedComponentCount`: Ayrık bağlantılı bileşen sayısı (graf kopukluklarını gösterir).
7. `TotalEdgeLength`: Metre cinsinden tüm kenarların toplam uzunluğu.
8. `AverageDegree`: Düğümlerin ortalama bağlantı derecesi ($2 \times \text{EdgeCount} / \text{NodeCount}$). Sıfıra bölme korumalıdır.

---

## 8. WebUI ve Stitch Ekran Tasarımı

Otika Light Mode (`light light-sidebar theme-white`) standartlarında geliştirilen analiz ekranı [Views/WarehouseLayouts/Graph.cshtml](file:///C:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/BBG.RouteOpt.WebUI/Views/WarehouseLayouts/Graph.cshtml) üzerinden hizmet verir:

1. **Topoloji Durum Bildirimi:** Üst kısımda yeşil (Geçerli) veya kırmızı (Geçersiz) detaylı hata/uyarı listesi.
2. **KPI İstatistik Kartları:** Yürünebilir Düğüm, Yönsüz Kenar, Toplama Noktaları ve Bağlantılı Bileşen sayaçları.
3. **Etkileşimli Kontrol Butonları:**
   - `Kenarlar` aç/kapa
   - `Düğümler` aç/kapa
   - `Raf Bağlantıları` aç/kapa
   - `Kenar Boyları` (metre) aç/kapa
4. **2D Grid & SVG Overlay:**
   - Hücre renkleri (Depot yeşil, Raf mavi, Engel kırmızı, Koridor beyaz).
   - Kenarlar SVG çizgileri ile düğüm merkezlerini birleştirir.
   - Toplama noktalarından komşu koridorlara kesikli turuncu çizgilerle yaklaşım bağlantıları çizilir.
   - Fare ile hücre üzerine gelindiğinde anlık satır/sütun, düğüm ID ve toplama noktası bilgisi gösterilir.
5. **Toplama Noktaları Yaklaşım Tablosu:** Her lokasyonun bağlı olduğu koridor düğümlerini ve erişim durumunu listeler.
6. **Salt-Okunur Güvenlik:** Graf ekranı yalnızca analiz amaçlıdır; hücre düzenleme veya yerleşim kaydetme butonu barındırmaz.

---

## 9. MVC Endpoint Kataloğu

| HTTP | URL Rotası | Action | Yetki | Açıklama |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/WarehouseLayouts/Graph/{id}` | `Graph` | `warehouseLayouts.view` | Otika Light Mode görsel graf analiz sayfası. |
| `GET` | `/WarehouseLayouts/GraphData/{id}` | `GraphData` | `warehouseLayouts.view` | Graf düğüm, kenar, lokasyon ve hücre verilerini içeren JSON çıktısı. |
| `GET` | `/WarehouseLayouts/ValidateGraph/{id}` | `ValidateGraph` | `warehouseLayouts.view` | Yalnızca doğrulama sonucu (`IsValid`, `Errors`, `Warnings`) ve istatistikleri döner. |

---

## 10. Demo Depoların Doğrulama Sonuçları

Task 03 seeder altyapısı ile oluşturulan demo depoların topoloji ve graf sonuçları:

| Metrik | WH-001 (Merkez Depo) | WH-002 (Bölge Deposu) | WH-003 (Büyük Dağıtım) |
| :--- | :---: | :---: | :---: |
| **Izgara Boyutu** | 12 x 16 | 10 x 12 | 20 x 24 |
| **Toplam Hücre Sayısı** | **192** | **120** | **480** |
| **Fiziksel Boyutlar** | 24.0 m x 32.0 m | 20.0 m x 24.0 m | 40.0 m x 48.0 m |
| **Hücre Ölçüleri (E x B)** | 1.50 m x 2.67 m | 1.67 m x 2.40 m | 1.67 m x 2.40 m |
| **Yürünebilir Düğüm (Nodes)** | **114** | **71** | **275** |
| **Yönsüz Kenar (Edges)** | **128** | **78** | **332** |
| **Toplam Kenar Uzunluğu** | 255.00 m | 155.67 m | 662.61 m |
| **Ortalama Düğüm Derecesi** | 2.25 | 2.20 | 2.41 |
| **Depot Düğüm Kimliği** | `node_0_0` | `node_0_0` | `node_0_0` |
| **Erişilebilir Düğüm Oranı** | **%100** (114/114) | **%100** (71/71) | **%100** (275/275) |
| **Erişilemeyen Düğüm** | 0 | 0 | 0 |
| **Bağlantılı Bileşen Sayısı** | 1 (Tek Parça) | 1 (Tek Parça) | 1 (Tek Parça) |
| **Aktif Toplama Noktası** | 24 | 16 | 20 |
| **Erişilebilir Lokasyon Oranı** | **%100** (24/24) | **%100** (16/16) | **%100** (20/20) |
| **Erişilemeyen Aktif Lokasyon**| 0 | 0 | 0 |
| **Topoloji Geçerlilik (IsValid)** | ✅ **True (0 Hata, 0 Uyarı)** | ✅ **True (0 Hata, 0 Uyarı)** | ✅ **True (0 Hata, 0 Uyarı)** |

---

## 11. Task 05 (Dijkstra ve Mesafe Matrisi) İçin Hazır API'ler

Graf modeli, sonraki görevde geliştirilecek en kısa yol algoritmaları için hazır API metotları sunar:
- `graph.Nodes`: Düğüm kümesi ($V$).
- `graph.GetNeighbors(nodeId)`: Ağırlıklı komşuluk listesi ($\text{Adj}[u]$).
- `graph.DepotNodeId`: Algoritmaların başlangıç düğümü ($s$).
- `graph.GetPickingLocationNeighbors(locId)`: Sipariş kalemindeki ürünün toplanabileceği hedef koridor düğümleri kümesi ($T$).
- `graph.HasEdge(u, v)`: Doğrudan kenar varlığı sorgulama ($O(1)$ ortalama zaman).
