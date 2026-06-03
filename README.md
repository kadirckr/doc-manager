# Doküman Yönetim Sistemi — Bulunabilirlik Prototipi

Şirket içi doküman yönetiminde kullanıcıların yükledikleri dokümanlara sonradan ulaşamaması sorununa odaklanan bir full-stack prototip.

**Stack:** ASP.NET Core (.NET 10) · PostgreSQL (Full-Text Search) · React + TypeScript (Vite)

---

## Nasıl Çalıştırılır

**Gereksinimler:** Docker Desktop · .NET 10 SDK · Node.js

```bash
# 1) Veritabanını başlat (sadece PostgreSQL — ek altyapı yok)
docker compose up -d

# 2) Backend — ayrı terminal
cd backend
dotnet run --project src/Docs.Api --urls http://localhost:5080

# 3) Frontend — ayrı terminal
cd frontend
npm install
npm run dev        # http://localhost:5173
```

- **Uygulama:** http://localhost:5173
- **API (doğrudan):** http://localhost:5080
- **Scalar API UI (dev):** http://localhost:5080/scalar/v1

Frontend, Vite proxy üzerinden `/api` isteklerini `localhost:5080`'e yönlendirir; ayrı bir CORS yapılandırması gerekmez.

İlk açılışta seeder otomatik çalışır ve 5 örnek doküman ekler (4'ü User 1, 1'i User 2). User 1 olarak giriş yapıldığından listede 4 kayıt görünür — veri izolasyonunu görmek için kasıtlı olarak böyle tasarlandı.

---

## 1. Problemi Yorumlama

### 1.1 Problemi kendi cümlelerimle nasıl tanımlarım?

Kullanıcılar daha önce yükledikleri dokümanlara sonradan ulaşamıyor. Sorun dokümanın olmaması değil, bulunamaması; arama ve filtreleme kullanıcıyı doğru sonuca götürmüyor.

Bunu üç şikayeti birlikte okuyarak söylüyorum: "Eskisini bulamadığım için tekrar yüklüyorum" dokümanın sistemde var olduğunu, "sonuçlar çok karışık" ise aramanın boş değil alakasız sonuç döndürdüğünü gösteriyor. Bu iki şikayet, bulunabilirliğin asıl sorun olduğuna işaret ediyor; "bulamıyorum" ifadesi de bunu destekliyor.

Bunun iki yan etkisi var: kullanıcı güvenini yitirip aynı dokümanı tekrar yüklüyor (duplicate artışı) ve arama sonuçlarına güvenmiyor.

**Özet:** Asıl sorun duplicate değil, dokümanların bulunamaması. Duplicate artışı ve karışık sonuçlar, zayıf arama/relevance’in sonucu; öncelik bulunabilirliği iyileştirmek olmalı.

---

### 1.2 Gerçek kök neden ne olabilir?

Bulunabilirlik sorununun arkasında tek bir neden değil, birbirini besleyen birkaç teknik neden olduğunu düşünüyorum. Olasılık sırasına göre:

**En olası kök neden — aramanın yapısı zayıf.** Arama büyük ihtimalle yalnızca dosya adı üzerinde ve birebir eşleşmeyle (LIKE benzeri) çalışıyor; sonuçları alaka düzeyine göre sıralamıyor ve tür/tarih gibi filtreler sunmuyor. Bu doğrudan iki şikayeti açıklıyor: kullanıcı tam adı hatırlamayınca bulamıyor ("bulamıyorum"), bulduğunda da alakalı sonuç en üstte gelmediği için liste "karışık" görünüyor.

**Güçlü bir ikinci neden — yükleme anında yeterli metadata toplanmıyor.** Yükleme sırasında tür/etiket gibi metadata alınmıyorsa, arama ne kadar iyi olsa da elinde yalnızca zayıf bir dosya adı kalır.

**Sık görülen bir üçüncü neden — Türkçe dil işleme eksikliği.** Arama karakter/büyük-küçük harf normalizasyonu ("Fatura" ≈ "fatura", "müşteri" ≈ "musteri") ve kök bulma ("sözleşmeler" → "sözleşme") yapmıyorsa, kullanıcı kelimeyi tam çekimiyle yazmadığında sonuç alamaz. Türkçe'de bu çok yaygın bir bulunamama nedenidir.

**Besleyici faktör — duplicate kirliliği.** Bulamayan kullanıcı dokümanı tekrar yüklüyor; aynı dokümanın çok sayıda kopyası arama sonuçlarını daha da kalabalıklaştırıp "karışık" algısını büyütüyor. Bu, sorunu hem büyüten hem de kendini besleyen bir kısır döngü.

Bunları kesin tanı değil, öncelik sırasına konmuş aday nedenler olarak görüyorum; çözümde önce en olası olana (arama yapısı) odaklanıp, diğerlerini de daha basit adımlarla ele almayı planladım.

---

### 1.3 Bu talep yanlış bir varsayıma dayanıyor olabilir mi?

Evet, bu talep birkaç yanlış varsayıma dayanıyor olabilir. Şikayetleri inceleyince temel algı, arama altyapısının sorunlu çalıştığı yönünde. Buradaki temel sorun, verinin kolay erişilebilir bir yapıda kurgulanmamış olması olabilir.

Yükleme sırasında dosya adı ve metadata (tür, tarih, etiket) düzgün toplanmazsa, aramanın elinde çalışacak sağlam bir veri kalmaz; o zaman aramayı ne kadar iyileştirssek de sonuç pek değişmez.

"Aramayı düzeltelim" fikrine karşı değilim; sadece kapsamı biraz genişletmek gerekiyor: iş yalnızca "aramayı iyileştirmek" değil, "yükleme anında daha iyi bilgi toplamak" da olabilir.

---

### 1.4 Hangi bilgilerin eksik olduğunu düşünüyorum?

Karar verirken bilmek isteyeceğim ama bu aşamada elimde olmayan birkaç şey var. Bunları varsayım olarak belirtip ilerledim:

**Aramanın bugün neye baktığı:** Arama sadece dosya adına mı bakıyor, yoksa tür/tarih gibi metadata'ya ya da dosyanın içeriğine de bakıyor mu? Bunu bilmek, sorunun nerede olduğunu büyük ölçüde netleştirir.

**Yükleme anında ne toplandığı:** Sistemde tür, tarih, etiket gibi metadata alanları var mı? Varsa zorunlu mu, ne kadarı gerçekten dolduruluyor?

---

## 2. Karar ve Tasarım Yaklaşımı

### Hangi yaklaşımı seçtim ve neden?

Kök neden analizim iki öncelikli zayıflığa işaret ediyordu: aramanın yapısı (öncelik 1), yükleme anında toplanan metadata (öncelik 2). Bu sıralamaya sadık kaldım.

**Öncelik 1 — Aramanın yapısını güçlendir**

Aramanın yapısı için PostgreSQL'in yerleşik FTS'ini seçtim — LIKE değil, Elasticsearch de değil.

- `ts_rank` ile relevance sıralaması: en alakalı sonuç en üste gelir, "karışık liste" şikayetini doğrudan çözer
- `GIN` index: 400ms response kısıtına uyar, ek altyapı gerektirmez
- Prefix OR tsquery (`müş:* | söz:*`): kullanıcı tam kelimeyi bilmeden, birkaç harfle arama yapabilir
- Dosya adı normalizasyonu: `. _ -` ayraçları boşluğa çevrilir; `rapor_2026.pdf` → `rapor` aramasıyla bulunur

**Öncelik 2 — Yükleme anında veri kalitesini artır ve duplicate kirliliğini azalt**

- Mevcut `documents` tablosuna dokunmadan yeni `document_meta` tablosu eklendi, `LEFT JOIN` ile birleştirildi; metadata'sı olmayan eski dokümanlar kaybolmuyor, "Belirtilmemiş" görünüyor
- İleride eski kayıtlar toplu okunup `document_meta` backfill edilebilir; `LEFT JOIN` yapısı bu senaryoya hazır, ekstra refactor gerektirmez
- Tür ve statü serbest metin değil **dropdown** ile seçiliyor; kontrollü liste tutarlı veri ve güvenilir filtre sağlıyor
- Yükleme öncesi isim çakışması kontrolü: aynı isimde dosya varsa kullanıcı önceden uyarılıyor; devam ederse `_v2`, `_v3` şeklinde otomatik versiyonlanıp kaydediliyor, engelleme yok — farkında olmadan oluşan duplicate sayısını azaltıyor

### Hangi riski bilerek kabul ettim?

- **Duplicate engelleme yok:** İsim çakışması uyarısı kullanıcıyı bilgilendiriyor ancak yüklemeyi zorla durdurmıyor; kullanıcı onaylayarak duplicate eklemeye devam edebilir.
- **Kelime-içi arama yapılamaz:** FTS token bazlı çalıştığından bir kelimenin ortasındaki harf dizisi aranamaz. "döküman" indexli bir dosyayı "küm" yazarak bulmak mümkün değil; yalnızca kelimenin başından prefix eşleşmesi yapılıyor.
- **Türkçe dil işleme ertelendi:** `'simple'` FTS config ile aksan normalizasyonu ("mus" ≠ "müşteri") ve Türkçe çekim yok. Bilinçli kabul — önce relevance sıralamasını doğru yapalım, Türkçe işleme sonraki adım.

### Özellikle yapmamayı tercih ettiğim şeyler

| Yapılmadı | Neden |
|---|---|
| İçerik/hash bazlı duplicate tespiti | Dosya içeriği hash'lenip DB'de saklanabilir, yüklemede karşılaştırılabilirdi — farklı isimde olsa dahi birebir aynı dosyanın eklenmesi engellenirdi. Duplicate'e kesin çözüm getirirdi; ancak farklı senaryolarda (aynı şablonun farklı versiyonu, aynı içerik farklı bağlam) kullanıcıyı bloklardı. Bu yüzden tercih edilmedi. |
| Elasticsearch / harici arama altyapısı | "3 ayda ek altyapı yatırımı yok" kısıtı |
| Kelime-ortası substring araması (`pg_trgm`) | FTS, MSSQL dahil farklı veritabanlarında da karşılığı olan bir yaklaşım; çözümü DB teknolojisinden bağımsız tutmak istedim. PostgreSQL'e özgü `pg_trgm` extension'ı ile kelime-ortası substring araması mümkün olurdu ancak bu taşınabilirliği bozardı. |

### MVP kapsamını nasıl belirledim?

Önce çalışan prototipten beklenen temel özellikleri analiz ettim: listeleme, arama/filtre, anlamlı geri bildirim ve duplicate azaltma. 

Ardından kök neden bulgularım doğrultusunda tasarım yaklaşımımı bu özellikler üzerine oturtmayı hedefledim. Amaç minimum özellikte, hızlı çalışan ve çözüm tezimi somut olarak gösterebilen küçük bir uygulama ortaya koymaktı.

---

### Mimari Diyagram

Mimari diyagram proje kökünde Architecture_Diagram.png olarak yer almaktadır.

![Mimari Diyagram](Architecture_Diagram.png)

"\Full_Stack_Case\Architecture_Diagram.png"

## 4. Teknik Değerlendirme

### 1. Bu çözüm 6 ay sonra neden problem çıkarabilir?

Arama tamamen dosya adına dayanıyor. 6 ayda doküman sayısı artıp adlar tutarsız kaldıkça bulunabilirlik yeniden bozulabilir. 

Ayrıca seed/eski dokümanlar metadata'sız ("Belirtilmemiş") geliyor; kullanıcılar yüklerken sınıflandırmaya özen göstermezse bu yığın büyür ve tip/statü filtreleri değer kaybeder.

Doküman sayısı arttıkça `ts_rank` skor hesaplaması da ağırlaşır.

### 2. 10.000 kullanıcıya ölçeklendiğinde ilk kırılacak nokta?

Kullanıcı sayısı arttıkça eş zamanlı arama ve yükleme işlemleri artar. Her arama isteğinde `COUNT` + veri sorgusu olmak üzere iki ayrı DB sorgusu atılıyor; yükleme isteğinde ise isim çakışması kontrolü için ek sorgular geliyor. 

Bu durum tek bir PostgreSQL instance üzerindeki yükü hızla artırır ve response sürelerinde bozulmaya yol açabilir.

### 3. En zayıf gördüğüm teknik karar?

Problemi çözmek için teknik kısıtlar dahilinde üç ayrı karar aldım: arama altyapısı, metadata kalitesi ve duplicate yönetimi. Bu üçü içinde en zayıf olanın arama altyapısı olduğunu söyleyebilirim. 

Mevcut veritabanına müdahale edilememesi ve ekstra altyapı kurulamaması kısıtları nedeniyle daha derin çözümler uygulanamadı; DB-native FTS ile mümkün olan en iyi noktaya gelinmeye çalışıldı.

### 4. En rahatsız eden teknik nokta?

Bu modülün muhtemelen başından beri daha düşük beklentilerle tasarlandığı ve scope analizinin doğru yapılmadığı hissi. 

Arama altyapısının ihtiyaca göre kurgulanmaması, veri girilirken filtreleme için gerekli alanların zorunlu tutulmaması bunun somut yansımaları. 

Başta yanlış kurulan yapı, sonradan hem eski kayıtları kapsayacak hem de yeni eklenecek verileri etkileyecek bir çözüm bulmayı zorunlu kıldı.

---

## 5. İletişim

### İş Birimine

Merhaba,

Artık çok daha gelişmiş bir arama yapmanız mümkün. Birden fazla kelimeyi etiket gibi girerek arama yapabilirsiniz; sistem bu etiketlere en uygun dokümanı en üste getirir. Arama sonuçları artık rastgele değil, ilgililik sırasına göre sıralanıyor.

Yeni bir doküman yüklerken tür (Sözleşme, Teklif, Fatura) ve statü (Devam Ediyor, Tamamlandı, Diğer) seçmeniz isteniyor. Bu birkaç saniyelik adım, sonradan aramayı çok kolaylaştırıyor: "Sadece tamamlanmış sözleşmeler" gibi filtrelemek mümkün oluyor.

Aynı isimli bir dosya yüklemeye çalışırsanız sistem sizi önceden uyarıyor. Devam etmek isterseniz dosya otomatik olarak `_v2` olarak kaydediliyor, eski kayıt silinmiyor.

---

### CTO'ya

Merhaba,

Bu prototip, doküman bulunabilirliği sorununu MVP kapsamında ele alıyor.

**Mimari:** Clean Architecture (Domain / Application / Infrastructure / API). `ErrorOr` pattern ile tutarlı hata yönetimi, `IDispatcher` / Handler yapısı. Test yazılmadı — prototip kararı.

**Ne inşa ettik:**
- PostgreSQL'in yerleşik Full-Text Search motoru kullanıldı — harici bir arama servisi yok, ek altyapı gerektirmiyor. `GIN` index ile 400ms kısıtına uyuluyor, `ts_rank` ile sonuçlar alaka düzeyine göre sıralanıyor, prefix eşleşmesi ile kullanıcı tam kelimeyi bilmeden arama yapabiliyor
- Mevcut `documents` tablosuna dokunmadan `document_meta` eklendi, `LEFT JOIN` ile birleştirildi; eski kayıtlar kaybolmuyor. İleride eski kayıtlar toplu okunup `document_meta` backfill edilebilir; mimari buna hazır
- Yükleme anında tür ve statü dropdown ile zorunlu tutuluyor; tutarlı metadata = güvenilir filtre
- Yükleme öncesi isim çakışması kontrolü: kullanıcı duplicate kayıt için uyarılıyor, devam ederse `_v2`, `_v3` versiyonlanıyor

**Bilinçli kapsam dışı bırakılanlar:**
- İçerik/hash bazlı duplicate tespiti — duplicate kayıt engellemenmesi için kesin çözüm ama bazı senaryolarda kullanıcıyı bloklar, tercih edilmedi
- Elasticsearch / harici arama altyapısı — 3 aylık altyapı kısıtı
- Kelime-ortası substring araması (`pg_trgm`) — DB bağımsızlığını bozardı, FTS'te kalındı
- Türkçe dil işleme (`unaccent`, stemming) — ertelendi

**Bilinen sınırlar:**
- Duplicate uyarısı engelleyici değil; kullanıcı onaylayarak yine de ekleyebilir
- FTS token bazlı çalıştığından kelime-içi arama yapılamıyor ("küm" → "döküman" bulunamaz)
- Data büyüdükçe `ts_rank` hesaplaması ağırlaşır; tek PostgreSQL instance ölçekte baskı altına girer

**Teknik borçlar:**
- Türkçe dil işleme ertelendi — `unaccent` ile aksan normalizasyonu ve Türkçe çekim desteği eksik
- Eski kayıtlar için `document_meta` backfill job'u yazılmadı — toplu doldurmayı otomatize edecek bir background job planlanmalı

---

## Teknik Notlar

- **Veritabanı şeması:** `documents` (id, file_name, storage_key, user_id, uploaded_at) + `document_meta` (document_id, type, status). Schema değişikliği EF Core migration olarak yönetiliyor.
- **FTS query örneği:** "müş söz" → `to_tsquery('simple', 'müş:* | söz:*')` — her token prefix arama yapar, OR ile birleşir.
- **Dosya adı normalizasyonu:** `rapor_2026.pdf` → `"rapor 2026 pdf"` olarak tokenize edilir; `rapor` araması eşleşir.
- **Versiyonlama:** `rapor.pdf` → `rapor_v2.pdf` → `rapor_v3.pdf` (backend döngüsel isim çözümlemesi).
