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