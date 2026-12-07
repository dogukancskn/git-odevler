# Ödev Soruları – API ve ASP.NET Core

### 1. PUT ve POST farkı

PUT belirli bir kaydı güncellemek için, POST ise genellikle yeni kayıt oluşturmak için kullanılır. PUT idempotent olduğu için aynı istek tekrar gönderildiğinde yeni kayıt oluşturmaz ve sonuç değişmez. POST ise her gönderildiğinde yeni kayıt oluşturabileceğinden, aynı isteğin tekrar gönderilmesi mükerrer kayıt oluşturabilir.

### 2. Route constraint ve 400–404 farkı

`{id:int}` kullanıldığında ID integer değilse route eşleşmez ve 404 döner. Constraint yoksa route eşleşir ancak değer `int` tipine dönüştürülemez, bu yüzden 400 döner. Query string'de `?page=abc` olduğunda da integer dönüşümü başarısız olduğu için 400 hatası alınır.

### 3. Route, Query, Header ve Body

Route, hangi kaynağa erişileceğini belirtir. Örneğin `/api/bookings/5` içindeki 5, rezervasyon ID'sidir. Query, filtreleme veya sayfalama için kullanılır; örneğin `?page=2`. Header, istekle ilgili ek bilgiler taşır; örneğin `Authorization` kimlik doğrulama için kullanılır. Body ise oluşturulacak veya güncellenecek asıl verileri taşır; rezervasyonun başlığı ve tarihleri gibi.

### 4. DTO kullanımı ve güvenlik

`id`, `createdAt` ve `channel` gibi alanlar client tarafından belirlenmemelidir. Bu alanlar sunucu tarafından atanmalıdır. Bu nedenle request DTO'da bulunmazlar. Entity doğrudan kullanılsaydı kullanıcı istemememiz gereken alanları da gönderebilir ve değiştirebilirdi. Bu durum Mass Assignment (Overposting) güvenlik sorununa yol açabilirdi.

### 5. Record ve Class farkı

`BookingRequest` ve `BookingResponse` sadece veri taşımak için kullanıldığından record tercih edilir. Bunlar değer odaklıdır. `Booking` ise veritabanında kimliği olan ve zaman içinde değişebilen bir varlık olduğu için class olarak tanımlanır. Kısaca DTO değer, Entity ise kimlik odaklıdır.

### 6. ApiController validation davranışı

`[ApiController]`, validation hatalarını otomatik kontrol eder ve hata varsa action çalışmadan 400 Bad Request döndürür. Bu nedenle `PUT /api/bookings/999` isteğinde hem rezervasyon bulunmasa hem de body geçersiz olsa bile öncelikle validation çalışacağından 400 dönmesi beklenir. Bunu Ödev 9'da test edeceğim.

### 7. Attribute ve controller validation aynı anda bozuksa

Attribute validation başarısız olursa `[ApiController]` action'ın çalışmasını engelleyebilir. Bu durumda controller içerisindeki diğer kurallar kontrol edilmez. Kullanıcı birden fazla hata yapmış olsa bile yalnızca ilk aşamada yakalanan validation hatalarını görebilir.

### 8. Rezervasyon çakışması neden Range ile kontrol edilemez?

Çakışma kontrolü sadece gelen veriye değil, veritabanındaki mevcut rezervasyonlara da bağlıdır. Bu yüzden `[Range]` gibi attribute'larla kontrol edilemez. Controller veya iş katmanında kontrol edilmesi gerekir. Rezervasyon çakışması durumunda 409 Conflict dönmesi beklenir çünkü istek mevcut sistem durumuyla çakışmaktadır.

### 9. 201 Created ve Location header

`201 Created`, yeni bir kaydın başarıyla oluşturulduğunu belirtir. `Location` header ise oluşturulan kaydın adresini gösterir. `Ok()` kullansaydık işlem başarılı olurdu ancak yeni kaynağın oluşturulduğunu ve adresini HTTP standartlarına uygun şekilde belirtmemiş olurduk.

### 10. AsNoTracking kullanımı

`AsNoTracking`, EF Core'un sorgulanan kayıtları takip etmesini engeller ve okuma işlemlerinde performans avantajı sağlar. Bu nedenle genellikle GET action'larında kullanılır. PUT ve DELETE gibi kayıt üzerinde değişiklik yapılacak işlemlerde ise tracking gerekebileceğinden kullanılmaması tercih edilir.

### 11. SaveChangesAsync unutulursa

`SaveChangesAsync` çağrılmazsa yapılan değişiklikler veritabanına kaydedilmez. Buna rağmen controller `CreatedAtAction` ile 201 Created ve Location döndürebilir. Böylece kayıt oluşturulmuş gibi görünür ancak veritabanında gerçekte bulunmaz.

### 12. DTO StringLength ve Entity MaxLength

DTO'daki `StringLength`, kullanıcıdan gelen veriyi kontrol etmek için kullanılır. Entity'deki `MaxLength` ise veritabanı kolonunun uzunluğunu belirler. Aynı kuralın iki yerde bulunması hem kullanıcı girişlerinin doğrulanmasını hem de veritabanında veri bütünlüğünün korunmasını sağlar.

### Ödev 3
Üçü de 404 Not Found döndürdü. Ancak sebepleri aynı değil; /999 ve /-1 için ilgili ID'de kayıt bulunamadı, /abc ise int route constraint ile eşleşmedi.

Endpoint çalıştığı ve isteğe başarılı şekilde cevap verdiği için 200 OK döner. Veritabanında kayıt olmaması hata değildir, sadece boş liste ([]) döndürülür.

## Ödev 4

- **`AttendeeCount` gönderilmezse ne olur, hangi attribute bunu yakalar?**

  `int` olduğu için gönderilmediğinde varsayılan olarak `0` olur. `[Range(1, 20)]` bu değerin aralık dışında olduğunu yakalayıp validation hatası verir.

- **`DateOnly` ve `TimeOnly` JSON'da hangi formatta görünür?**

  `DateOnly`, `yyyy-MM-dd` formatında; `TimeOnly` ise `HH:mm:ss` formatında görünür.

- **Request DTO neden pozisyonel record yerine property biçiminde yazıldı?**

  Property'lere özel validation kuralları ve `init` içerisinde normalizasyon uygulayabilmek için property biçimini tercih ettim.

## Ödev 5

### Gözlem 1

İlk isteğin response JSON:

(Buraya Scalar'dan aldığım ilk yanıtı yapıştıracağım.)

### Gözlem 2

İkinci isteğin response JSON:

(Buraya Scalar'dan aldığım ikinci yanıtı yapıştıracağım.)

### Değerlendirme

İlk istekte `attendeeCount` değeri 0 olduğu için `[Range]` validation hatası oluştu ve `[ApiController]` action metoduna ulaşmadan otomatik olarak 400 döndürdü. Bu nedenle saatlerle ilgili kontrolümüz çalışmadı. İki yanıtın JSON biçimi farklıdır çünkü ilkini otomatik model validation, ikincisini ise bizim `Problem()` metodumuz oluşturdu; bu durum istemci geliştiricisinin farklı hata formatlarını ayrı ayrı işlemesini gerektirir.


## Ödev 6 — PUT ve DELETE

### 1. Create ve Update için aynı BookingRequest kullanmanın avantajı ve riski

Aynı DTO'yu kullanmak kod tekrarını azaltır. Create ve Update işlemlerinde aynı alanlar ve doğrulama kuralları kullanılır. Ancak ileride oda kodunun güncellenmesi yasaklanırsa aynı DTO bu ihtiyacı doğrudan karşılayamaz. Bu durumda Update için ayrı bir DTO oluşturmak veya güncelleme sırasında ek kontrol yapmak gerekir.

### 2. PUT /api/bookings/999 + attendeeCount: 0

Bu istek `404` yerine `400 Bad Request` döndürür. Çünkü `attendeeCount` değeri `[Range]` doğrulamasına takılır ve `[ApiController]` action metoduna ulaşmadan otomatik olarak 400 yanıtı üretir.

Aynı istekte `attendeeCount` geçerli olup bitiş saati başlangıçtan önce olsaydı sonuç `404` olurdu. Çünkü bu durumda otomatik model doğrulaması geçer, action çalışır ve önce kayıt aranır. Kayıt bulunamadığı için özel saat kontrolüne ulaşılmaz.

### 3. Aynı PUT isteğini iki kez göndermek

İki istekte de `204 No Content` yanıtı alınır. Veritabanındaki kayıt aynı değerlerle güncellenir ve sonuç değişmez. Bu özelliğe **idempotent** denir.

### 4. Aynı DELETE isteğini iki kez göndermek

İlk DELETE isteğinde kayıt bulunduğu için silinir ve `204 No Content` döner. İkinci istekte kayıt artık bulunamadığı için `404 Not Found` döner.

Bu durum DELETE işleminin idempotent olmadığı anlamına gelmez. Idempotent olma, yanıt kodlarının aynı olması değil, işlemin tekrar edilmesinin sunucudaki son durumu değiştirmemesi anlamına gelir. İlk silme işleminden sonra kayıt zaten silinmiştir; ikinci istek de veritabanındaki durumu değiştirmez.

### 5. AsNoTracking kullanmama nedeni

PUT ve DELETE işlemlerinde kayıt üzerinde değişiklik yapıp bu değişiklikleri veritabanına kaydettiğimiz için EF Core'un nesneyi takip etmesine ihtiyaç duyarız. Bu nedenle `AsNoTracking()` kullanmadık.

## Ödev 7 — Filtreleme, Sıralama ve Sayfalama

### 1. FromQuery kullanımı

`[FromQuery]` kullanmadan yaptığım denemede GET isteği beklediğim şekilde query parametrelerini modele bağlamadı. `[ApiController]`, karmaşık türleri body üzerinden bağlamaya çalıştığı için uygun olmayan body/content type durumunda 415 hatası oluştu. `[FromQuery]` ekleyerek parametrelerin URL üzerinden alınmasını sağladım.

### 2. Hatalı tarih ve kişi sayısı

`?bookingDate=abc` ve `?minAttendees=abc` isteklerinde hata anahtarları sırasıyla `bookingDate` ve `minAttendees` oldu.

Body üzerinden gönderilen JSON verilerinde ise anahtarlar `$.bookingDate` gibi JSON yolu biçiminde gösterilebilir. Aradaki fark, birinin query string üzerinden, diğerinin JSON body üzerinden bağlanmasından kaynaklanır.

### 3. Sayfalama ve sıralama doğrulaması

`page=0` isteğinde `page`, `pageSize=51` isteğinde `pageSize`, `sort=ad` isteğinde ise `sort` anahtarıyla hata oluştu.

Bu hatalar model binding ve Data Annotations doğrulama katmanında oluştuğu için hata anahtarları query parametrelerinin adları şeklindedir.

### 4. page=99 neden 404 değil?

İstenen sayfa mevcut olmasa bile endpoint ve istek geçerlidir. Bu nedenle 404 yerine 200 döndürülür ve `items` boş liste olur.

## Ödev 8 — Çakışma Kuralı: 409 Conflict

### 1. Neden bu kural BookingRequest attribute'larıyla yazılamaz?

Birincisi, Data Annotations attribute'ları gelen isteğin kendi alanlarını kontrol etmek için uygundur. Ancak rezervasyon çakışması kontrolünde birden fazla alanı birlikte değerlendirmemiz gerekir.

İkincisi, çakışma olup olmadığını anlayabilmek için veritabanındaki diğer rezervasyonları sorgulamamız gerekir. BookingRequest tek başına veritabanındaki kayıtları kontrol edemez.

### 2. İki istemci aynı anda aynı odayı ayırtırsa kontrol yeterli olur mu?

Tek başına yeterli olmayabilir. İki istemci aynı anda rezervasyon gönderebilir ve ikisi de diğer rezervasyon henüz veritabanına kaydedilmediği için çakışma olmadığını görebilir. Böylece ikisi de rezervasyon oluşturabilir. Bu nedenle ileride veritabanı seviyesinde ek güvenlik önlemlerine ihtiyaç duyulabilir.

### 3. Bu kural hangi katmana taşınmalı?

Bu kuralın ilerleyen modüllerde iş mantığının bulunduğu Service katmanına taşınmasını bekliyorum. Böylece controller yalnızca HTTP isteklerini yönetir, rezervasyon kuralları ise ayrı bir katmanda tutulur.

# ÖDEV 10 — Hata Avı (Kod Yok)

## Durum 1 — Her POST isteği 500 dönüyor

**1. Belirti:**

POST istekleri `500 Internal Server Error` döndürüyor. Ancak verilen kod parçası tek başına her POST isteğinin neden 500 döndürdüğünü kesin olarak açıklamaya yetmez.

**2. Katman:**

Validation / Veritabanı

**3. Düzeltme:**

Record tipinde doğrulama metadata'sının constructor parametrelerine uygulanması gerekir; `property:` ile özelliklere yerleştirilen doğrulama nitelikleri beklenen model doğrulamasını sağlamayabilir. Ayrıca 500 hatasının kesin nedeni için sunucu logları ve exception incelenmelidir.

---

## Durum 2 — GET /api/bookings/abc isteği 404 yerine 400 dönüyor

**1. Belirti:**

`400 Bad Request` döner ve `errors` içerisinde `id` anahtarı bulunur. Çünkü `abc` değeri integer türündeki id parametresine dönüştürülemez.

**2. Katman:**

Binding

**3. Düzeltme:**

Route parametresine `int` constraint eklenmelidir. Böylece sayısal olmayan bir ID isteği action'a ulaşmadan `404 Not Found` döner.

---

## Durum 3 — POST başarılı ama 200 OK dönüyor ve Location header bulunmuyor

**1. Belirti:**

`200 OK` döner. Yanıtta oluşturulan kaynağın adresini belirten `Location` header bulunmaz.

**2. Katman:**

Action

**3. Düzeltme:**

Yeni kaynak oluşturulduğunda `Ok()` yerine `CreatedAtAction()` kullanılmalı ve oluşturulan kaynağın adresi belirtilmelidir.

---

## Durum 4 — POST 201 dönüyor ama Location /api/bookings/0 gösteriyor

**1. Belirti:**

POST isteği `201 Created` döner ancak `Location` adresinde ID değeri 0 görünür. Veritabanında oluşturulan kaydın gerçek ID'si 4 olduğundan `/api/bookings/4` adresi doğru kaydı göstermelidir.

**2. Katman:**

Action / Veritabanı

**3. Düzeltme:**

`CreatedAtAction()` çağrılmadan önce `SaveChangesAsync()` çalıştırılmalı ve veritabanının oluşturduğu gerçek ID kullanılmalıdır.

---

## Durum 5 — İstemci createdAt göndererek geçmiş tarihli kayıt oluşturabiliyor, id: 500 gönderince 500 alıyor

**1. Belirti:**

İstemcinin gönderdiği `createdAt` değeri kabul edilerek geçmiş tarihli kayıt oluşturulabilir. `id: 500` gönderildiğinde ise veritabanının identity alanına açık değer ekleme girişimi nedeniyle `500 Internal Server Error` oluşabilir.

**2. Katman:**

Binding / Veritabanı

**3. Düzeltme:**

Veritabanı entity'si doğrudan request olarak kullanılmamalı, ayrı bir Request DTO oluşturulmalı ve ID ile CreatedAt gibi sistem alanları sunucu tarafından atanmalıdır.

---

## Durum 6 — GET /api/bookings?page=2 isteği 415 dönüyor

**1. Belirti:**

`415 Unsupported Media Type` döner. GET isteğindeki BookingFilter parametresi body üzerinden okunmaya çalışılıyor olabilir.

**2. Katman:**

Binding

**3. Düzeltme:**

GET isteğinde filtre parametresi `[FromQuery]` ile işaretlenerek query string üzerinden alınmalıdır.

---

## Durum 7 — bookingDate gönderilmediğinde veritabanına 0001-01-01 yazılıyor

**1. Belirti:**

POST isteği `201 Created` döner ve veritabanına `0001-01-01` tarihi kaydedilir. Çünkü DateOnly değer tipinin varsayılan değeri budur.

**2. Katman:**

Binding / Validation

**3. Düzeltme:**

BookingDate nullable yapılmalı ve zorunluluk doğrulaması uygulanarak istemcinin tarih göndermesi sağlanmalıdır.

---

## Durum 8 — xx A-101 yy değeri oda kodu deseninden geçiyor

**1. Belirti:**

Geçersiz oda kodu olmasına rağmen regex eşleşmesi bulunduğu için değer doğrulamadan geçebilir ve POST isteği başarılı olabilir.

**2. Katman:**

Validation

**3. Düzeltme:**

Regex deseninin başına `^`, sonuna `$` eklenerek tüm metnin belirtilen formata uyması zorunlu hale getirilmelidir.

---

## Durum 9 — attendeeCount: 0 ve endTime < startTime gönderildiğinde yalnızca kişi sayısı hatası geliyor. API bozuk mu?

**1. Belirti:**

İlk istekte `400 Bad Request` döner ve yalnızca attendeeCount hatası görünür. Kişi sayısı düzeltildiğinde bu defa saat aralığı hatası ortaya çıkar.

**2. Katman:**

Validation / Action

**3. Açıklama:**

Hayır, API bozuk değildir. Bu beklenen bir doğrulama sıralamasıdır. Öncelikle model üzerindeki Data Annotation doğrulamaları çalışır. `attendeeCount: 0` değeri `[Range]` doğrulamasını geçemediğinde `[ApiController]` otomatik olarak 400 döndürür ve action metodu çalıştırılmaz. Dolayısıyla action içerisindeki saat kontrolüne henüz ulaşılmaz. Kişi sayısı düzeltildiğinde model doğrulaması başarılı olur ve action çalışarak saat aralığı hatasını tespit eder.

---

## Genel Sonuç

Bu ödevde API geliştirme sırasında karşılaşılabilecek farklı hata türleri incelenmiştir.

Özellikle şu konular üzerinde durulmuştur:

- Routing ve route constraint kullanımı
- Model Binding ve veri dönüşümleri
- Data Annotation ve otomatik validation
- Action içerisinde iş kurallarının kontrol edilmesi
- Entity ile Request DTO arasındaki fark
- Veritabanı kayıt işlemleri ve identity alanları
- GET isteklerinde query parametrelerinin kullanılması
- HTTP status code ve Location header davranışları

**Önemli çıkarım:** Bir API hatasını çözebilmek için yalnızca dönen HTTP durum koduna bakmak yeterli değildir. Hatanın hangi katmanda meydana geldiğini belirlemek, doğru çözümü bulmanın ilk adımıdır.

# Ödev 12 – Notlarım

## 1. Projenin amacı

Bu projede ekipmanların ödünç verilmesini yönetmek için ASP.NET Core Web API geliştirdim. API; ödünç verme kayıtlarının oluşturulmasını, listelenmesini, filtrelenmesini, güncellenmesini ve silinmesini sağlar. Aynı ekipmanın çakışan tarih aralıklarında tekrar ödünç verilmesini engelleyen veritabanı destekli bir iş kuralı da içerir.

## 2. Kullanılan teknolojiler

- C#
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core 10.0.15
- SQL Server
- Code First ve EF Core Migrations
- Scalar / OpenAPI

## 3. API uç noktaları

| Metot | Rota | Açıklama |
|---|---|---|
| GET | `/api/EquipmentLoans` | Sayfalı, filtreli ve sıralı liste |
| GET | `/api/EquipmentLoans/{id}` | ID ile tek kayıt |
| POST | `/api/EquipmentLoans` | Yeni ödünç verme kaydı |
| PUT | `/api/EquipmentLoans/{id}` | Kayıt güncelleme |
| DELETE | `/api/EquipmentLoans/{id}` | Kayıt silme |

POST isteğinde `X-Loan-Channel` header bilgisi alınır.

## 4. Entity ve DTO yaklaşımı

`EquipmentLoan` veritabanında saklanan entity sınıfıdır. İstemciden gelen veriler `EquipmentLoanRequest` record DTO'su ile alınır. İstemciye döndürülen veriler `EquipmentLoanResponse` record DTO'su üzerinden sunulur.

Request DTO üzerinde DataAnnotations kullanılmıştır. `EquipmentCode` alanı `init` accessor içinde Trim ve büyük harfe dönüştürülür. `Purpose` alanı boşluklardan oluşuyorsa `null` olarak normalize edilir.

`Id`, `CreatedAt` ve `IsReturned` alanları istemciden alınmaz; sunucu/entity tarafında yönetilir.

## 5. Validation ile iş kuralı arasındaki fark

| Validation | İş kuralı |
|---|---|
| Gelen isteğin alan ve değerlerinin biçim ve sınırlar bakımından geçerli olup olmadığını kontrol eder. | İstek geçerli olsa bile mevcut sistem/veritabanı durumuna göre işlemin yapılıp yapılamayacağını kontrol eder. |
| `Quantity` 1–5 arasında olmalıdır. | Aynı ekipman için çakışan tarih aralığında ikinci aktif kayıt oluşturulamaz. |
| `EquipmentCode`, CAM-001 biçiminde olmalıdır. | Ekipmanın istenen tarihlerde başka bir ödünç verme kaydında bulunmaması gerekir. |
| Hatalı istek 400 Bad Request üretir. | Çakışma 409 Conflict üretir. |

`ReturnDate` değerinin `BorrowDate` sonrasında olması istek doğrulamasıdır. Başka bir kayıtla tarih aralığının çakışması ise veritabanındaki mevcut kayıtların kontrolünü gerektirdiğinden iş kuralıdır.

## 6. Migration açıklaması

Code First yaklaşımı kullanılmıştır. Entity değişiklikleri EF Core migration dosyalarıyla veritabanına aktarılmıştır.

| Migration | Açıklama |
|---|---|
| `InitialCreate` | İlk `EquipmentLoans` tablosunun ve başlangıç şemasının oluşturulması |
| `AddIsReturned` | Ekipmanın iade durumunu takip etmek için `IsReturned` alanının sonradan eklenmesi |

`dotnet ef migrations list` komutunun çıktısında aşağıdaki iki migration görülmüştür:

- `20261207161611_InitialCreate`
- `20261207161939_AddIsReturned`

## 7. Ödev 1 konularına uyarlanmış değerlendirme soruları

> Ödev 1'in 12 soruluk orijinal metni bu çalışma sırasında erişilebilir olmadığından aşağıdaki beş soru, projenin kavramlarını açıklamak üzere uyarlanmıştır; birebir alıntı değildir.

### Soru 1 – Entity ile DTO arasındaki fark nedir?

Entity, veritabanında saklanan yapıyı temsil eder. DTO ise API ile istemci arasında taşınacak veriyi belirler. Request DTO kullanılması, istemcinin `Id` ve `CreatedAt` gibi sunucu tarafından yönetilen alanları doğrudan belirlemesini engeller.

### Soru 2 – Neden asenkron veritabanı metotları kullanıldı?

Veritabanı işlemleri sırasında uygulama iş parçacığının gereksiz yere beklemesini azaltmak ve eşzamanlı istekleri daha verimli işleyebilmek için `ToListAsync`, `FirstOrDefaultAsync`, `AnyAsync` ve `SaveChangesAsync` kullanılmıştır.

### Soru 3 – AsNoTracking ne işe yarar?

Sadece okuma amacıyla yapılan sorgularda EF Core'un entity değişikliklerini takip etmesine gerek yoktur. `AsNoTracking`, bu takip maliyetini azaltır. Bu nedenle GET sorgularında kullanılmıştır.

### Soru 4 – CreatedAtAction neden kullanıldı?

POST işlemi başarılı olduğunda `201 Created` yanıtı döndürmek ve oluşturulan kaynağın GET endpoint'ine yönlendiren `Location` bilgisini üretmek için kullanılmıştır.

### Soru 5 – 400 Bad Request ile 409 Conflict arasındaki fark nedir?

400, istemcinin gönderdiği isteğin doğrulama kurallarına uymadığını belirtir. 409 ise istek biçim olarak geçerli olsa bile mevcut veritabanı durumu nedeniyle işlemin yapılamadığını belirtir. Bu projede hatalı tarih sırası 400, aynı ekipman için tarih çakışması 409 üretir.

## 8. Geliştirme sırasında tespit edilen ve düzeltilen problemler

### Problem 1 – POST tarih çakışma kontrolü

**Belirti:** Yeni kayıt oluşturulurken mevcut kaydın tarih aralığı ile yeni isteğin tarih aralığı doğru karşılaştırılmıyordu.

**Neden:** İlk kontrolde mevcut kaydın başlangıç ve bitiş tarihleri, yeni isteğin yalnızca `BorrowDate` değeriyle karşılaştırılmıştı.

**Düzeltme:** İki tarih aralığının kesişim kontrolü aşağıdaki mantıkla düzenlendi:

```csharp
e.BorrowDate <= request.ReturnDate!.Value &&
e.ReturnDate >= request.BorrowDate!.Value
```

Böylece iki tarih aralığının kesişmesi doğru şekilde kontrol edilir.

### Problem 2 – Response DTO'da iade durumu alanının eksik olması

**Belirti:** Entity üzerinde bulunan `IsReturned` alanı API yanıtında gösterilmiyordu.

**Neden:** `EquipmentLoanResponse` record DTO'sunda bu alan ve `From` eşlemesindeki karşılığı başlangıçta bulunmuyordu.

**Düzeltme:** Response DTO'ya `bool IsReturned` alanı eklenmeli ve `From` metodunda `loan.IsReturned` ile eşleştirilmelidir. **Teslimden önce bu değişikliğin kaynak kodda gerçekten yapıldığını doğrula.**

## 9. Uygulamayı çalıştırma

```bash
dotnet restore
dotnet ef database update
dotnet run
```

Scalar arayüzü yerel uygulama adresinin `/scalar` yolundan açılır.

## 10. Teslim öncesi kontrol listesi

- [ ] `Models/EquipmentLoan.cs`
- [ ] `DTOs/EquipmentLoanRequest.cs`
- [ ] `DTOs/EquipmentLoanResponse.cs`
- [ ] `Data/AppDbContext.cs`
- [ ] `Controllers/EquipmentLoansController.cs`
- [ ] `Migrations/` klasöründe en az iki migration
- [ ] `TestMatrisi.md`
- [ ] `Notlarim.md`
- [ ] `appsettings.json` içindeki gerçek parola ve gizli bağlantı bilgileri teslimden önce temizlenmiş veya güvenli yapılandırmaya taşınmış olmalı.

## 11. Son değerlendirme

Bu çalışma ile ASP.NET Core Web API'de CRUD işlemleri, DTO kullanımı, model binding, DataAnnotations doğrulaması, özel tarih kontrolü, header üzerinden veri alma, EF Core Code First migration, sayfalama, filtreleme, sıralama ve veritabanına bağlı 409 Conflict iş kuralı uygulanmıştır.
