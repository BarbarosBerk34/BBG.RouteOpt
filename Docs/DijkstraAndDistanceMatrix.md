# RouteOpt — Dijkstra En Kısa Yol Algoritması, Mesafe Matrisi ve Katmanlı Dynamic Programming Rota Değerlendiricisi

Bu doküman, RouteOpt yüksek lisans dönem uygulama projesinde **Task 05** kapsamında gerçekleştirilen **Dijkstra en kısa yol algoritması**, **yaklaşım düğümü seviyesinde mesafe matrisi** ve **katmanlı Dynamic Programming (DP) sürekli rota değerlendiricisi** bileşenlerinin hem akademik/matematiksel temelini hem de gerçek C# (.NET 10) uygulama mimarisini ve doğrulama sonuçlarını sunmaktadır.

> [!NOTE]
> Bu dokümanda mevcut sistemde tamamlanmış bileşenler (Task 04 graf altyapısı ve Task 05 Dijkstra, Mesafe Matrisi, DP Rota Değerlendiricisi) ile Task 06 kapsamında planlanan rota optimizasyon algoritmaları (Baseline, Nearest Neighbor, 2-opt) açıkça ayrıştırılmıştır.

---

## 1. Dijkstra Algoritmasının Akademik Açıklaması

### 1.1. Tarihçe ve Literatürdeki Yeri

En kısa yol problemi (Shortest Path Problem), çizge kuramının ve yöneylem araştırmasının temel optimizasyon problemlerinden biridir. Hollandalı bilgisayar bilimci **Edsger W. Dijkstra**, 1959 yılında *Numerische Mathematik* dergisinde yayımladığı *"A Note on Two Problems in Connexion with Graphs"* başlıklı üç sayfalık çalışmasında iki klasik problemi çözmüştür: minimum kapsayan ağaç (Problem 1) ve ağırlıklı bir çizgede iki düğüm arasındaki en kısa yolun bulunması (Problem 2) (Dijkstra, 1959).

Dijkstra algoritması, negatif olmayan kenar ağırlıklarına sahip çizgelerde tek bir kaynak düğümden tüm diğer düğümlere olan en kısa yolları kesin (exact) olarak bulan, **açgözlü (greedy)** algoritma paradigmasının en temel örneklerinden biridir (Cormen vd., 2022).

### 1.2. Matematiksel Problem Tanımı

RouteOpt depo koridor topolojisi, ağırlıklı ve yönsüz bir çizge olarak modellenir:

$$G = (V, E, w)$$

- $V$: Yürünebilir depo hücrelerine (`Walkway` ve `Depot`) karşılık gelen düğümler kümesi.
- $E \subseteq \{\{u, v\} \mid u, v \in V,\ u \neq v\}$: Dört ortogonal komşuluktan oluşan yönsüz kenarlar kümesi.
- $w : E \to \mathbb{R}_{>0}$: Her kenara fiziksel mesafe atayan pozitif ağırlık fonksiyonu (mevcut depo modelinde metre cinsinden yatay kenarlar için `CellWidth`, dikey kenarlar için `CellHeight`).

Başlangıç düğümü $s \in V$ ile hedef düğüm $t \in V$ arasındaki $P = \langle v_0, v_1, \dots, v_k \rangle$ yolunun ($v_0 = s$, $v_k = t$, $\forall i \in \{0,\dots,k-1\},\ \{v_i, v_{i+1}\} \in E$) toplam maliyeti:

$$C(P) = \sum_{i=0}^{k-1} w(v_i, v_{i+1})$$

**En Kısa Yol Optimizasyon Problemi:**

$$d(s, t) = \min_{P : s \rightarrow t} C(P)$$

Eğer $s$'den $t$'ye hiçbir yol yoksa $d(s, t) = +\infty$ olarak tanımlanır.

**Başlangıç Koşulları:**

$$d(s) = 0, \qquad d(v) = +\infty \quad (\forall v \in V \setminus \{s\}), \qquad \text{previous}(v) = \text{NIL} \quad (\forall v \in V)$$

**Gevşetme (Edge Relaxation) Koşulu ve Güncelleme:**
Kesinleştirilen $u$ düğümünün her $(u, v) \in E$ komşusu için:

$$d(u) + w(u, v) < d(v)$$

koşulu sağlandığında:

$$d(v) \leftarrow d(u) + w(u, v)$$

$$\text{previous}(v) \leftarrow u$$

### 1.3. Çalışma Prensibi, Doğruluk Gerekçesi ve PriorityQueue Kullanımı

1. **Başlatma:** Kaynak düğüm $d(s) = 0$ ile öncelik kuyruğuna (`PriorityQueue`) eklenir.
2. **Greedy Düğüm Seçimi:** Kuyruktan geçici mesafesi en küçük olan $(u, \text{dist}_u)$ düğümü çekilir.
3. **Stale Entry Kontrolü:** .NET'in yerleşik `PriorityQueue<TElement, TPriority>` sınıfı doğrudan `DecreaseKey` işlemi sunmadığından (Microsoft Learn, 2025), her gevşetmede düğüm yeni mesafesiyle kuyruğa tekrar eklenir. Kuyruktan çekilen bir kaydın önceliği $\text{dist}_u > d(u) + \varepsilon$ ise bu kayıt eski (stale) kabul edilip atlanır.
4. **Gevşetme ve Önceki Düğüm Saklama:** $u$'nun tüm komşuları taranır; daha kısa mesafe bulunduğunda $d(v)$ ve $\text{previous}(v) = u$ güncellenir. Eşit maliyetli alternatiflerde leksikografik (`StringComparison.Ordinal`) kural ile deterministik davranış sağlanır.
5. **Yol Yeniden Oluşturma (Path Reconstruction):** Hedef düğüm $t$'den başlayarak $\text{previous}$ işaretçileri $s$'ye kadar geriye izlenir ve elde edilen liste ters çevrilir.

**Doğruluk Gerekçesi (Negatif Olmayan Kenar Ağırlığı Koşulu):**
Tüm kenar ağırlıkları $w(e) \ge 0$ olduğundan, henüz kesinleşmemiş düğümler arasında minimum $d(u)$ değerine sahip $u$ düğümüne başka bir kesinleşmemiş $x$ düğümü üzerinden dolanarak daha kısa ulaşmak olanaksızdır; çünkü $d(x) \ge d(u)$ ve $x$'ten $u$'ya giden alt yolun ağırlığı $\ge 0$ olduğundan $d(x) + C(x \rightsquigarrow u) \ge d(u)$ eşitsizliği daima korunur (Cormen vd., 2022). Negatif kenar ağırlığı bu monotonluğu bozar ve algoritmanın doğruluk garantisini geçersiz kılar.

### 1.4. Zaman ve Bellek Karmaşıklığı

| Yaklaşım | Extract-Min | Güncelleme / Enqueue | Toplam Zaman | Bellek |
| :--- | :---: | :---: | :---: | :---: |
| Basit Dizi Tabanlı | $O(V)$ | $O(1)$ | $O(V^2)$ | $O(V)$ |
| Komşuluk Listesi + Binary Heap (`DecreaseKey`) | $O(\log V)$ | $O(\log V)$ | $O((V + E)\log V)$ | $O(V + E)$ |
| RouteOpt (`.NET PriorityQueue`, Lazy Deletion) | $O(\log E)$ | $O(\log E)$ | $O((V + E)\log E) \equiv O((V + E)\log V)$ | $O(V + E)$ |

**Lazy Deletion Etkisi:** `DecreaseKey` yerine her başarılı gevşetmede tekrar `Enqueue` yapılması durumunda kuyrukta en kötü durumda $O(E)$ kayıt birikebilir. Basit çizgelerde $|E| \le |V|^2$ olduğundan $\log |E| \le 2\log |V| = O(\log V)$ asimptotik sınırı korunur; kuyruk bellek karmaşıklığı $O(V)$ yerine $O(V + E)$ olur.

### 1.5. Pseudocode

```text
ALGORITHM DijkstraSingleSource(G = (V, E, w), s)
1.  IF s ∉ V THEN THROW ArgumentException
2.  FOR EACH v ∈ V DO: d[v] ← +∞; previous[v] ← NIL
3.  d[s] ← 0
4.  PQ ← yeni MinPriorityQueue<(double Distance, string NodeId)>()
5.  PQ.Enqueue(s, (0, s))
6.  WHILE PQ boş değil DO
7.      (u, (dist_u, _)) ← PQ.Dequeue()
8.      IF dist_u > d[u] + ε THEN CONTINUE          // Stale entry atla
9.      FOR EACH (v, weight) ∈ G.GetNeighbors(u) DO
10.         IF weight < 0 OR IsNaN(weight) OR IsInfinity(weight) THEN THROW InvalidOperationException
11.         alt ← d[u] + weight
12.         IF alt < d[v] - ε OR (|alt - d[v]| ≤ ε AND CompareOrdinal(u, previous[v]) < 0) THEN
13.             d[v] ← alt
14.             previous[v] ← u
15.             PQ.Enqueue(v, (alt, v))
16. RETURN (d, previous)

ALGORITHM ReconstructPath(s, t, d, previous, G)
1.  IF t ∉ V THEN THROW ArgumentException
2.  IF d[t] = +∞ THEN RETURN Unreachable(s, t)
3.  path ← [] ; curr ← t
4.  WHILE curr ≠ NIL DO
5.      path.Add(curr)
6.      IF curr = s THEN BREAK
7.      curr ← previous[curr]
8.  path.Reverse()
9.  steps ← ardışık (path[i], path[i+1]) kenar ağırlıkları
10. RETURN (IsReachable = TRUE, TotalDistance = Round(Sum(steps), 4), path, steps)
```

### 1.6. Akış Diyagramı (Mermaid)

```mermaid
flowchart TD
    Start(["Başla: G, s"]) --> Valid{"s ∈ V mi?"}
    Valid -- "Hayır" --> ErrS["ArgumentException"]
    Valid -- "Evet" --> Init["d[s]=0, diğerleri=+∞<br/>PQ.Enqueue(s, 0)"]
    Init --> Empty{"PQ boş mu?"}
    Empty -- "Evet" --> Return(["En Kısa Yol Ağacını (d, previous) Döndür"])
    Empty -- "Hayır" --> Pop["(u, dist_u) ← PQ.Dequeue()"]
    Pop --> Stale{"dist_u > d[u] + ε?"}
    Stale -- "Evet" --> Empty
    Stale -- "Hayır" --> LoopNb["u'nun her komşusu (v, w) için"]
    LoopNb --> Neg{"w < 0 veya geçersiz mi?"}
    Neg -- "Evet" --> ErrW["InvalidOperationException"]
    Neg -- "Hayır" --> Relax{"d[u] + w < d[v]?"}
    Relax -- "Evet" --> Upd["d[v]=d[u]+w, previous[v]=u<br/>PQ.Enqueue(v, d[v])"]
    Relax -- "Hayır" --> NextNb{"Başka komşu var mı?"}
    Upd --> NextNb
    NextNb -- "Evet" --> LoopNb
    NextNb -- "Hayır" --> Empty
```

---

## 2. Dijkstra Sayısal Örneği (Temsili Graf ve Gerçek Kod Doğrulaması)

> [!NOTE]
> Bu örnek, algoritmanın gevşetme ve bayat kuyruk kaydı mekanizmasını göstermek için oluşturulmuş **temsili 6 düğümlü bir graftır**; Gayrettepe Deposu verisiyle karıştırılmamalıdır.

**Temsili Graf:** $V = \{S, A, B, C, D, T\}$, yönsüz kenarlar: $(S,A)=4,\ (S,B)=2,\ (B,A)=1,\ (B,C)=5,\ (B,D)=8,\ (A,C)=3,\ (A,D)=6,\ (C,D)=2,\ (C,T)=6,\ (D,T)=2$.

| İterasyon | Seçilen Düğüm | Kesinleşenler | Geçici Mesafeler $(S,A,B,C,D,T)$ | Önceki Düğümler ($\pi$) | Relaxation & PriorityQueue Davranışı |
| :---: | :---: | :--- | :--- | :--- | :--- |
| **0** | — | $\emptyset$ | $(0,\infty,\infty,\infty,\infty,\infty)$ | — | `Enqueue(S, 0)` |
| **1** | `S (0)` | $\{S\}$ | $(0, 4, 2, \infty, \infty, \infty)$ | $\pi[A]=S,\ \pi[B]=S$ | $A:\infty\to 4$, $B:\infty\to 2$; `Enqueue(A,4), (B,2)` |
| **2** | `B (2)` | $\{S, B\}$ | $(0, 3, 2, 7, 10, \infty)$ | $\pi[A]=B,\ \pi[C]=B,\ \pi[D]=B$ | $A:4\to 3$ (`(A,4)` stale), $C:\infty\to 7$, $D:\infty\to 10$ |
| **3** | `A (3)` | $\{S, B, A\}$ | $(0, 3, 2, 6, 9, \infty)$ | $\pi[C]=A,\ \pi[D]=A$ | $C:7\to 6$ (`(C,7)` stale), $D:10\to 9$ (`(D,10)` stale) |
| *Atlanan* | `A (4)` | $\{S, B, A\}$ | Değişmedi | — | $4 > d[A]=3 \Rightarrow$ **Stale entry atlandı** |
| **4** | `C (6)` | $\{S, B, A, C\}$ | $(0, 3, 2, 6, 8, 12)$ | $\pi[D]=C,\ \pi[T]=C$ | $D:9\to 8$ (`(D,9)` stale), $T:\infty\to 12$ |
| *Atlanan* | `C (7)` | $\{S, B, A, C\}$ | Değişmedi | — | $7 > d[C]=6 \Rightarrow$ **Stale entry atlandı** |
| **5** | `D (8)` | $\{S, B, A, C, D\}$ | $(0, 3, 2, 6, 8, 10)$ | $\pi[T]=D$ | $T:12\to 10$ (`(T,12)` stale) |
| *Atlanan* | `D (9), D (10)` | $\{S, B, A, C, D\}$ | Değişmedi | — | **Stale entries atlandı** |
| **6** | `T (10)` | $\{S, B, A, C, D, T\}$ | $(0, 3, 2, 6, 8, 10)$ | — | Hedef $T$ kesinleşti; kalan `(T,12)` atlanır |

- **Elle Hesaplanan En Kısa Yol:** $S \to B \to A \to C \to D \to T$, Toplam Maliyet $= 2 + 1 + 3 + 2 + 2 = \mathbf{10}$.
- **Gerçek `DijkstraShortestPathService` Çıktısı (Test `D03`):** `Path = S->B->A->C->D->T`, `TotalDistance = 10` — matematiksel sonuçla **%100 örtüşmektedir**.

---

## 3. Alternatif Algoritmalarla Karşılaştırma

| Algoritma | Ağırlıklı Graf | Negatif Ağırlık | Karmaşıklık | RouteOpt Değerlendirmesi |
| :--- | :---: | :---: | :---: | :--- |
| **BFS** | Hayır | Hayır | $O(V + E)$ | **Akademik dürüstlük notu:** Tüm kenar ağırlıkları eşit olsaydı BFS de en kısa yolu $O(V+E)$ zamanda bulabilirdi. Ancak Gayrettepe Deposu'nda yatay kenar `1,4286 m`, dikey kenar `2,1429 m` olduğundan BFS fiziksel en kısa yolu garanti etmez. |
| **Dijkstra** | **Evet** | Hayır | $O((V + E)\log V)$ | **Seçilen yöntem.** Farklı yatay/dikey ağırlıkları destekler, pozitif mesafelerde kesin sonuç verir ve tek kaynaklı çalıştırmayla mesafe matrisinin bir satırını tek seferde üretir. |
| **A\*** | Evet | Hayır | Sezgisele bağlı | Tekil kaynak–hedef aramalarında kabul edilebilir sezgisel ile hızlıdır (Hart vd., 1968), ancak çok hedefli mesafe matrisi inşasında her hedef için ayrı çalıştırma gerektirdiğinden tek kaynaklı Dijkstra'ya göre ek fayda sağlamaz. |
| **Bellman-Ford** | Evet | **Evet** | $O(V \cdot E)$ | Depo mesafeleri negatif olamayacağından $O(VE)$ maliyeti gereksizdir. |
| **Floyd-Warshall** | Evet | Evet | $O(V^3)$ | Tüm $V \times V$ çiftlerini hesaplar ($140^3 \approx 2{,}74 \times 10^6$). RouteOpt'ta yalnızca $|K| \le 36$ kilit düğüm gerektiğinden $|K|$ kez Dijkstra çok daha ölçeklenebilirdir (yalnızca bağımsız doğrulama referansı olarak kullanılmıştır). |

---

## 4. Dynamic Programming (Katmanlı Yaklaşım Seçimi) Akademik Açıklaması

### 4.1. Temel Prensip, Optimal Alt Yapı ve Çoklu Raf Yaklaşım Problemi

Dynamic Programming (Dinamik Programlama), Richard Bellman tarafından sistematikleştirilen, bir optimizasyon problemini örtüşen alt problemlere bölerek **optimal alt yapı (optimal substructure)** özelliği üzerinden kesin çözüme ulaşan bir yöntemdir (Bellman, 1957; Cormen vd., 2022).

RouteOpt'ta toplama noktaları (`PickingLocation`) yürünemez `StorageRack` hücrelerindedir; bir rafın 4 ortogonal yönünde birden fazla yürünebilir koridor yaklaşım düğümü olabilir (Gayrettepe'de 20 rafın 16'sı 2 yaklaşım düğümüne sahiptir). Eğer her durak çifti için bağımsız minimum mesafeler toplanırsa, bir rafa $A$ yaklaşım düğümünden girip hiçbir geçiş maliyeti ödemeden $B$ yaklaşım düğümünden çıkma ("ışınlanma") hatası oluşur.

### 4.2. Katmanlı Graf Modeli ve Matematiksel Formülasyon

Sabit bir toplama noktası ziyaret sırası $\langle L_1, L_2, \dots, L_k \rangle$ verildiğinde problem, $k + 2$ katmanlı yönlü asiklik bir çizge (Layered DAG) üzerinde en kısa yol problemine dönüşür:

- **Katman $0$ (Başlangıç Depot):** $A_0 = \{s_{\text{depot}}\}$
- **Katman $i \in \{1, \dots, k\}$:** $A_i = \text{ApproachNodes}(L_i)$ ($1 \le |A_i| \le 4$)
- **Katman $k + 1$ (Bitiş Depot):** $A_{k+1} = \{s_{\text{depot}}\}$

**Durum Değişkeni:** $F_i(b)$, Depot'tan başlayarak ilk $i$ durağı sırasıyla ziyaret edip $i$. durağa $b \in A_i$ yaklaşım düğümünden ulaşmanın minimum birikimli mesafesidir.

**Başlangıç Koşulu ($i = 0$):**

$$F_0(s_{\text{depot}}) = 0$$

**Geçiş Fonksiyonu ($i = 1, \dots, k$ ve $\forall b \in A_i$):**

$$F_i(b) = \min_{a \in A_{i-1}} \left[ F_{i-1}(a) + d(a, b) \right]$$

$$\text{parent}_i(b) = \arg\min_{a \in A_{i-1}} \left[ F_{i-1}(a) + d(a, b) \right]$$

**Depot'a Dönüş Koşulu (Toplam Kapalı Rota Maliyeti):**

$$F^* = \min_{a \in A_k} \left[ F_k(a) + d(a, s_{\text{depot}}) \right]$$

Burada $d(a, b)$ değeri Dijkstra tabanlı mesafe matrisinden $O(1)$ sürede okunur.

**Doğruluk ve Süreklilik Garantisi:** Her $i$ katmanında tek bir $b^* \in A_i$ düğümü seçilir ve $(i+1)$. katmana geçiş mutlaka aynı $b^*$ düğümünden başlatılır. Dolayısıyla ardışık rota parçaları arasında fiziksel düğüm sürekliliği matematiksel olarak %100 garanti edilir. Optimal alt yapı gereği, $s_{\text{depot}} \to \dots \to a_k^* \to s_{\text{depot}}$ optimum yolunun her ön eki de kendi son düğümüne olan minimum maliyetli yoldur; bu nedenle katmanlı DP **verilen sabit ziyaret sırası için** tüm $\prod_{i=1}^k |A_i|$ yaklaşım kombinasyonları arasından kesin minimumu bulur.

### 4.3. Zaman ve Bellek Karmaşıklığı

- **Brute-Force Kombinasyon Sayısı:** $\prod_{i=1}^k |A_i|$ — üstel $O(m^k)$ (ör. $k = 17$ ve $|A_i| = 2$ için $2^{17} = 131.072$ kombinasyon).
- **Katmanlı DP Zaman Karmaşıklığı:**
  $$O\!\left(\sum_{i=1}^{k} |A_{i-1}| \cdot |A_i| + |A_k|\right)$$
  Izgara geometrisinde her rafın en fazla 4 ortogonal komşusu olduğundan $|A_i| \le 4$ sabittir; dolayısıyla DP karmaşıklığı durak sayısına göre **doğrusal $O(k)$**'dir.
- **Bellek Karmaşıklığı:** $O\!\left(\sum_{i=1}^{k} |A_i|\right) = O(k)$.

### 4.4. DP Pseudocode ve Akış Diyagramı

```text
ALGORITHM LayeredDpApproachSelection(Matrix D, OrderedStops L[1..k])
1.  L ← Tekilleştir(L)  // İlk görülme sırasını koru
2.  depot ← D.DepotNodeId
3.  FOR EACH b ∈ A_1 DO: F[1][b] ← D(depot, b) ; parent[1][b] ← depot
4.  FOR i ← 2 TO k DO
5.      FOR EACH b ∈ A_i DO
6.          F[i][b] ← +∞ ; parent[i][b] ← NIL
7.          FOR EACH a ∈ A_{i-1} DO
8.              IF F[i-1][a] + D(a, b) < F[i][b] THEN
9.                  F[i][b] ← F[i-1][a] + D(a, b)
10.                 parent[i][b] ← a
11. bestTotal ← +∞ ; bestLast ← NIL
12. FOR EACH a ∈ A_k DO
13.     IF F[k][a] + D(a, depot) < bestTotal THEN
14.         bestTotal ← F[k][a] + D(a, depot) ; bestLast ← a
15. IF bestTotal = +∞ THEN RETURN Infeasible
16. Backtrack(parent, bestLast) → [a_1*, ..., a_k*]
17. ReconstructLegs(depot → a_1* → ... → a_k* → depot)
```

```mermaid
flowchart TD
    Start(["Başla: Mesafe Matrisi D, Sıralı Duraklar L[1..k]"]) --> Dedup["Aynı PickingLocationId'leri Tekilleştir"]
    Dedup --> Layer1["Katman 1: ∀b ∈ A_1 için F_1(b) = D(Depot, b)"]
    Layer1 --> LoopI["i = 2 .. k için"]
    LoopI --> Trans["∀b ∈ A_i için<br/>F_i(b) = min_{a ∈ A_{i-1}} [F_{i-1}(a) + D(a, b)]<br/>parent_i(b) kaydet"]
    Trans --> Reach{"Katmanda erişilebilir<br/>aday var mı?"}
    Reach -- "Hayır" --> Infeas(["Infeasible Döndür"])
    Reach -- "Evet" --> NextI{"i < k?"}
    NextI -- "Evet" --> LoopI
    NextI -- "Hayır" --> RetDepot["Depot Dönüşü:<br/>min_{a ∈ A_k} [F_k(a) + D(a, Depot)]"]
    RetDepot --> Backtrack["Backtracking ile [a_1*, ..., a_k*] Seç"]
    Backtrack --> Stitch["Gerçek Yürüyüş Yolunu Birleştir & Döndür"]
```

### 4.5. Sayısal DP Örneği (Lokal En Yakının Alt-Optimal Olduğu Durum — Test `DP03`)

**Kurulum:** Depot $D$, iki durak $L_1$ ($A_1 = \{A1, A2\}$) ve $L_2$ ($A_2 = \{B1, B2\}$). Yönsüz kenarlar: $(D,A1)=2,\ (D,A2)=4,\ (A2,B1)=1,\ (B1,D)=6,\ (A1,B1)=9,\ (A1,B2)=10,\ (A2,B2)=7,\ (B2,D)=8$.

Dijkstra en kısa mesafeleri: $d(D,A1)=2,\ d(D,A2)=4,\ d(A2,B1)=1,\ d(B1,D)=5$ ($B1\to A2\to D$ üzerinden), $d(A1,B1)=7$ ($A1\to D\to A2\to B1$).

- **Lokal Açgözlü (Greedy) Yaklaşım:** $D$'den en yakın yaklaşım olan $A1$'i ($2 < 4$) seçer $\to$ $A1$'den $B1$'e ($7$) $\to$ $B1$'den $D$'ye ($5$) $\implies$ **Toplam = $14$**.
- **Katmanlı DP Çözümü:**
  - Katman 1: $F_1(A1) = 2$, $F_1(A2) = 4$.
  - Katman 2: $F_2(B1) = \min(F_1(A1)+7,\ F_1(A2)+1) = \min(9, 5) = 5$ ($\text{parent} = A2$); $F_2(B2) = \min(2+10,\ 4+7) = 11$ ($\text{parent} = A2$).
  - Depot Dönüşü: $\min(F_2(B1)+5,\ F_2(B2)+8) = \min(10, 19) = \mathbf{10}$ ($\text{bestLast} = B1$).
  - Backtracking: $B1 \leftarrow A2 \leftarrow D \implies$ **Optimum Yaklaşım = $[A2, B1]$, Toplam = $10$**.
- **Brute-Force Doğrulaması:** 4 kombinasyonun tamamı kontrol edildiğinde minimum değer `10.0` (`[A2, B1]`) olup gerçek `DynamicProgrammingRouteEvaluator` çıktısıyla birebir eşleşmiştir.

---

## 5. Algoritmaların Görev Ayrımı

| Yöntem | Çözdüğü Problem | Durum | Optimumluk Garantisi |
| :--- | :--- | :---: | :--- |
| **Dijkstra** | İki graf düğümü arasındaki en kısa yürünebilir yol | **Tamamlandı (Task 05)** | Pozitif ağırlıklı grafta iki düğüm arası **kesin optimum**. |
| **Dynamic Programming** | Sabit ziyaret sırası için optimum yaklaşım düğümü kombinasyonu | **Tamamlandı (Task 05)** | Verilen **sabit ziyaret sırası** içinde **kesin optimum** ve %100 fiziksel sürekli. |
| **Nearest Neighbor** | Toplama noktalarının sezgisel ziyaret sırası | *Planlanan (Task 06)* | Sezgisel (global optimum garantisi yok). |
| **2-opt** | Mevcut ziyaret sırasının yerel iyileştirilmesi | *Planlanan (Task 06)* | Yerel optimum (2-opt yerel arama). |

> [!IMPORTANT]
> Dijkstra + katmanlı DP bileşimi, **tüm olası ziyaret sıraları arasında global optimum toplama rotasını** bulduğunu iddia etmez; verilen belirli bir durak sırasının mümkün olan en kısa ve fiziksel olarak sürekli yürüme maliyetini kesin olarak hesaplar.

---

## 6. Gerçek C# İmplementasyonunun Açıklaması

Tüm yeni sınıflar EF Core bağımsız olarak `BBG.RouteOpt.Application/Routing/` altında oluşturulmuş ve [DependencyInjection.cs](file:///c:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/BBG.RouteOpt.Application/DependencyInjection.cs#L16-L18) içerisinde `Singleton` olarak kaydedilmiştir:

1. **Dijkstra ve Yol Yeniden Oluşturma:**
   - [DijkstraShortestPathService.cs](file:///c:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/BBG.RouteOpt.Application/Routing/DijkstraShortestPathService.cs):
     - `ComputeSingleSource` (satır 15) ve `FindShortestPath` (satır 23) metotları ortak `RunDijkstra` (satır 35) çekirdeğini kullanır.
     - Distance ve previous sözlükleri (satır 40-41), `.NET 10` `PriorityQueue<string, (double Distance, string NodeId)>` (satır 50), stale entry kontrolü (satır 59-60), negatif/geçersiz ağırlık koruması (satır 68-72) ve eşit maliyetli deterministik tie-break (satır 84-91) pseudocode ile birebir eşleşir.
   - [ShortestPathResult.cs](file:///c:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/BBG.RouteOpt.Application/Routing/ShortestPathResult.cs): `SingleSourceShortestPathTree.ReconstructPath` (satır 81-147) `previous` haritasından ters izleme ile sıralı düğümleri ve `PathStep` kenar listesini üretir.
2. **Yaklaşım Düğümü Seviyesinde Mesafe Matrisi:**
   - [DistanceMatrixService.cs](file:///c:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/BBG.RouteOpt.Application/Routing/DistanceMatrixService.cs): `BuildForWarehouse` (satır 17), `BuildForPickingLocations` (satır 23) ve ortak çekirdek `BuildForNodes` (satır 51). Kilit düğümleri `SortedSet<string>` ile tekilleştirir, her kilit düğüm için `ComputeSingleSource` metodunu yalnızca 1 kez çalıştırır ve yol ağaçlarını [DistanceMatrix.cs](file:///c:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/BBG.RouteOpt.Application/Routing/DistanceMatrix.cs) içinde saklayarak `GetPath(u, v)` çağrılarında Dijkstra'yı tekrar etmeden yol üretir.
3. **Katmanlı DP Rota Değerlendiricisi:**
   - [DynamicProgrammingRouteEvaluator.cs](file:///c:/Users/berkg/Projects/Dotnet/BBG.RouteOpt/BBG.RouteOpt.Application/Routing/DynamicProgrammingRouteEvaluator.cs): `SolveLayeredDp` (satır 99-236) katmanları kurar, $F_i(b)$ geçişlerini (satır 153-199) ve Depot dönüşünü (satır 202-227) hesaplar, backtracking (satır 230-236) ile optimum yaklaşım düğümlerini çıkarır; `EvaluateRoute` (satır 12-80) her ardışık parça için `currentNode = targetApproach` atamasıyla fiziksel sürekliliği zorunlu kılar ve `AppendLegToWalk` ile tam yürüyüş dizisini birleştirir.

---

## 7. Mesafe Matrisi Bellek Karmaşıklığı, Gayrettepe Deney Sonuçları ve Performans Ölçümleri

### 7.1. Mesafe Matrisi ve Saklanan Yol Ağaçlarının Bellek Karmaşıklığı

`DistanceMatrix` nesnesi iki temel bellek bileşeni barındırır:

1. **İki Boyutlu Mesafe Tablosu (`double[,] _distances`):**
   - Depot ve tekilleştirilmiş benzersiz yaklaşım düğümlerinden oluşan $|K|$ adet kilit düğüm için her $(u, v) \in K \times K$ çiftinin en kısa mesafesi saklanır:
     $$\text{Bellek}_{\text{tablo}} = O(|K|^2)$$
2. **Tek Kaynaklı En Kısa Yol Ağaçları (`Dictionary<string, SingleSourceShortestPathTree>`):**
   - `GetPath(u, v)` çağrılarında Dijkstra algoritmasını tekrar çalıştırmadan gerçek yürüyüş yolunu yeniden oluşturabilmek için her kaynak düğüm $u \in K$ adına bir `SingleSourceShortestPathTree` (`Distances` sözlüğü: $|V|$ kayıt; `PreviousNodes` sözlüğü: en fazla $|V| - 1$ kayıt) saklanır:
     $$\text{Bellek}_{\text{ağaçlar}} = O(|K| \cdot |V|)$$

Bu iki bileşenin birleşimiyle mesafe matrisinin toplam asimptotik bellek karmaşıklığı:

$$O(|K|^2 + |K| \cdot |V|)$$

olarak ifade edilir (burada $|K| \le |V|$ olduğundan en kötü üst sınır $O(|K| \cdot |V|)$ mertebesindedir).

> [!IMPORTANT]
> **Tahmini (Teorik) Bellek Tüketimi ile Ölçülmüş Bellek Tüketimi Ayrımı:**
> - **Teorik / Tahmini Değerlendirme (Gayrettepe `WH-34-0002`, $|V| = 140$, $|K| = 36$):** Ham `double[36, 36]` dizisi $36 \times 36 \times 8\text{ byte} \approx 10{,}37\text{ KB}$ yer kaplar. 36 adet `SingleSourceShortestPathTree` içerisindeki iki sözlüğün ($36 \times 140 = 5.040$ düğüm kaydı + `Dictionary` kova ek yükü) toplam teorik tahmini bellek maliyeti `< 200 KB` düzeyindedir. Matris cache'siz (istek ömrüyle sınırlı) üretildiğinden işlem bitiminde çöp toplayıcı (GC) tarafından serbest bırakılır.
> - **Ölçülmüş Bellek Tüketimi:** Bu fazda .NET bellek profilleyici (`GC.GetAllocatedBytesForCurrentThread()` veya dotMemory / BenchmarkDotNet MemoryDiagnoser) ile çalışma zamanı heap tahsis ölçümü **yapılmamıştır**. Yukarıdaki KB değerleri yalnızca teorik/tahmini alt-üst sınır hesaplamasıdır; doğrulanmış profil ölçümü olarak sunulmamaktadır.

---

### 7.2. Gayrettepe Deposu (`WH-34-0002`) Gerçek Veri Rota Değerlendirme Sonuçları (`S01–S06`)

Referans Gayrettepe Deposu (`14 × 14`, `20 m × 30 m`, `140` yürünebilir düğüm, `208` yönsüz kenar, `20` aktif toplama noktası, `36` yaklaşım bağlantısı $\to$ **`35` benzersiz yaklaşım düğümü**, Depot `node_13_1` dahil tam depo matrisi **`36 × 36`**) üzerinde `S01–S06` siparişleri salt okunur olarak değerlendirilmiştir.

> [!WARNING]
> Aşağıdaki sonuçlar, her siparişin veritabanındaki mevcut `InitialSequence` sırası (aynı `PickingLocationId`'ler ilk görülme sırasıyla tekilleştirilerek) üzerinden katmanlı DP rota değerlendiricisi ile hesaplanan **sabit sıra değerlendirme sonuçlarıdır**. Bu değerler **Nearest Neighbor veya 2-opt optimizasyon sonucu değildir**; söz konusu optimizasyon algoritmaları Task 06 kapsamında geliştirilecektir.

| Senaryo | Sipariş No | Ürün Çeşidi | Tekil Durak | Sipariş Matrisi | Toplam Rota Maliyeti | Yürüyüş Adımı | DP Süresi (Medyan) | Rota Geçerliliği & Doğrulama |
| :---: | :--- | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| **S01** | `SIP-2026-0001` | 1 | 1 | `3 × 3` | `37,1436 m` | 18 | `0,0072 ms` | Geçerli (sürekli, Brute-Force eşleşti) |
| **S02** | `SIP-2026-0002` | 3 | 1 | `3 × 3` | `47,1438 m` | 22 | `0,0085 ms` | Geçerli (sürekli, Brute-Force eşleşti) |
| **S03** | `SIP-2026-0003` | 5 | 3 | `6 × 6` | `82,8588 m` | 46 | `0,0242 ms` | Geçerli (sürekli, Brute-Force eşleşti) |
| **S04** | `SIP-2026-0004` | 8 | 5 | `10 × 10` | `90,0018 m` | 48 | `0,0264 ms` | Geçerli (sürekli, Brute-Force eşleşti) |
| **S05** | `SIP-2026-0007` | 15 | 10 | `18 × 18` | `122,8596 m` | 66 | `0,0376 ms` | Geçerli (sürekli, Brute-Force eşleşti) |
| **S06** | `SIP-2026-0008` | 25 | 17 | `30 × 30` | `178,5750 m` | 92 | `0,0543 ms` | Geçerli (sürekli, `EvaluateCostOnly` eşit) |

---

### 7.3. Release Performans Ölçümleri ve Ölçüm Metodolojisi

**Deney Ortamı ve Metodoloji:**
- **İşletim Sistemi ve Donanım:** Microsoft Windows 10.0.26300 (`X64`), 22 mantıksal CPU çekirdeği
- **Çalışma Zamanı ve Derleme:** `.NET 10.0.15`, `RELEASE` konfigürasyonu
- **Zamanlayıcı:** `System.Diagnostics.Stopwatch` (yüksek çözünürlüklü)
- **Isınma ve Tekrar:** JIT etkisini izole etmek için **20 ısınma (warm-up)** çalıştırması ölçümden hariç tutulmuş, ardından **200 bağımsız tekrar** üzerinden Minimum, Medyan ve Maksimum süreler hesaplanmıştır.
- **Graf ve Matris Boyutu:** Gayrettepe `WH-34-0002` (`140` düğüm, `208` yönsüz kenar; tam depo matrisi `36 × 36`, `S06` sipariş matrisi `30 × 30`).
- **Veritabanı / Algoritma Ayrımı:** Soğuk (cold) EF Core salt okunur veritabanı yükleme süresi (`Warehouses + Cells + PickingLocations + Products + Orders`) ayrı ölçülmüş olup **`1110,912 ms`**'dir; aşağıdaki tablo yalnızca saf bellek içi algoritma sürelerini içerir.

| Ölçüm Kalemi (Saf Bellek İçi Algoritma) | Min (ms) | Medyan (ms) | Maks (ms) |
| :--- | :---: | :---: | :---: |
| 1. Graf Hazırlama (`WarehouseGraphBuilder.Build`, 140N / 208E) | `0,1907` | `0,2114` | `1,1988` |
| 2. Tek Kaynaklı Dijkstra (`Depot -> tüm düğümler`) | `0,0988` | `0,1050` | `0,3737` |
| 3a. Tam Depo Mesafe Matrisi (`36 × 36`, 36 Dijkstra) | `1,3817` | `2,3996` | `11,5781` |
| 3b. Sipariş `S06` Mesafe Matrisi (`30 × 30`, 17 durak) | `1,1431` | `1,2298` | `7,5122` |
| 4a. DP Maliyet Değerlendirme (`EvaluateCostOnly`, S06) | `0,0107` | `0,0116` | `0,0234` |
| 4b. DP Rota Değerlendirme + Yol (`EvaluateRoute`, S06) | `0,0446` | `0,0488` | `0,2833` |
| 5. Path Reconstruction (`Depot -> en uzak düğüm`) | `0,0012` | `0,0014` | `0,0028` |
| 6. Toplam Saf Algoritma (`Build + S06 Matrix + DP`) | `1,4739` | `1,6231` | `20,9635` |

---

### 7.4. Algoritmik Doğrulama ve Tekrarlanabilirlik Notu

Onaylanan **K2** kararı gereği çözüm yapısına (`BBG.RouteOpt.slnx`) kalıcı bir birim test projesi ve xUnit/NUnit/MSTest bağımlılığı eklenmemiştir. Tüm `D01–D18`, `DP01–DP12`, Gayrettepe (`WH-34-0002`) `S01–S06` ve performans ölçümleri, gerçek `BBG.RouteOpt.Application` ve `BBG.RouteOpt.Persistence` (salt okunur `.AsNoTracking()`) projelerini referans alan, repository dışında izole bir .NET 10 konsol uygulaması üzerinden çalıştırılmış ve **30 / 30 PASS** sonucu alınmıştır.

Gelecekte CI/CD otomasyonu hedeflendiğinde kalıcı bir `BBG.RouteOpt.Tests` projesi eklenmesi önerilen bir teknik geliştirme olarak değerlendirilebilir.

---

## 8. Akademik Kaynakça

### 8.1. Akademik Kaynaklar (Doğrulanmış)

- **Bellman, R. (1957).** *Dynamic Programming*. Princeton University Press. ISBN: `978-0691079516`.
- **Cormen, T. H., Leiserson, C. E., Rivest, R. L., & Stein, C. (2022).** *Introduction to Algorithms* (4th ed.). The MIT Press. ISBN: `978-0262046305`.
- **De Koster, R., Le-Duc, T., & Roodbergen, K. J. (2007).** Design and control of warehouse order picking: A literature review. *European Journal of Operational Research*, 182(2), 481–501. https://doi.org/10.1016/j.ejor.2006.07.009
- **Dijkstra, E. W. (1959).** A note on two problems in connexion with graphs. *Numerische Mathematik*, 1, 269–271. https://doi.org/10.1007/BF01386390
- **Hart, P. E., Nilsson, N. J., & Raphael, B. (1968).** A formal basis for the heuristic determination of minimum cost paths. *IEEE Transactions on Systems Science and Cybernetics*, 4(2), 100–107. https://doi.org/10.1109/TSSC.1968.300136
- **Ratliff, H. D., & Rosenthal, A. S. (1983).** Order-picking in a rectangular warehouse: A solvable case of the traveling salesman problem. *Operations Research*, 31(3), 507–521. https://doi.org/10.1287/opre.31.3.507

### 8.2. Teknik Dokümantasyon

- **Microsoft Learn (2025).** `PriorityQueue<TElement, TPriority>` Class (`System.Collections.Generic`). .NET API Documentation. https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.priorityqueue-2

---

## 9. Danışman Karşısında Savunma Hazırlığı (18 Soru ve Cevap)

1. **Neden Dijkstra algoritmasını seçtiniz?**
   Depo grafımızda kenar ağırlıkları pozitif ve yönlere göre farklıdır (Gayrettepe: yatay `1,4286 m`, dikey `2,1429 m`). Dijkstra pozitif ağırlıklı çizgelerde kesin en kısa yolu garanti eder ve tek kaynaklı çalıştırmayla mesafe matrisi için tüm hedefleri tek geçişte hesaplar.
2. **BFS neden yeterli olmayabilir?**
   BFS yalnızca adım (kenar) sayısını minimize eder; tüm kenarlar eşit ağırlıklı olsaydı yeterli olabilirdi. Dikdörtgen hücre geometrisinde daha fazla adıma sahip yatay ağırlıklı bir yol metre cinsinden daha kısa olabileceği için ağırlıksız BFS yetersiz kalır.
3. **Dijkstra optimum sonuç verir mi?**
   Evet; negatif kenar ağırlığı bulunmadığı sürece iki graf düğümü arasındaki en kısa yol problemi için matematiksel olarak kesin global optimumu verir.
4. **Negatif kenar ağırlıkları neden problem oluşturur?**
   Dijkstra'nın kesinleştirdiği bir düğüme sonradan daha kısa bir yol bulunamayacağı varsayımını (greedy değişmezini) bozar.
5. **PriorityQueue neden kullanılır?**
   En küçük geçici mesafeli düğümün seçimini $O(V)$'den $O(\log V)$'ye düşürerek toplam zaman karmaşıklığını $O(V^2)$'den $O((V+E)\log V)$'ye indirir.
6. **Relaxation işlemi nedir?**
   $u$ üzerinden $v$'ye gitmenin maliyeti ($d(u)+w(u,v)$) bilinen $d(v)$'den küçükse mesafeyi ve önceki düğümü ($\text{previous}(v) = u$) güncelleme adımıdır.
7. **Path reconstruction nasıl çalışır?**
   Hedef düğüm $t$'den başlayarak `previous` haritası kaynak $s$'ye kadar geriye izlenir, liste ters çevrilir ve ardışık düğümler arasındaki kenar adımları çıkarılır.
8. **En kısa yol ile optimum toplama rotası arasındaki fark nedir?**
   En kısa yol iki düğüm arası minimum yürüme güzergâhıdır (Dijkstra, polinom zamanlı). Optimum toplama rotası ise $k$ farklı rafın ziyaret sırasını belirleyen TSP varyantıdır (Task 06'da Nearest Neighbor ve 2-opt ile ele alınacaktır).
9. **Mesafe matrisine neden ihtiyaç duyulur?**
   Rota değerlendirici ve ileri aşama sezgisel algoritmalar (NN, 2-opt) aynı düğüm çiftleri arasındaki mesafeleri çok kez sorgular. Matris, Dijkstra sonuçlarını $O(1)$ erişimli tek bir tabloda toplar.
10. **Bir rafın birden fazla yaklaşım noktası olması nasıl çözülmüştür?**
    Mesafe matrisi raf yerine benzersiz koridor yaklaşım düğümleri seviyesinde kurulmuş (Gayrettepe'de Depot + 35 benzersiz yaklaşım = `36×36`), ziyaret sırası boyunca en iyi yaklaşım kombinasyonu katmanlı DP ile seçilmiştir.
11. **Neden Dynamic Programming kullandınız?**
    Her durağın 1–4 yaklaşım adayı olduğunda brute-force $O(m^k)$ üstel büyürken, katmanlı DP optimal alt yapı sayesinde $O(k)$ doğrusal zamanda kesin minimumu verir (`S06`'da 17 durak için medyan `0,0116 ms`).
12. **Sabit yaklaşım düğümü neden tercih edilmedi?**
    Gayrettepe'deki toplama noktalarının %80'i (16/20) iki koridora cephelidir. Tek sabit yaklaşım seçmek, toplayıcının geliş yönüne göre ters cepheye dolaşmasına ve gereksiz yürüyüş mesafesine yol açar.
13. **Fiziksel rota sürekliliğini nasıl garanti ediyorsunuz?**
    DP geçişlerinde $i$. durağa hangi $b \in A_i$ düğümünden ulaşılırsa $(i+1)$. durağa giden parça mutlaka aynı $b$ düğümünden başlatılır; `Leg[i].TargetNodeId == Leg[i+1].SourceNodeId` değişmezi tüm `S01–S06` siparişlerinde doğrulanmıştır.
14. **DP algoritması hangi kapsamda optimum sonuç verir?**
    Verilen **sabit toplama noktası ziyaret sırası** için tüm olası yaklaşım düğümü kombinasyonları arasında kesin optimumu verir; ziyaret sıraları arasında global optimum iddiası taşımaz.
15. **Dijkstra ve DP sonuçlarını nasıl doğruladınız?**
    30 senaryoluk (`D01–D18`, `DP01–DP12`) izole doğrulama seti, bağımsız Floyd-Warshall matris çapraz kontrolü (`36×36` tam eşleşme), küçük örnekler ile `S01–S05` üzerinde brute-force enumerasyon karşılaştırması ve Manhattan alt sınır / üçgen eşitsizliği testleriyle doğrulandı.
16. **Algoritmaların zaman karmaşıklığı nedir?**
    Tek kaynaklı Dijkstra $O((V+E)\log V)$, $|K|$ kilit düğümlü mesafe matrisi $O(|K|(V+E)\log V)$, katmanlı DP ise $|A_i|\le 4$ için $O(k)$'dir.
17. **RouteOpt'un akademik katkısı nedir?**
    Gerçekçi dikdörtgen ızgara depo geometrisi, çoklu raf yaklaşım noktası sürekliliği ve kesin en kısa yol (Dijkstra + DP) temeli üzerinde farklı rota optimizasyon yöntemlerinin tekrarlanabilir deneylerle kıyaslanabildiği şeffaf bir akademik platform sunmasıdır.
18. **Çalışmanın sınırlılıkları nelerdir?**
    Mevcut Task 05 aşaması tek toplayıcı, kapasite/ağırlık kısıtsız, statik (trafiksiz) depo topolojisi ve sabit ziyaret sırası değerlendirmesi varsayar; ziyaret sırası optimizasyonu (NN, 2-opt) Task 06 kapsamındadır.
