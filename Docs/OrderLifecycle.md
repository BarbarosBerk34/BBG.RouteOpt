# RouteOpt — Sipariş Yaşam Döngüsü ve İş Kuralları (Order Lifecycle)

Bu doküman, RouteOpt sisteminde siparişlerin (`Order`) yaşam döngüsünü, durum geçişlerini, entity düzeyinde korunan değişmezleri (domain invariants), eş zamanlılık (concurrency) kontrolünü ve toplama kısıtlarını açıklamaktadır.

---

## 1. Sipariş Durumları (OrderStatus)

Siparişler `OrderStatus` numaralandırması ile aşağıdaki 4 temel durumu alır:

```csharp
public enum OrderStatus
{
    Ready = 1,       // Toplamaya Hazır
    InProgress = 2,  // Toplama Aşamasında
    Completed = 3,   // Toplama Tamamlandı
    Cancelled = 4    // İptal Edildi
}
```

---

## 2. Durum Geçiş Diyagramı

```mermaid
stateDiagram-v2
    [*] --> Ready : Sipariş Oluşturuldu

    Ready --> InProgress : StartPicking()
    Ready --> Cancelled : Cancel(reason)

    InProgress --> Completed : CompletePicking(completedByUserId)
    InProgress --> Cancelled : Cancel(reason)

    Completed --> [*] : Nihai Durum (Kilitli / BR-020)
    Cancelled --> [*] : Nihai Durum (Kilitli)
```

---

## 3. Entity Seviyesinde Korunan Değişmezler (Invariants)

Tüm durum geçişleri `Order` entity'si üzerindeki kapsüllenmiş metotlar üzerinden yürütülür ve invariant ihlallerinde `InvalidOperationException` fırlatılır:

### 3.1. Toplama Başlatma (`StartPicking()`)
- **Kural (BR-020):** `Completed` durumundaki bir sipariş **kesinlikle yeniden toplama işlemine alınamaz**.
  - `if (Status == OrderStatus.Completed) throw new InvalidOperationException("Tamamlanmış bir sipariş yeniden toplama işlemine alınamaz.");`
- **Kural:** `Cancelled` durumundaki bir sipariş **toplama işlemine alınamaz**.
  - `if (Status == OrderStatus.Cancelled) throw new InvalidOperationException("İptal edilmiş bir sipariş toplama işlemine alınamaz.");`
- **Kural (BR-019):** Bir sipariş aynı anda **yalnızca bir aktif toplama işlemine sahip olabilir**. Eş zamanlı birden fazla işlem başlatılamaz.
  - `if (Status == OrderStatus.InProgress) throw new InvalidOperationException("Sipariş için toplama işlemi zaten başlatılmış durumda...");`
- **İzlenebilirlik:**
  - `Status = OrderStatus.InProgress;`
  - `PickingStartedAt = DateTime.UtcNow;`
  - `PickingCompletedAt = null;`
  - `UpdatedAt = DateTime.UtcNow;`

### 3.2. Toplama Tamamlama (`CompletePicking(Guid completedByUserId)`)
- **Kural:** Yalnızca halihazırda `InProgress` durumunda olan bir sipariş tamamlanabilir.
- **İzlenebilirlik (BR-022):**
  - `Status = OrderStatus.Completed;`
  - `CompletedByUserId = completedByUserId;` (Tamamlayan yetkili kullanıcı mühürlenir)
  - `PickingCompletedAt = DateTime.UtcNow;`
  - `UpdatedAt = DateTime.UtcNow;`

### 3.3. Sipariş İptali (`Cancel(string? reason = null)`)
- **Kural:** `Completed` durumuna ulaşmış ve depodan toplanmış bir sipariş **iptal edilemez**.
- **İzlenebilirlik:**
  - `Status = OrderStatus.Cancelled;`
  - İptal gerekçesi `Notes` alanına tarihçe formatında eklenir.

---

## 4. Eş Zamanlılık Güvenliği (Concurrency Control)

Bellek içi entity invariant'ları tek bir işlem içerisinde doğrulamayı garanti eder; ancak iki farklı toplayıcının veya istemcinin aynı anda aynı siparişi toplamaya başlaması (race condition) veritabanı seviyesinde ek önlem gerektirir.

- **`RowVersion` (Satır Sürümü Damgası):**
  - `Order` entity'sine `byte[]? RowVersion` alanı eklenmiştir.
  - EF Core Fluent API yapılandırmasında `builder.Property(o => o.RowVersion).IsRowVersion();` olarak işaretlenmiştir.
  - SQL Server üzerinde `rowversion` / `timestamp` sütunu olarak oluşturulur.
  - Aynı sipariş üzerinde eş zamanlı iki güncelleme çakıştığında EF Core otomatik olarak `DbUpdateConcurrencyException` fırlatır ve BR-019'un veritabanı seviyesinde ihlal edilmesi engellenir.

---

## 5. Rota Geçmişi ve Tekrar Optimizasyon

1. **Geçmiş Rotaların Korunması (BR-021):**
   - `Order` ile `OptimizationRun` arasındaki foreign key ilişkisinde `DeleteBehavior.Restrict` kullanılmıştır.
   - Sipariş tamamlandığında üretilmiş olan rotalar silinmez, audit ve karşılaştırma amacıyla `OptimizationRuns` koleksiyonunda saklanmaya devam eder.
2. **Tekrar Optimizasyon Serbestisi:**
   - Bir sipariş için birden fazla `OptimizationRun` kaydı oluşturulabilir.
   - Her çalıştırma kendi `RunNumber` iterasyonuna, `AlgorithmVersion` bilgisine ve `InputSnapshotJson` verisine sahip bağımsız bir kayıttır.
   - Böylece araştırmacılar veya yöneticiler aynı sipariş üzerinde algoritmaların farklı parametrelerle nasıl sonuç ürettiğini tekrar tekrar test edebilir (FR-013, FR-029).

---

## 6. Sonradan Eklenen Tasarım Kararları Notu

> **Önemli Not:**
> Bu dokümanda tanımlanan **FR-037** (toplama personelinin durumu izlemesi, başlatması ve tamamlandı işaretlemesi) ve **BR-019 – BR-022** (tekil aktif toplama, tamamlanan siparişin yeniden toplanamaması, geçmiş optimizasyonların korunması ve yetkili işlem yürütme) kuralları, akademik analiz raporunun ilk halinden sonra kesinleştirilmiş mimari tasarım kararlarıdır.
