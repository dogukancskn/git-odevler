# ASP.NET Core Web API – 12 Soru ve Cevap

## 1. Singleton, Scoped ve Transient arasındaki fark nedir? DbContext neden Scoped kullanılır?

- **Singleton:** Uygulama boyunca tek nesne oluşturulur.
- **Scoped:** Her HTTP isteği için bir nesne oluşturulur.
- **Transient:** Her istendiğinde yeni nesne oluşturulur.

DbContext thread-safe olmadığı ve istek bazlı çalışması gerektiği için Scoped kaydedilir. Singleton bir servisin Scoped servise bağımlı olması yaşam süresi sorununa yol açar. Buna Captive Dependency denir.

## 2. Bellekte List tutan bir sınıf Scoped olursa ne olur? Singleton olunca ne değişir?

Scoped olduğunda her HTTP isteğinde yeni nesne oluşturulur. Bu nedenle POST ile eklenen kayıt sonraki GET isteğinde kaybolur. Singleton kullanılırsa aynı List bütün isteklerde korunur.

Ancak uygulama yeniden başlatıldığında veriler silinir ve eş zamanlı işlemlerde veri tutarsızlığı oluşabilir.

## 3. Interface kullanmanın faydası nedir?

Interface, somut sınıfa bağımlılığı azaltır ve esneklik sağlar. Örneğin bellekten veritabanına geçerken yalnızca Repository implementasyonu ve DI kaydı değiştirilir. Controller ve Service değişmeden kalabilir.

## 4. Controller, Service ve Repository'nin görevleri nelerdir?

- **Controller:** HTTP isteklerini ve yanıtlarını yönetir.
- **Service:** İş kurallarını yönetir.
- **Repository:** Veritabanı işlemlerini yönetir.

(a) 409 status code: Controller.

(b) En fazla 3 açık talep kuralı: Service.

(c) Kullanıcıya ait talepleri filtreleme: Repository.

(d) Token'dan kullanıcı Id'sini okuma: Controller veya HTTP katmanı.

Service'in HttpContext'e bağımlı olmaması, HTTP'den bağımsız, test edilebilir ve yeniden kullanılabilir olmasını sağlar.

## 5. Service iş kuralı bozulduğunda Controller'a nasıl haber verir?

Üç yöntem vardır:

- **Exception:** Hata fırlatılır. Merkezi hata yönetimi kolaydır ancak beklenen durumlarda fazla kullanılması önerilmez.
- **Null:** Basittir ancak hatanın nedenini anlamak zordur.
- **Result nesnesi:** Başarı, hata mesajı ve veri birlikte döndürülür. Daha kontrollü ve anlaşılırdır.

Ben Result nesnesini tercih ederim. Çünkü beklenen iş hatalarını kolayca yönetebilirim. `catch (Exception)` bütün hataları yakalayarak gerçek hata nedenini gizleyebilir.

## 6. Dış servisler neden interface arkasına konur?

Dış servislerin interface arkasında olması sağlayıcı değiştirmeyi ve test etmeyi kolaylaştırır. Yapay zekâ servisi hata verse bile temel işlem olan talep kaydı devam edebilir.

Sağlayıcı seçimi `appsettings.json` üzerinden yapılırsa kod değiştirmeden farklı sağlayıcılar kullanılabilir. API anahtarları güvenlik nedeniyle bu dosyada tutulmamalıdır. User Secrets, geliştirme ortamında gizli bilgileri kaynak kodundan ayrı saklamayı sağlar.

## 7. Authentication ve Authorization farkı nedir? 401 ve 403 ne anlama gelir?

- **Authentication:** Kullanıcının kim olduğunu doğrular.
- **Authorization:** Kullanıcının hangi işlemleri yapabileceğini belirler.
- **401:** Kullanıcı doğrulanamamıştır. Örneğin geçersiz JWT token.
- **403:** Kullanıcı doğrulanmıştır ancak yetkisi yoktur. Örneğin Agent kullanıcısının Admin endpoint'ine erişmesi.

## 8. JWT neden şifreli değildir? Payload değiştirilirse ne olur?

JWT üç bölümden oluşur: Header, Payload ve Signature. Payload Base64Url ile kodlanır, şifrelenmez. Bu nedenle parola ve kredi kartı gibi hassas bilgiler JWT içerisinde tutulmamalıdır.

Saldırgan Payload içerisindeki role değerini Admin yaparsa imza doğrulaması başarısız olur. Çünkü Signature değişikliği tespit eder ve token reddedilir.

## 9. Identity neden parolaları hash'ler?

Hash tek yönlüdür, orijinal parolaya geri dönüştürülmesi amaçlanmaz. Şifreleme ise anahtar kullanılarak çözülebilir. Identity parolaları güvenli hash algoritmaları ve salt kullanarak saklar.

Login işleminde e-posta bulunamadığında ve parola yanlış olduğunda aynı hata mesajı döndürülür. Böylece saldırgan sistemde hangi e-posta adreslerinin kayıtlı olduğunu öğrenemez. Buna User Enumeration denir.

## 10. Register isteğinde kullanıcı kendi rolünü gönderebilseydi ne olurdu?

Saldırgan kayıt sırasında role değerini Admin yaparak yönetici yetkisi elde edebilirdi. Bu güvenlik açığı Privilege Escalation olarak adlandırılır.

Kullanıcının rolünü istemci değil, backend belirlemelidir. Yeni kayıt olan kullanıcılara varsayılan olarak User rolü atanmalıdır.

## 11. Authorize Roles ve Authorize Policy arasındaki fark nedir?

`[Authorize(Roles = "Admin,Agent")]` doğrudan rol kontrolü yapar.

`[Authorize(Policy = "CanManageTickets")]` ise rol, claim ve farklı koşulları bir arada kontrol edebilir.

Basit yetkilendirmede Roles, karmaşık yetkilendirmede Policy tercih edilir.

`UseAuthentication()` önce çalışarak kullanıcının kimliğini doğrular. `UseAuthorization()` ardından kullanıcının erişim yetkisini kontrol eder. Bu nedenle sıralama önemlidir.

## 12. MVC ile Web API arasındaki farklar nelerdir?

**a) Controller ve ControllerBase:** Controller View desteği sunar. ControllerBase temel HTTP işlemlerini sağlar ve Web API'de kullanılır.

**b) View(model) ve Ok(model):** View(model) HTML sayfası oluşturur. Ok(model) HTTP 200 durum koduyla genellikle JSON veri döndürür.

**c) MVC ve API rotaları:** `{controller=Home}/{action=Index}/{id?}` geleneksel MVC rotasıdır. `[Route("api/[controller]")]` ise Attribute Routing kullanarak API endpoint'lerini tanımlar.

**d) HTML Encode:** Razor'da `@Model.Title` varsayılan olarak HTML Encode edilir. Kullanıcıdan gelen zararlı HTML ve JavaScript kodlarının çalışmasını engelleyerek XSS saldırılarına karşı koruma sağlar.


# Ödev 3 – Repository ve Service Layer

## 1. Repository Lifetime Deneyleri

### Singleton
- POST sonrası GET sonucu:
- Açıklama:

### Scoped
- POST sonrası GET sonucu:
- Açıklama:

### Transient
- POST sonrası GET sonucu:
- Açıklama:

## 2. Service Lifetime Deneyi

Repository Singleton ve TicketService Singleton olduğunda:
- Hata oluştu mu?
- Neden?

## 3. Eksik Dependency Injection Kayıtları

### ITicketRepository kaydı kaldırıldığında
- Hata ne zaman oluştu?
- Hata mesajı:

### TicketService kaydı kaldırıldığında
- Hata ne zaman oluştu?
- Hata mesajı:

## 4. Thread Safety

InMemoryTicketRepository Singleton olarak kullanıldığında
List<Ticket> üzerinde eş zamanlı işlemler gerçekleşebilir.

List<Ticket> thread-safe değildir. Gerçek bir uygulamada
eş zamanlı erişimi kontrol etmek için lock veya thread-safe
bir koleksiyon kullanılmalıdır.

## 5. Validasyon ve İş Kuralları

Aynı başlıkta açık talep oluşturma kuralı
CreateTicketRequest içerisinde değil, TicketService
içerisinde kontrol edilmelidir.

Çünkü bu kural yalnızca gönderilen verinin biçimiyle
ilgili değildir; mevcut kayıtların durumuna ve kullanıcıya
bağlı bir iş kuralıdır.


# Ödev 4 – EF Core Repository ve Durum Makinesi

## 1. EF Core Repository

### AsNoTracking Kullanımı

GetAllAsync metodunda AsNoTracking kullandım.

Çünkü listeleme işleminde kayıtları yalnızca okumak istiyorum.
Bu kayıtlar üzerinde değişiklik yapmayacağım. AsNoTracking,
EF Core'un entity takibi yapmasını önleyerek performans avantajı sağlar.

### GetByIdAsync – Tracked veya NoTracking?

GetByIdAsync metodunda takipli (tracked) sorgu kullandım.

Çünkü durum güncelleme işleminde kaydı ID üzerinden getiriyorum.
Ardından Ticket nesnesinin Status ve ClosedAt alanlarını değiştiriyorum.

EF Core değişiklikleri takip ettiği için SaveChangesAsync
çağrıldığında değişiklikleri algılayıp veritabanına kaydediyor.

### Büyük/Küçük Harf Duyarsızlığı

ExistsOpenWithTitleAsync metodunda karşılaştırmayı doğrudan
LINQ sorgusu içerisinde yaptım.

SQL Server'ın yaygın varsayılan collation ayarı
case-insensitive (CI) olduğu için büyük ve küçük harfler
eşit kabul edilebilir.

Örneğin "Internet" ve "internet" aynı kabul edilir.

Bu nedenle ToLower() kullanmak zorunda değilim.
Ancak bu davranış veritabanının veya sütunun collation
ayarına bağlıdır. Case-sensitive bir collation kullanılırsa
karşılaştırma davranışı değişebilir.

## 2. Repository Değişimi

Ödev 3'te InMemoryTicketRepository kullanıyordum.

Ödev 4'te EFCoreTicketRepository sınıfını oluşturarak
SQL Server üzerinden veri erişimini sağladım.

Program.cs içerisinde Repository kaydını değiştirdim:

InMemoryTicketRepository yerine EFCoreTicketRepository
Scoped olarak kaydedildi.

TicketService ve TicketsController dosyalarında
repository değişimi sırasında herhangi bir değişiklik yapmadım.

Çünkü her iki katman da ITicketRepository arayüzü üzerinden
çalışmaktadır.

Durum makinesi eklendikten sonra TicketService ve
TicketsController dosyaları yeni işlevler nedeniyle değiştirildi.

## 3. TicketService Singleton Deneyi

TicketService yaşam süresini geçici olarak Singleton yaptım.

Kullanılan kayıt:

builder.Services.AddSingleton<TicketService>();

Uygulama başlatıldığında hata oluştu.

Hata mesajının ilk satırı:

[Buraya kendi terminalindeki hata mesajının ilk satırını ekle.]

Ödev 3'te hata oluşmamıştı çünkü InMemoryTicketRepository
de Singleton olarak kaydedilmişti.

Ödev 4'te EFCoreTicketRepository Scoped olarak kaydedildi.
Singleton olan TicketService, Scoped bir servisi bağımlılık
olarak alamaz.

Bu nedenle TicketService tekrar Scoped olarak kaydedildi.

## 4. HTTP 400 ve HTTP 409 Farkı

Geçersiz bir durum değeri gönderildiğinde örneğin:

{
    "status": "Banana"
}

UpdateTicketStatusRequest içerisindeki RegularExpression
validasyonu başarısız olur.

[ApiController] sayesinde model doğrulaması otomatik yapılır
ve HTTP 400 Bad Request döndürülür.

Ancak Open durumundan doğrudan Closed durumuna geçmek gibi
iş kurallarına aykırı bir işlemde InvalidStatusTransitionException
fırlatılır.

Controller bu exception'ı yakalayarak HTTP 409 Conflict
ve ProblemDetails yanıtı döndürür.

400, gönderilen verinin geçersiz olduğunu;
409 ise isteğin mevcut kaynak durumuyla çakıştığını belirtir.

## 5. Eş Zamanlı Güncelleme

İki Agent aynı anda aynı Ticket kaydını InProgress
durumuna geçirmek isterse her iki istek de başlangıçta
Open durumunu okuyabilir.

İki istek de geçişi geçerli kabul edebilir.

Veritabanında eş zamanlı güncelleme kontrolü bulunmadığı
için son kaydeden işlem önceki değişikliği ezebilir.

Bu problemi çözmek için ileride optimistic concurrency
veya concurrency token kullanılabilir.

## 6. UpdateStatusAsync ve Kullanıcı Rolü

UpdateStatusAsync metoduna userRole parametresi ekledim.

Bu parametre ileride kullanıcı rolüne göre durum değiştirme
yetkisini kontrol etmek için kullanılacaktır.

Ödev 7'de Customer kullanıcısının kendi talebini
doğrudan kapatabilmesi gibi yetkilendirme kuralları eklenecektir.

# Ödev 5 – Dış Servis Soyutlaması: Öncelik Önerisi

## 1. Üç sağlayıcının test edilmesi

### Soru:
Üç sağlayıcıyı da sırayla deneyin. `"Sunucu çöktü, acil destek"` başlığı ile gönderdiğiniz talebin `priority` değerini yazın. Failing iken `201` mı geldi? Log satırını yapıştırın.

### Cevap:

**KeywordPrioritySuggestionService:**

`PrioritySuggester` değeri `Keyword` olarak ayarlandı. Talep başlığında ve açıklamasında acil durum belirten kelimeler bulunduğu için servis `high` önceliğini döndürdü.

Sonuç: `201 Created`

Dönen priority: `high`

**FakePrioritySuggestionService:**

`PrioritySuggester` değeri `Fake` olarak ayarlandı. Fake servis, talep içeriğini analiz etmeden her zaman `normal` değerini döndürdü.

Sonuç: `201 Created`

Dönen priority: `normal`

**FailingPrioritySuggestionService:**

`PrioritySuggester` değeri `Failing` olarak ayarlandı. Servis `PrioritySuggestionException` fırlattı. Ancak TicketService içerisindeki try-catch bloğu hatayı yakaladı, önceliği `normal` olarak belirledi ve talep oluşturma işlemine devam etti.

Sonuç: `201 Created`

Dönen priority: `normal`

Log mesajı:

```text
Öncelik öneri servisi başarısız oldu. Normal öncelik kullanılacak.
```

## 2. İstemcinin priority göndermesi

### Soru:
`priority: "high"` gönderip öneri servisini `Failing` yaptığınızda log yazıldı mı? Neden?

### Cevap:

Hayır, log yazılmadı. Çünkü TicketService içerisindeki CreateAsync metodunda öncelikle istemcinin priority gönderip göndermediği kontrol edilir.

İstemci bir priority değeri gönderirse bu değer doğrudan kullanılır ve öneri servisi çağrılmaz. Bu nedenle Failing servisi çalışmaz, herhangi bir exception oluşmaz ve LogWarning yazılmaz.

## 3. Servis yaşam süresi

### Soru:
`IPrioritySuggestionService`'i Singleton, Scoped ya da Transient kaydetmek sonucu değiştirir mi? Hangisini seçtiniz ve neden? (Durumsuz (stateless) bir servisin ömrü ne olmalı?)

### Cevap:

Bu projedeki üç sağlayıcı da stateless olduğu için Singleton, Scoped veya Transient kullanılması normal çalışma koşullarında döndürülen öncelik sonucunu değiştirmez.

Ben Singleton yaşam süresini tercih ettim. Çünkü servisler herhangi bir kullanıcıya ait veri veya değişken durum tutmuyor. Her istek için yeniden nesne oluşturulmasına gerek yoktur.

Stateless servislerde Singleton genellikle uygun bir tercihtir. Ancak servise ileride Scoped bir bağımlılık eklenirse yaşam süresi yeniden değerlendirilmelidir.

## 4. HttpClient kullanımı

### Soru:
Gerçek bir sağlayıcı (HTTP ile çağrılan) yazsaydınız `new HttpClient()` yerine `AddHttpClient<T>` neden kullanılırdı?

### Cevap:

`AddHttpClient<T>` HTTP bağlantılarının yönetimini ve bağlantı havuzunun verimli kullanılmasını sağlar. Her istekte `new HttpClient()` oluşturmak gereksiz kaynak tüketimine ve socket sorunlarına neden olabilir.

## 5. API anahtarının saklanması

### Soru:
API anahtarını nereden okurdunuz?

### Cevap:

API anahtarını doğrudan kaynak kod içerisine veya GitHub'a yüklenen appsettings.json dosyasına yazmazdım. Development ortamında User Secrets, production ortamında ise Environment Variables veya Azure Key Vault gibi güvenli secret yönetim sistemlerini kullanırdım.

## 6. Program.cs seçim mantığı

### Soru:
Program.cs şişmesin. Seçim mantığı 15 satırı geçiyorsa neyi nereye taşıyacağınızı açıklayın.

### Cevap:

Sağlayıcı seçimini Program.cs içerisinde switch-case ile gerçekleştirdim. Bu mantık büyürse ayrı bir DependencyInjection veya ServiceRegistration extension sınıfına taşıyabilirim.

Böylece Program.cs içerisindeki servis kayıtları daha düzenli hale gelir ve sağlayıcı seçimi ayrı bir sorumluluk olarak yönetilir.

# Ödev 6 – Identity ve JWT Değerlendirme

### 1. JWT payload içerisinde hangi claim'ler bulunmaktadır? Kullanıcının parolası token içerisinde yer alır mı?

JWT payload içerisinde `sub`, `email` ve rol claim'leri bulunmaktadır. Ayrıca `iss`, `aud` ve `exp` gibi token doğrulama bilgileri yer alır.

Kullanıcının parolası JWT içerisinde bulunmaz. Parola Identity tarafından hash'lenerek veritabanında saklanır ve token'a eklenmez.

### 2. JWT token'ın payload bölümündeki rol bilgisi değiştirilirse ne olur?

JWT'nin payload bölümü değiştirilirse token'ın imzası geçersiz hale gelir. Sunucu imza doğrulaması yaptığı için değiştirilmiş token'ı kabul etmez. Yetkilendirme gerektiren bir endpoint'e gönderildiğinde 401 Unauthorized yanıtı alınır.

### 3. Register isteğinde neden Role bilgisi alınmaz?

Kullanıcı kendi rolünü belirleyememelidir. Aksi durumda kötü niyetli bir kullanıcı kayıt sırasında kendisine Admin rolü verebilir. Kullanıcı rolleri sunucu tarafından belirlenmelidir. Normal kayıt işlemlerinde Customer rolü atanır.

### 4. Aynı e-posta adresiyle tekrar kayıt yapılırsa neden 409 Conflict döndürülür?

E-posta adresi zaten kayıtlı olduğu için yeni kayıt mevcut kaynakla çakışır. Bu nedenle 409 Conflict döndürülür.

### 5. ClockSkew nedir? Varsayılan değeri nedir?

ClockSkew, sunucu ve istemci saatleri arasındaki farklılıkları tolere etmek için kullanılan zaman esnekliğidir. Varsayılan değeri 5 dakikadır.

ClockSkew sıfır yapılmazsa token'ın sona erdiği zamandan sonraki birkaç dakika boyunca hâlâ geçerli kabul edilmesi mümkündür. Bu nedenle token süresinin dolduğu anı test ederken varsayılan tolerans yanıltıcı olabilir.

Projemizde `ClockSkew = TimeSpan.Zero` kullanılarak bu tolerans kaldırılmıştır.

### 6. Kullanıcının rolü Admin'den Agent'a değiştirilirse eski JWT token ne olur?

JWT stateless bir yapıya sahiptir. Token oluşturulduğu sıradaki rol bilgilerini taşır. Kullanıcının veritabanındaki rolü değişse bile eski token otomatik olarak güncellenmez.

Eski token süresi dolana kadar eski rol bilgisini taşımaya devam eder. Kullanıcı yeniden giriş yaparak yeni rol bilgilerini içeren bir token almalıdır.

### 7. JWT token neden 2 saat geçerlidir?

Token süresi `Jwt:ExpiryMinutes` ayarı üzerinden belirlenmektedir. Projemizde bu değer 120 dakika olarak ayarlanmıştır. Böylece oluşturulan token 2 saat sonra geçerliliğini kaybeder.