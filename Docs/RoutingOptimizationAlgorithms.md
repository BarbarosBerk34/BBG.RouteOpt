# RouteOpt — Rota Optimizasyon Algoritmaları: Baseline, Nearest Neighbor ve 2-opt

Bu doküman, RouteOpt yüksek lisans dönem uygulama projesinde **Task 06** kapsamında geliştirilen **Baseline (`InitialOrder`)**, **Nearest Neighbor (`NearestNeighbor`)** ve **Nearest Neighbor + 2-opt (`NearestNeighbor2Opt`)** rota optimizasyon algoritmalarının teorik/matematiksel temelini, çoklu raf yaklaşım düğümü modeline uyarlanmasını, gerçek C# (.NET 10) implementasyonunu, Gayrettepe Deposu (`WH-34-0002`) deneysel sonuçlarını ve danışman savunma hazırlığını sunmaktadır.

> [!NOTE]
> Tüm algoritmalar, Task 05 kapsamında doğrulanmış olan [WarehouseGraph](file:///c:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/BBG.RouteOpt.Application/Graph/WarehouseGraph.cs), [DistanceMatrix](file:///c:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/BBG.RouteOpt.Application/Routing/DistanceMatrix.cs) ve [DynamicProgrammingRouteEvaluator](file:///c:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/BBG.RouteOpt.Application/Routing/DynamicProgrammingRouteEvaluator.cs) altyapısı üzerinde aynı graf ve aynı mesafe matrisini paylaşarak çalışır.

---

## 1. Baseline (`InitialOrder`) Referans Yöntemi

### 1.1. Tanım ve Kapsam
Baseline yöntemi, sezgisel rota optimizasyon algoritmalarının (Nearest Neighbor ve 2-opt) sağladığı mesafe iyileştirmesini objektif olarak ölçmek için kullanılan **referans (karşılaştırma) rotasıdır**.

1. **Sıralama (`InitialSequence`):** Sipariş kalemleri (`OrderStopInput`), sipariş oluşturulurken atanmış olan `InitialSequence` artan sırasına göre sıralanır; eşit `InitialSequence` değerlerinde deterministik olarak `PickingLocationId` ve giriş sırası kullanılır.
2. **Tekilleştirme:** Aynı `PickingLocationId`'ye sahip birden fazla ürün kalemi ilk görülme sırası korunarak tek bir toplama durağına indirgenir.
3. **Sabit Sıra DP Değerlendirmesi:** Elde edilen sabit ziyaret sırası $\pi_{\text{base}} = \langle L_1, L_2, \dots, L_k \rangle$, Depot başlangıç ve bitiş koşullarıyla birlikte `IRoutePathEvaluator.EvaluateRoute(distanceMatrix, initialStops)` üzerinden değerlendirilerek optimum yaklaşım düğümleri ve gerçek yürüyüş yolu üretilir.

> [!IMPORTANT]
> **Akademik Ayrım:** Baseline yöntemi **ziyaret sırasını optimize etmez**. Yalnızca siparişin mevcut geliş sırası için mümkün olan en kısa ve fiziksel olarak sürekli koridor yürüyüşünü hesaplar.

---

## 2. Nearest Neighbor (En Yakın Komşu) Algoritması

### 2.1. Tarihçe, TSP İlişkisi ve Literatür Sınırı
Depo içi sipariş toplama rotalaması (Order Picking Routing Problem), başlangıç ve bitiş noktası Depot olan bir Gezgin Satıcı Problemi (TSP) varyantıdır (Ratliff & Rosenthal, 1983; De Koster vd., 2007). **Nearest Neighbor (NN)** algoritması, her adımda bulunulan konumdan henüz ziyaret edilmemiş en yakın noktaya ilerleyen klasik kurucu (constructive) **açgözlü (greedy)** sezgiseldir.

Rosenkrantz, Stearns ve Lewis (1977), üçgen eşitsizliğini sağlayan klasik simetrik metrik TSP örneklerinde Nearest Neighbor algoritmasının en kötü durum yaklaşım oranının $\frac{1}{2}(\lceil \log_2 n \rceil + 1)$ ile sınırlı olduğunu kanıtlamış ve algoritmanın **global optimum garantisi sunmadığını** göstermiştir.

> [!WARNING]
> **Klasik Literatür ile RouteOpt Modeli Ayrımı:** Rosenkrantz vd. (1977) tarafından kanıtlanan yaklaşım sınırı, her durağın tek bir düğümle temsil edildiği klasik metrik TSP içindir. RouteOpt'ta her toplama noktasının birden fazla yaklaşım düğümü ($A(L_i)$) bulunduğundan (Genelleştirilmiş TSP / GTSP yapısı), söz konusu klasik sınır RouteOpt'un çoklu yaklaşım düğümlü modeline doğrudan uygulanabilir bir teorik garanti olarak iddia edilmemektedir.

### 2.2. RouteOpt Çoklu Yaklaşım Düğümü Uyarlaması (Alternatif B)
RouteOpt'ta onaylanan **Alternatif B** uyarlaması iki aşamalı çalışır:

1. **Greedy Seçim Aşaması (Fiziksel Konum Takipli):**
   Başlangıç fiziksel düğümü $u_0 = s_{\text{depot}}$ ve ziyaret edilmemiş duraklar kümesi $U_1 = \{L_1, \dots, L_k\}$ olmak üzere, her $t = 1, \dots, k$ adımında:
   $$(L_t^*, u_t^*) = \arg\min_{L \in U_t,\ b \in A(L)} d(u_{t-1}^*, b)$$
   seçilir; $L_t^*$ ziyaret sırasına eklenir, $U_{t+1} = U_t \setminus \{L_t^*\}$ yapılır ve toplayıcının fiziksel konumu $u_t^* \leftarrow b^*$ olarak güncellenir. Aynı yaklaşım düğümünü paylaşan farklı raflar arasında $d(u, u) = 0$ geçişi doğal olarak desteklenir.
2. **Nihai DP Değerlendirme Aşaması:**
   Greedy seçim sonucunda elde edilen ziyaret sırası $\pi_{\text{NN}} = \langle L_1^*, \dots, L_k^* \rangle$, ortak `EvaluateRoute` (katmanlı DP) ile yeniden değerlendirilir. Greedy aşamada seçilen yaklaşım düğümleriyle nihai DP yaklaşım düğümleri farklı olabilir (Test `O22`: Greedy `[A1, B1]` seçerken nihai DP kapalı rota için optimum `[A2, B1]`'i seçmiştir).

### 2.3. Deterministik Eşitlik Kuralı
İki aday arasındaki mesafe farkı $\le 10^{-9}\text{ m}$ ise `Dictionary`/`HashSet` sırasına bağlı kalmadan sırasıyla: (1) ilk görülme sırası (`InitialSequence`), (2) `PickingLocationId` (`Guid.CompareTo`), (3) yaklaşım düğümü ID'si (`StringComparison.Ordinal`) karşılaştırılır.

### 2.4. Pseudocode ve Akış Diyagramı

```text
ALGORITHM NearestNeighborAlternativeB(Matrix D, CanonicalStops S[0..k-1])
1.  visited[0..k-1] ← FALSE ; order ← [] ; greedyApproaches ← []
2.  u_curr ← D.DepotNodeId
3.  FOR step ← 1 TO k DO
4.      bestDist ← +∞ ; bestIdx ← -1 ; bestNode ← NIL
5.      FOR idx ← 0 TO k - 1 DO
6.          IF visited[idx] THEN CONTINUE
7.          FOR EACH b ∈ D.GetApproachNodes(S[idx]) DO
8.              d ← D.GetDistance(u_curr, b)
9.              IF d < bestDist - ε OR (|d - bestDist| ≤ ε AND TieBreak(idx, S[idx], b)) THEN
10.                 bestDist ← d ; bestIdx ← idx ; bestNode ← b
11.     IF bestIdx < 0 THEN RETURN Infeasible
12.     visited[bestIdx] ← TRUE ; order.Add(S[bestIdx]) ; greedyApproaches.Add(bestNode)
13.     u_curr ← bestNode
14. RETURN EvaluateRoute(D, order)
```

```mermaid
flowchart TD
    Start(["Başla: Matrix D, Tekil Duraklar S[0..k-1]"]) --> Init["u_curr = Depot, visited = false"]
    Init --> Step{"step ≤ k?"}
    Step -- "Evet" --> Scan["Ziyaret edilmemiş tüm L ve b ∈ A(L) için<br/>(L*, b*) = argmin D(u_curr, b)"]
    Scan --> Found{"Erişilebilir aday<br/>bulundu mu?"}
    Found -- "Hayır" --> Infeas(["Infeasible Döndür"])
    Found -- "Evet" --> Update["visited[L*] = true, order.Add(L*)<br/>u_curr = b*"]
    Update --> Step
    Step -- "Hayır" --> FinalDP["EvaluateRoute(D, order) ile<br/>Nihai Sürekli DP Rotasını Üret"]
    FinalDP --> Done(["Sonucu Döndür"])
```

### 2.5. Adım Adım Sayısal Örnek (Test `O12`)
Depot $D$ ve 4 tekil durak $\{L_1, L_2, L_3, L_4\}$ için simetrik en kısa mesafeler: $d(D,L_1)=3, d(D,L_2)=5, d(D,L_3)=8, d(D,L_4)=4$; $d(L_1,L_2)=2, d(L_1,L_3)=5, d(L_1,L_4)=5$; $d(L_2,L_3)=3, d(L_2,L_4)=5$; $d(L_3,L_4)=2$.
- Adım 1 ($u=D$): $\min\{L_1(3), L_2(5), L_3(8), L_4(4)\} \Rightarrow L_1$ (maliyet `3`)
- Adım 2 ($u=L_1$): $\min\{L_2(2), L_3(5), L_4(5)\} \Rightarrow L_2$ (maliyet `2`, kümülatif `5`)
- Adım 3 ($u=L_2$): $\min\{L_3(3), L_4(5)\} \Rightarrow L_3$ (maliyet `3`, kümülatif `8`)
- Adım 4 ($u=L_3$): $\{L_4(2)\} \Rightarrow L_4$ (maliyet `2`, kümülatif `10`)
- Depot Dönüşü ($L_4 \to D$): `4` $\implies$ **Toplam = `14,0`** (`D -> L1 -> L2 -> L3 -> L4 -> D`).

### 2.6. Avantajlar ve Sınırlılıklar
- **Avantajlar:** Çok hızlı ($O(k^2 m)$), uygulaması yalın, deterministik ve pratik depo siparişlerinde çoğu kez başlangıç sırasına göre belirgin iyileşme sağlar.
- **Sınırlılıklar:** Kısa vadeli açgözlü kararlar nedeniyle son duraklarda uzak koridorlara geri dönme (greedy tuzağı) oluşabilir; **bazı siparişlerde NN sonucu Baseline'dan daha uzun olabilir** (Test `O19`: Baseline `12,0`, NN `14,0`, iyileştirme `-%16,67`).

---

## 3. 2-opt Yerel Arama Algoritması

### 3.1. Tarihçe, Yerel Arama ve Segment Ters Çevirme
G. A. Croes (1958), *Operations Research* dergisinde yayımladığı çalışmada, bir TSP turundaki iki kenarı çıkarıp aradaki alt diziyi ters çevirerek çaprazlaşmaları ortadan kaldıran **2-opt** yerel arama (local search) yöntemini tanımlamıştır.

Mevcut ziyaret sırası $\pi = \langle L_0, \dots, L_{k-1} \rangle$ için $0 \le i < j \le k-1$ indisleriyle tanımlanan segment ters çevirme operatörü:

$$\pi' = \text{Reverse}(\pi, i, j) = \langle L_0, \dots, L_{i-1},\ L_j, L_{j-1}, \dots, L_i,\ L_{j+1}, \dots, L_{k-1} \rangle$$

Depot başlangıç ve bitiş konumu dizi dışındadır ve hiçbir zaman yer değiştirmez.

### 3.2. Klasik 4-Kenar Delta Hesabının RouteOpt'ta Yetersizliği
Klasik tek-düğümlü TSP'de $(i, j)$ ters çevirmesinin maliyet farkı yalnızca 4 kenar üzerinden $O(1)$'de hesaplanır. Ancak RouteOpt'un çoklu yaklaşım düğümlü modelinde, $L_i \dots L_j$ alt dizisi ters çevrildiğinde toplayıcının koridorlara giriş-çıkış yönü değişir; bu değişiklik yalnızca $L_i$ ve $L_j$'nin değil, **segmentin içindeki ve dışındaki diğer durakların optimum DP yaklaşım düğümlerini de değiştirebilir**. Dolayısıyla klasik 4-kenar deltası gerçek maliyet değişimini garanti etmez; her aday $\pi'$ için Task 05'in `EvaluateCostOnly(distanceMatrix, candidateOrder)` metodu kullanılarak kesin DP maliyeti hesaplanır.

### 3.3. First Improvement vs. Best Improvement ve Seçim Gerekçesi
- **First Improvement:** İlk iyileştiren $(i, j)$ adayını hemen kabul eder; tarama sırasına duyarlıdır.
- **Best Improvement (Seçilen Yöntem):** Her taramada tüm $\binom{k}{2}$ adayı inceler; mevcut maliyetten en az `ImprovementEpsilon` (`1e-6 m`) daha iyi olan adaylar (`candCost < currentCost - ImprovementEpsilon`) arasından **gerçek minimum maliyetli** olanı seçer (eşitlikte en küçük $(i, j)$).
- **Akademik Dürüstlük Notu:** Best Improvement her durumda First Improvement'dan daha kısa nihai rota üreteceğini **garanti etmez** (farklı yerel optimum havzalarına düşebilirler); ancak %100 deterministik olması, adım adım açıklanabilirliği ve $k \le 25$ için milisaniye düzeyinde çalışması nedeniyle tercih edilmiştir.

### 3.4. Sonlandırma, Tolerans ve Optimumluk Kapsamı
- **Parametreler:** `ImprovementEpsilon = 1e-6 m`, `MaxIterations = 1000`.
- **Sonlandırma Nedenleri (`TwoOptTerminationReason`):** `NoImprovementFound` (tolerans dahilinde 2-opt komşuluğunda yerel optimuma ulaşıldı), `MaxIterationsReached` (iterasyon sınırına ulaşıldı — yerel optimum garantisi verilmez), `InsufficientStops` ($k < 2$), `InfeasibleInitialRoute`.
- **Zorunlu Garanti:** Başlangıç sırası NN sonucudur ve yalnızca maliyeti kesin olarak azaltan hareketler kabul edildiğinden `2-opt Maliyeti <= NN Maliyeti` daima sağlanır; ancak **global optimum garantisi yoktur**.

### 3.5. Pseudocode ve Akış Diyagramı

```text
ALGORITHM TwoOptBestImprovement(Matrix D, InitialOrder π[0..k-1], MaxIter, ε)
1.  IF k < 2 THEN RETURN EvaluateRoute(D, π) with InsufficientStops
2.  currentOrder ← π ; currentCost ← EvaluateCostOnly(D, currentOrder)
3.  accepted ← 0 ; scans ← 0 ; evaluated ← 0
4.  WHILE accepted < MaxIter DO
5.      scans ← scans + 1 ; threshold ← currentCost - ε
6.      bestCost ← +∞ ; bestI ← -1 ; bestJ ← -1
7.      FOR i ← 0 TO k - 2 DO
8.          FOR j ← i + 1 TO k - 1 DO
9.              cand ← ReverseSegment(currentOrder, i, j) ; evaluated ← evaluated + 1
10.             candCost ← EvaluateCostOnly(D, cand)
11.             IF candCost < threshold AND (bestI < 0 OR candCost < bestCost - 1e-12) THEN
12.                 bestCost ← candCost ; bestI ← i ; bestJ ← j
13.     IF bestI < 0 THEN BREAK (NoImprovementFound)
14.     ReverseInPlace(currentOrder, bestI, bestJ) ; currentCost ← bestCost ; accepted ← accepted + 1
15. RETURN EvaluateRoute(D, currentOrder)
```

```mermaid
flowchart TD
    Start(["Başla: Matrix D, Başlangıç Sırası π (NN)"]) --> CheckK{"k < 2?"}
    CheckK -- "Evet" --> Short(["EvaluateRoute + InsufficientStops"])
    CheckK -- "Hayır" --> Init["currentCost = EvaluateCostOnly(D, π)<br/>accepted = 0, scans = 0"]
    Init --> Iter{"accepted < MaxIter?"}
    Iter -- "Hayır" --> MaxStop["Term = MaxIterationsReached"]
    Iter -- "Evet" --> Scan["scans++ ; Tüm 0 ≤ i < j < k için<br/>ReverseSegment + EvaluateCostOnly"]
    Scan --> Best{"candCost < currentCost - ε<br/>sağlayan en iyi (i,j) var mı?"}
    Best -- "Hayır" --> LocalOpt["Term = NoImprovementFound"]
    Best -- "Evet" --> Apply["ReverseInPlace(i, j)<br/>currentCost = bestCost, accepted++"]
    Apply --> Iter
    LocalOpt --> Final["EvaluateRoute(D, currentOrder)"]
    MaxStop --> Final
    Final --> Done(["Nihai Sürekli Rotayı Döndür"])
```

### 3.6. Adım Adım Sayısal Örnekler (Test `O13` ve `O16`)
1. **Elle Belirlenmiş Çaprazlı Başlangıç Sırası (`O13`):** Bölüm 2.5'teki 4 duraklı metrik grafta elle belirlenmiş $\pi_0 = \langle L_1, L_3, L_2, L_4 \rangle$ sırasının Dijkstra en kısa yol maliyeti $3 + 5 + 3 + 5 + 4 = \mathbf{20{,}0}$'dir *(not: taslak çalışmada $(L_1, L_3)=6$ ve $(L_2, L_4)=6$ doğrudan kenarları üzerinden $22 \to 14$ gösterilmişse de, yönsüz grafta üçgen eşitsizliği gereği $L_1 \to L_2 \to L_3 = 5 < 6$ ve $L_2 \to L_3 \to L_4 = 5 < 6$ olduğundan gerçek Dijkstra metrik maliyeti $20{,}0$'dir)*. 2-opt $(i=1, j=2)$ segmentini ters çevirerek $\langle L_1, L_2, L_3, L_4 \rangle$ sırasına geçer ve maliyeti 1 iterasyonda **`20,0 -> 14,0`** (`%30,00` iyileştirme) düzeyine indirir. *(Not: Bu örnek elle verilen başlangıç sırası üzerindendir.)*
2. **Gerçek NN Başlangıçlı İyileştirme (`O13` / `O16` — 5 Duraklı Tuzak Grafı):** Koordinatları $D(0,0), A(1,0), B(1,3), C(0,3), E(-2,0), F(-2,3)$ olan metrik grafta NN açgözlü tuzağa düşerek `14,0` maliyetli bir tur üretir; 2-opt ilk iterasyonda $(i=1, j=4)$ ters çevirmesiyle turu **`14,0 -> 12,0`** değerine (Brute-Force global optimumuna) indirir.

---

## 4. Gerçek C# İmplementasyonunun Açıklaması

Tüm Task 06 kodu EF Core bağımsız, tamamen durumsuz (`Singleton`) olarak `BBG.RouteOpt.Application/Routing/` altında konumlandırılmıştır:

- [RouteOptimizationModels.cs](file:///c:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/BBG.RouteOpt.Application/Routing/RouteOptimizationModels.cs): `OrderStopInput`, `RouteOptimizationRequest`, `TwoOptOptions` (parametre doğrulamalı), `TwoOptTerminationReason`, `RouteOptimizationResult` ve `OrderOptimizationComparisonResult`.
- [IRouteOptimizationService.cs](file:///c:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/BBG.RouteOpt.Application/Routing/IRouteOptimizationService.cs): `EvaluateBaseline`, `RunNearestNeighbor`, `RunTwoOpt`, `CompareAll` sözleşmeleri.
- [RouteOptimizationService.cs](file:///c:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/BBG.RouteOpt.Application/Routing/RouteOptimizationService.cs):
  - `ExtractCanonicalUniqueStops` (satır 352-373): `InitialSequence` + `PickingLocationId` + giriş sırasıyla deterministik tekilleştirme.
  - `EvaluateBaseline` (satır 27-82): Mevcut sırayı değiştirmeden `EvaluateRoute` çağırır.
  - `RunNearestNeighbor` (satır 84-187): Alternatif B greedy seçimi, 3 seviyeli deterministik tie-break (`IsBetterNearestNeighborCandidate`, satır 387-412) ve nihai `EvaluateRoute`.
  - `RunTwoOpt` (satır 189-330): `TwoOptOptions.Validate()`, Best Improvement taraması (`qualificationThreshold = currentCost - options.ImprovementEpsilon`, gerçek minimum seçimi `CandidateTieEpsilon = 1e-12`), `AcceptedImprovementCount` / `CompletedScanCount` / `EvaluatedCandidateCount` ayrımı ve tek seferlik nihai `EvaluateRoute`.
  - `CompareAll` (satır 332-406): `DistanceMatrix`'i çalışma başına **yalnızca 1 kez** oluşturur (`O24`), üç algoritmayı aynı matris üzerinde koşar ve geçerli sonuçlar arasından en iyisini deterministik seçer.
- [DependencyInjection.cs](file:///c:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/BBG.RouteOpt.Application/DependencyInjection.cs#L19): `services.AddSingleton<IRouteOptimizationService, RouteOptimizationService>();`.

---

## 5. Algoritmik Karmaşıklık Analizi

Değişken tanımları:
- $V$: Graf düğüm sayısı, $E$: Graf kenar sayısı, $K$: Mesafe matrisi kilit düğüm sayısı.
- $k$: Tekil toplama noktası (durak) sayısı, $m$: Durak başına maksimum yaklaşım adayı sayısı (ızgara topolojisinde $m \le 4$ sabittir).
- $T$: 2-opt tam aday taraması sayısı (`CompletedScanCount`).
- $L_{\text{walk}}$: Nihai birleştirilmiş gerçek yürüyüş yolundaki toplam graf kenarı adımı sayısı (`WalkedSteps.Count`).

| Bileşen | Genel Zaman Karmaşıklığı | $m \le 4$ Sabitken | Bellek Karmaşıklığı |
| :--- | :---: | :---: | :---: |
| **Ortak Mesafe Matrisi Hazırlığı (1 kez)** | $O(K (V + E) \log V)$ | $O(K (V + E) \log V)$ | $O(K^2 + K \cdot V)$ |
| **Baseline DP Değerlendirme** | $O(k \cdot m^2)$ | $O(k)$ | $O(k \cdot m) = O(k)$ |
| **Nearest Neighbor Seçim Aşaması** | $O(k^2 \cdot m)$ | $O(k^2)$ | $O(k)$ |
| **2-opt Aday Arama (Best Improvement + DP)** | $O(T \cdot k^3 \cdot m^2)$ | $O(T \cdot k^3)$ | $O(k)$ |
| **Nihai Yürüyüş Yolu Reconstruction & Çıktı** | $O(L_{\text{walk}})$ | $O(L_{\text{walk}})$ | $O(L_{\text{walk}})$ |

---

## 6. Gayrettepe Deposu (`WH-34-0002`) Deneysel Sonuçlar ve Performans Ölçümleri

### 6.1. S01–S06 Karşılaştırma Tablosu (18 Algoritmik Rota)

| Senaryo | Durak | Baseline (m) | NN (m) | NN + 2-opt (m) | NN İyileştirme (%) | 2-opt İyileştirme (%) | NN'ye Göre Ek İyileştirme (%) | 2-opt İter / Tarama / Aday |
| :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: |
| **S01** (`SIP-2026-0001`) | 1 | `37,1436` | `37,1436` | `37,1436` | `0,00%` | `0,00%` | `0,00%` | `0 / 0 / 0` (`InsufficientStops`) |
| **S02** (`SIP-2026-0002`) | 1 | `47,1438` | `47,1438` | `47,1438` | `0,00%` | `0,00%` | `0,00%` | `0 / 0 / 0` (`InsufficientStops`) |
| **S03** (`SIP-2026-0003`) | 3 | `82,8588` | `82,8588` | `82,8588` | `0,00%` | `0,00%` | `0,00%` | `0 / 1 / 3` (`NoImprovementFound`) |
| **S04** (`SIP-2026-0004`) | 5 | `90,0018` | `85,7160` | **`80,0016`** | `+4,76%` | **`+11,11%`** | `+6,67%` | `1 / 2 / 20` (`NoImprovementFound`) |
| **S05** (`SIP-2026-0007`) | 10 | `122,8596` | `104,2878` | **`95,7162`** | `+15,12%` | **`+22,09%`** | `+8,22%` | `2 / 3 / 135` (`NoImprovementFound`) |
| **S06** (`SIP-2026-0008`) | 17 | `178,5750` | `144,2886` | **`102,8592`** | `+19,20%` | **`+42,40%`** | **`+28,71%`** | `4 / 5 / 680` (`NoImprovementFound`) |

- **Global Optimum vs. Yerel Optimum Ayrımı:**
  - **`S01–S04` (Doğrulanmış Global Optimum, $k \le 5$):** Bağımsız brute-force permütasyon taramasıyla (`S04` için $5! = 120$ permütasyon) `S01` (`37,1436 m`), `S02` (`47,1438 m`), `S03` (`82,8588 m`) ve `S04` (`80,0016 m`) senaryolarında **NN + 2-opt'un global optimuma birebir ulaştığı** doğrulanmıştır.
  - **`S05–S06` (2-opt Komşuluğunda Yerel Optimum, $k = 10, 17$):** Permütasyon uzayı üstel ($10! = 3{,}6\times 10^6$, $17! \approx 3{,}55\times 10^{14}$) olduğundan `S05` (`95,7162 m`) ve `S06` (`102,8592 m`) sonuçları tolerans dahilinde **2-opt yerel optimumudur**; global optimum iddiası taşınmaz.
- **6 Siparişin Toplam (Ağırlıklı) Mesafe Karşılaştırması (`S01–S06`):**
  - **Toplam Baseline Mesafesi:** $37{,}1436 + 47{,}1438 + 82{,}8588 + 90{,}0018 + 122{,}8596 + 178{,}5750 = \mathbf{558{,}5826\text{ m}}$
  - **Toplam NN + 2-opt Mesafesi:** $37{,}1436 + 47{,}1438 + 82{,}8588 + 80{,}0016 + 95{,}7162 + 102{,}8592 = \mathbf{445{,}7232\text{ m}}$
  - **Toplam Mesafe Tasarrufu:** $\mathbf{112{,}8594\text{ m}}$
  - **Toplam Ağırlıklı İyileştirme:** $\dfrac{112{,}8594}{558{,}5826} \times 100 \approx \mathbf{\%20{,}20}$ *(Bu değer 6 siparişin toplam yürüyüş mesafeleri üzerinden hesaplanan ağırlıklı iyileştirmedir; sipariş başına iyileştirme yüzdelerinin aritmetik ortalaması olan `%12,60` ile karıştırılmamalıdır.)*
- **Negatif İyileştirme Örneği (Sentetik `O19`):** 5 duraklı tuzak grafta Baseline `12,0`, NN `14,0` (`-%16,67` — gizlenmeden raporlanır), NN + 2-opt `12,0` (`%0,00`, NN'ye göre `+%14,29`).

### 6.2. Release Performans Ölçümleri (`S06` — 17 Durak, `30 × 30` Matris)

**Ortam & Metodoloji:** Windows 10.0.26300 (`X64`), 22 mantıksal çekirdek, `.NET 10.0.15`, `RELEASE`, `Stopwatch`, **20 ısınma + 200 ölçüm tekrarı**. Soğuk EF Core veritabanı okuma süresi ayrı ölçülmüştür: **`1418,351 ms`**.

| Ölçüm Kalemi (Saf Bellek İçi Algoritma) | Min (ms) | Medyan (ms) | Maks (ms) |
| :--- | :---: | :---: | :---: |
| 1. Graf Hazırlama (`WH-34-0002`, 140N / 208E) | `0,1960` | `0,2480` | `7,9824` |
| 2. `S06` Mesafe Matrisi (`30 × 30`, 30 Dijkstra) | `1,1948` | `1,6756` | `12,2235` |
| 3. Baseline Değerlendirme (`EvaluateRoute`) | `0,0609` | `0,0980` | `0,6365` |
| 4a. NN Greedy Seçim Aşaması | `0,0325` | `0,0450` | `0,0770` |
| 4b. NN Nihai DP Değerlendirme (`EvaluateRoute`) | `0,0456` | `0,0639` | `0,1355` |
| 4c. NN Toplam (Seçim + Nihai DP) | `0,0865` | `0,1214` | `0,4406` |
| 5a. 2-opt Aday Taraması (NN sırası üzerinden, 680 aday) | `2,5605` | `3,6008` | `9,4906` |
| 5b. 2-opt Nihai DP Rota Oluşturma (`EvaluateRoute`) | `0,0190` | `0,0357` | `0,3089` |
| 5c. 2-opt Ek İyileştirme Toplamı (NN hariç) | `2,5885` | `3,6483` | `9,6127` |
| 5d. Bağımsız NN + 2-opt Toplamı (NN dahil) | `2,6042` | `3,3598` | `6,7959` |
| 6. Toplam `CompareAll` (Matris + Baseline + NN + 2-opt) | `4,0020` | `5,0693` | `10,0710` |

> [!NOTE]
> **Ölçüm Metodolojisi Notu (Medyanların Doğrudan Toplanamaması):** Tablodaki her satır bağımsız 200 tekrarlı `Stopwatch` örneklemesidir. Bağımsız dağılımların medyanları matematiksel olarak toplanabilir değildir ($\text{median}(X + Y) \neq \text{median}(X) + \text{median}(Y)$); ayrıca işletim sistemi zamanlayıcısı, CPU frekans ölçeklemesi ve GC dalgalanmaları nedeniyle bağımsız `NN + 2-opt` medyanı (`3,3598 ms`), ayrı örneklenen ek `2-opt` medyanından (`3,6483 ms`) küçük çıkabilmektedir. Bu nedenle her kalem kendi Min/Medyan/Maks aralığıyla birlikte değerlendirilmelidir.

### 6.3. Task 07 İçin `OptimizationRun` Snapshot Gereksinimleri (Teknik Not)
Task 07'de veritabanı kalıcılığı eklenirken değişken `OrderLineId` değerlerine bağımlı olunmamalı; `OptimizationRun.InputSnapshotJson` içerisinde `OrderId`, `OrderNumber`, `OrderRowVersion`, `WarehouseId` + ızgara/boyut/Depot bilgisi, ürün bazında `ProductId`/`Sku`/`Quantity`/`PickingLocationId`/`InitialSequence` ve `ParametersJson` (`ImprovementEpsilon`, `MaxIterations`, strateji) dondurulmalıdır. Geçmiş rotaların sonradan değişen depo yerleşiminden etkilenmemesi için çalıştırma anındaki hücre boyutları (`CellWidth`, `CellHeight`) ve `WalkedNodeIds` koordinatları sonuç JSON'ında saklanmalıdır.

---

## 7. Akademik Kaynakça (Doğrulanmış)

- **Croes, G. A. (1958).** A method for solving traveling-salesman problems. *Operations Research*, 6(6), 791–812. https://doi.org/10.1287/opre.6.6.791
- **De Koster, R., Le-Duc, T., & Roodbergen, K. J. (2007).** Design and control of warehouse order picking: A literature review. *European Journal of Operational Research*, 182(2), 481–501. https://doi.org/10.1016/j.ejor.2006.07.009
- **Ratliff, H. D., & Rosenthal, A. S. (1983).** Order-picking in a rectangular warehouse: A solvable case of the traveling salesman problem. *Operations Research*, 31(3), 507–521. https://doi.org/10.1287/opre.31.3.507
- **Rosenkrantz, D. J., Stearns, R. E., & Lewis, P. M., II (1977).** An analysis of several heuristics for the traveling salesman problem. *SIAM Journal on Computing*, 6(3), 563–581. https://doi.org/10.1137/0206041

---

## 8. Danışman Savunması İçin Soru ve Cevaplar (15 Soru)

1. **Neden NN ve 2-opt seçildi?**
   Depo sipariş toplama problemi genel durumda NP-zor bir TSP varyantıdır. NN saniyenin binde biri sürede (`0,12 ms`) iyi bir başlangıç rotası üretir; 2-opt ise çaprazlaşmaları gidererek `S06`'da toplam `%42,40` mesafe azaltımı sağlar ve toplam `CompareAll` süresi yalnızca `5,07 ms`'dir.
2. **Neden Dijkstra tek başına yeterli değil?**
   Dijkstra yalnızca iki düğüm arasındaki en kısa yürünebilir yolu bulur; $k$ farklı rafın hangi sırayla ziyaret edileceği (kombinatoryal sıralama) problemini çözmez.
3. **NN hangi problemi çözüyor?**
   Mesafe matrisi üzerinde mevcut fiziksel konumdan en yakın ziyaret edilmemiş rafı seçerek toplama noktalarının sezgisel ziyaret sırasını oluşturur.
4. **DP hangi problemi çözüyor?**
   Verilen **sabit** bir ziyaret sırası için, her rafın birden fazla yaklaşım düğümü arasından fiziksel olarak %100 sürekli ve en kısa yaklaşım kombinasyonunu kesin olarak bulur.
5. **NN neden global optimumu garanti etmiyor?**
   Her adımda yalnızca yerel olarak en yakın durağa baktığı için ileride uzak koridorlara geri dönmeye (greedy tuzağına) yol açabilir (Rosenkrantz vd., 1977).
6. **2-opt neden kullanılıyor?**
   NN'nin ürettiği rotadaki ters yönlü çaprazlaşmaları segment ters çevirme ile gidererek yerel optimuma yakınsamak için kullanılır (`S06`'da NN üzerine ek `%28,71` iyileştirme).
7. **Best Improvement neden tercih edildi?**
   Her iterasyonda tüm $\binom{k}{2}$ komşuyu inceleyip en büyük iyileşmeyi seçerek %100 deterministik, tekrarlanabilir ve akademik olarak net savunulabilir bir yerel arama sunar ($k = 17$ için yalnızca `3,6 ms`).
8. **2-opt neden her zaman Baseline'dan daha iyi sonuç vermiyor?**
   2-opt başlangıç rotası olarak NN'yi alır ve yalnızca NN'den daha kötü olmamayı (`2-opt <= NN`) garanti eder; NN kötü bir yerel optimum havzasına düşerse ve Baseline tesadüfen global optimuma çok yakınsa 2-opt Baseline'ı geçemeyebilir.
9. **Çoklu raf yaklaşım düğümleri nasıl ele alınıyor?**
   NN adım adım mevcut fiziksel yaklaşım düğümü $u$ üzerinden seçim yapar (Alternatif B); hem NN hem 2-opt aday/nihai değerlendirmelerinde katmanlı DP (`EvaluateCostOnly` / `EvaluateRoute`) tüm yaklaşım adaylarını birlikte optimize eder.
10. **Fiziksel rota sürekliliği nasıl korunuyor?**
    Her algoritmanın nihai rotası Task 05'in `DynamicProgrammingRouteEvaluator.EvaluateRoute` metodundan geçer; her durak tek bir yaklaşım düğümünden girilip aynı düğümden çıkılır (`O10`, `O17` ile 18/18 rotada doğrulandı).
11. **Klasik 2-opt delta hesabı neden kullanılmadı?**
    Çoklu yaklaşım düğümlü modelde bir segmentin ters çevrilmesi rotanın başka bölümlerindeki optimum DP yaklaşım düğümlerini değiştirebildiğinden 4-kenar deltası gerçek maliyeti garanti etmez.
12. **Algoritmalar nasıl doğrulandı?**
    25 senaryoluk izole doğrulama seti (`O01–O25`), küçük örneklerde ve `S01–S04`'te brute-force global optimum karşılaştırması, bağımsız 2-opt komşuluk taraması (`O23`), 32 paralel thread-safety testi (`O25`) ve Gayrettepe `S01–S06` 18 rota doğrulaması ile test edildi (`25/25 PASS`).
13. **Performans nasıl ölçüldü?**
    `RELEASE` konfigürasyonunda `Stopwatch` ile 20 ısınma + 200 ölçüm tekrarı üzerinden soğuk DB okuma, graf, matris, Baseline, NN ve 2-opt süreleri ayrı ayrı Min/Medyan/Maks olarak ölçüldü.
14. **Akademik katkı nedir?**
    Gerçekçi ızgara depo topolojisi ve çoklu raf yaklaşım sürekliliği (Dijkstra + Katmanlı DP) üzerinde Baseline, NN ve 2-opt'u aynı metrik zeminde kıyaslayan, deterministik ve tekrarlanabilir bir karar destek mimarisi sunmasıdır.
15. **Çalışmanın sınırlılıkları nelerdir?**
    Tek toplayıcı, kapasite/ağırlık/hacim kısıtsız, statik koridor topolojisi ve yerel optimum (global optimum garantisiz) sezgisel arama varsayımları geçerlidir.
