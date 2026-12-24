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

# ÖDEV 7 – Authorization: Rol, Policy ve Sahiplik

## 1. Ödevin Amacı

Bu ödevde JWT ile kimliği doğrulanan kullanıcıların hangi işlemleri yapabileceği belirlenmiştir.

Authentication, kullanıcının kim olduğunu doğrular. Authorization ise kullanıcının ilgili işlemi yapmaya yetkili olup olmadığını kontrol eder.

Projede üç farklı kullanıcı rolü bulunmaktadır:

- Admin
- Agent
- Customer

## 2. Policy Tanımları

Projede iki farklı yetkilendirme politikası oluşturulmuştur.

**CanManageTickets:** Agent ve Admin rollerindeki kullanıcıların destek taleplerini yönetmesine izin verir.

**CanDeleteTickets:** Yalnızca Admin rolündeki kullanıcıların destek taleplerini silmesine izin verir.

Policy kullanmanın amacı yetkilendirme kurallarını merkezi olarak yönetmek ve farklı endpoint'lerde tekrar kullanılabilir hale getirmektir.

## 3. Endpoint Yetkilendirmeleri

| Endpoint | Yetki |
|---|---|
| POST /api/auth/register | Anonim |
| POST /api/auth/login | Anonim |
| GET /api/tickets | Giriş yapmış herkes |
| GET /api/tickets/{id} | Giriş yapmış herkes |
| POST /api/tickets | Giriş yapmış herkes |
| PUT /api/tickets/{id}/assign | Agent ve Admin |
| PUT /api/tickets/{id}/status | Giriş yapmış herkes, iş kurallarına bağlı |
| DELETE /api/tickets/{id} | Yalnızca Admin |

TicketsController seviyesinde giriş yapma zorunluluğu getirilmiştir. Register ve Login işlemleri ise kullanıcıların henüz giriş yapmadan kullanabilmesi için anonim erişime açık tutulmuştur.

## 4. Kullanıcı ID'si ve Rol Bilgisinin Alınması

Giriş yapan kullanıcının ID ve rol bilgileri JWT üzerinden alınmaktadır.

Böylece önceki ödevlerde geçici olarak kullanılan demo-user değeri kaldırılmıştır.

Controller, kullanıcının kimlik ve rol bilgilerini alır. Daha sonra bu bilgileri Service katmanına basit parametreler şeklinde gönderir.

Service katmanına doğrudan ClaimsPrincipal gönderilmemiştir. Bunun nedeni Service katmanını HTTP ve ASP.NET Core kimlik doğrulama mekanizmasından bağımsız tutmaktır.

Bu yaklaşım katmanlı mimarinin sorumluluk ayrımına uygundur.

## 5. isStaff Parametresi

isStaff, kullanıcının destek ekibinde olup olmadığını belirten boolean bir değerdir.

- Customer için false.
- Agent için true.
- Admin için true.

Agent ve Admin tüm destek taleplerini görüntüleyebilir. Customer ise yalnızca kendi oluşturduğu destek taleplerini görüntüleyebilir.

Bu parametre sayesinde Service ve Repository katmanları kullanıcının destek ekibinde olup olmadığını anlayarak gerekli işlemleri gerçekleştirebilir.

## 6. Sahiplik Kontrolü

Ticket modelinde talebi oluşturan kullanıcı ve talebin atandığı kullanıcı birbirinden ayrı tutulmuştur.

- CreatedById: Talebi oluşturan kullanıcının ID değeridir.
- AssignedToId: Talebin atandığı kullanıcının ID değeridir.

Customer yalnızca kendi oluşturduğu talepleri görüntüleyebilir. Agent ve Admin ise bütün talepleri görüntüleyebilir.

Başka bir Customer'a ait talep görüntülenmek istendiğinde 404 Not Found döndürülür. Böylece talebin gerçekten var olup olmadığı yetkisiz kullanıcıya açıklanmaz.

Kullanıcının erişim hakkı olmadığı bilinen bir işlemde ise 403 Forbidden kullanılır.

## 7. Status Geçiş Kuralları

Destek taleplerinin durum değiştirme kuralları kullanıcı rollerine göre düzenlenmiştir.

**Agent ve Admin:**

- Open durumundaki talebi InProgress yapabilir.
- InProgress durumundaki talebi Closed yapabilir.

**Customer:**

- Kendi Open durumundaki talebini Closed yapabilir.
- Kendi InProgress durumundaki talebini Closed yapabilir.
- Başka bir kullanıcının talebini kapatamaz.
- Talebi InProgress durumuna getiremez.

Customer yetkisiz bir işlem yapmaya çalışırsa 403 Forbidden döndürülür.

Aynı durum tekrar gönderilirse veya geçersiz bir durum geçişi yapılırsa 409 Conflict döndürülür.

Talep kapatıldığında kapanış tarihi UTC olarak kaydedilir.

## 8. Assign İşlemi

Assign işlemi, destek talebinin bir Agent kullanıcısına atanmasını sağlar.

Bu işlem yalnızca Agent ve Admin tarafından gerçekleştirilebilir.

Atama sırasında öncelikle talebin varlığı kontrol edilir. Daha sonra atanacak kullanıcının veritabanında bulunup bulunmadığı ve Agent rolüne sahip olup olmadığı doğrulanır.

Atanacak kullanıcı bulunamazsa veya Agent rolünde değilse 400 Bad Request döndürülür.

Talep bulunamazsa 404 Not Found döndürülür.

Atama başarılı olduğunda 200 OK ve güncellenmiş TicketResponse döndürülür.

Atanacak kişinin Admin veya Customer olması kabul edilmez. Çünkü ödev gereği destek talepleri yalnızca Agent rolündeki kullanıcılara atanabilir.

## 9. Delete İşlemi

Destek talebi silme işlemi yalnızca Admin rolündeki kullanıcılar tarafından gerçekleştirilebilir.

Customer ve Agent kullanıcılarının silme yetkisi bulunmamaktadır.

Silme işlemi başarılı olduğunda 204 No Content yanıtı döndürülür. Talep bulunamazsa 404 Not Found döndürülür.

## 10. 401 ve 403 Arasındaki Fark

**401 Unauthorized:** Kullanıcının kimliği doğrulanamamıştır. Örneğin token gönderilmemesi veya geçersiz token kullanılması.

**403 Forbidden:** Kullanıcı sisteme giriş yapmıştır ancak gerçekleştirmek istediği işlem için yetkisi bulunmamaktadır.

### 401 Test İsteği

Authorization bilgisi gönderilmeden destek talepleri listeleme endpoint'ine istek gönderilir.

Beklenen yanıt:

- HTTP durum kodu: 401 Unauthorized
- WWW-Authenticate: Bearer

JWT Bearer kimlik doğrulaması başarısız olduğunda sunucu kimlik doğrulama challenge'ı oluşturur. Bu nedenle WWW-Authenticate başlığında Bearer değeri beklenir.

### 403 Test İsteği

Agent rolündeki kullanıcı, Admin'e özel destek talebi silme endpoint'ine istek gönderir.

Beklenen yanıt:

- HTTP durum kodu: 403 Forbidden
- WWW-Authenticate: Normal JWT Bearer davranışında bu yanıtta challenge başlığı bulunmaz.

Bunun nedeni kullanıcının kimliğinin doğrulanmış olması ancak işlem için yeterli yetkiye sahip olmamasıdır.

## 11. Fallback Policy Nedir?

Bir endpoint üzerinde yetkilendirme kuralı unutulursa ve fallback policy tanımlanmamışsa endpoint anonim erişime açık kalabilir.

Projede TicketsController seviyesinde giriş zorunluluğu bulunduğu için metot seviyesinde yetki kuralı unutulsa bile giriş yapmış kullanıcılar erişebilir.

Ancak Admin'e özel silme politikası kaldırılırsa Customer ve Agent kullanıcıları da silme endpoint'ine erişebilir.

Bunu önlemek için fallback policy kullanılabilir. Fallback policy, ayrıca bir yetkilendirme kuralı tanımlanmayan endpoint'lerde varsayılan olarak giriş yapma zorunluluğu getirir.

Register ve Login gibi anonim erişime açık olması gereken endpoint'lerde AllowAnonymous kullanılır.

## 12. Policy Kullanmanın Somut Faydası

Doğrudan rol kontrolü kullanmak da mümkündür. Ancak Policy kullanılması projede yetkilendirme kurallarının merkezi olarak yönetilmesini sağlar.

Örneğin destek taleplerini yönetme yetkisi birden fazla endpoint'te kullanılabilir. Bu kuralın değişmesi durumunda bütün endpoint'leri ayrı ayrı düzenlemek gerekmez.

Ayrıca ileride rol kontrolüne ek olarak kullanıcı hesabının aktif olması veya belirli bir claim değerine sahip olması gibi yeni koşullar eklenebilir.

Bu nedenle Policy kullanımı projenin büyümesi ve bakımının kolaylaşması açısından avantaj sağlar.

## 13. Filtreleme Neden Repository veya Service Katmanında Yapılmalıdır?

Customer kullanıcılarının yalnızca kendi taleplerini görüntüleyebilmesi için filtreleme veritabanı tarafında gerçekleştirilmelidir.

Bütün destek taleplerini önce veritabanından getirip daha sonra Controller içerisinde filtrelemek doğru bir yaklaşım değildir.

Bu yaklaşım gereksiz verilerin uygulamaya taşınmasına, daha fazla bellek kullanılmasına ve ağ üzerinden gereksiz veri aktarılmasına neden olur.

Filtrelemenin Repository veya Service katmanında yapılması sayesinde yalnızca gerekli kayıtlar veritabanından alınır.

Böylece performans artar, veri aktarımı azalır ve sahiplik kontrolü merkezi olarak uygulanır.

## 14. Status Endpoint'i Hata Kontrol Sırası

Status endpoint'inde hata kontrollerinin sırası önemlidir.

Mevcut uygulamadaki Controller ve Service akışına göre, Customer için erken yetki kontrolü Controller'dan kaldırıldıktan sonra beklenen sıra şöyledir:

1. 401 Unauthorized: Kullanıcının kimliği doğrulanamazsa.
2. 400 Bad Request: İstek gövdesindeki veriler geçersizse.
3. 404 Not Found: Destek talebi bulunamazsa.
4. 403 Forbidden: Kullanıcının talep üzerinde işlem yapma yetkisi yoksa.
5. 409 Conflict: Talep mevcut durumundan istenen duruma geçirilemiyorsa.

Authentication ve Authorization kontrolleri Controller Action metodundan önce gerçekleştirilir.

Ayrıca ApiController özelliği sayesinde model doğrulaması başarısız olduğunda Action metodu çalıştırılmadan otomatik olarak 400 Bad Request yanıtı döndürülür.

Talep bulunduktan sonra sahiplik ve rol kontrolleri yapılır. Son olarak durum geçişi doğrulanır.

## 15. Test Sonuçları

| Test | Beklenen sonuç | Gerçek sonuç |
|---|---|---|
| Token olmadan GET /api/tickets | 401 | Test edilecek |
| Customer kendi taleplerini listeler | 200 | Test edilecek |
| Agent tüm talepleri listeler | 200 | Test edilecek |
| Admin tüm talepleri listeler | 200 | Test edilecek |
| Customer başkasının talebini görüntüler | 404 | Test edilecek |
| Customer başkasının talebini günceller | 403 | Test edilecek |
| Customer InProgress yapmaya çalışır | 403 | Test edilecek |
| Customer kendi talebini Closed yapar | 200 | Test edilecek |
| Aynı talebi tekrar Closed yapar | 409 | Test edilecek |
| Agent talebi Agent'a atar | 200 | Test edilecek |
| Admin Customer'a atamaya çalışır | 400 | Test edilecek |
| Olmayan talebe atama yapılır | 404 | Test edilecek |
| Agent talep silmeye çalışır | 403 | Test edilecek |
| Admin talep siler | 204 | Test edilecek |

## 16. Genel Değerlendirme

Ödev 7 kapsamında projeye rol bazlı yetkilendirme, Policy kullanımı ve kullanıcı sahipliği kontrolleri eklenmiştir.

Böylece kullanıcıların yalnızca yetkili oldukları işlemleri gerçekleştirmesi sağlanmıştır. Customer, Agent ve Admin rollerinin sorumlulukları birbirinden ayrılmıştır.

Ayrıca Repository ve Service katmanlarında yapılan düzenlemelerle veri erişimi ve iş kuralları daha güvenli ve sürdürülebilir hale getirilmiştir.

# ÖDEV 9 – KnowledgeBaseMvc
## Test Sonuçları ve Teorik Sorular

---

## 1. Test Sonuçları

| No | İstek | Sonuç |
|---|---|---|
| 1 | `GET /` | Başarılı – Makale listesi açıldı. |
| 2 | `GET /articles` | Başarılı – Makale listesi açıldı. |
| 3 | `GET /articles/details/1` | Başarılı – Makale detay sayfası açıldı. |
| 4 | `GET /articles/details/999` | Başarılı – 404 Not Found döndü. |
| 5 | `GET /articles/details/abc` | Başarılı – Model Binding başarısız oldu, ID varsayılan olarak 0 kaldı ve 404 döndü. |
| 6 | `GET /articles/details` | Başarılı – ID verilmediği için varsayılan değer 0 oldu ve 404 döndü. |
| 7 | `GET /articles?categoryId=2` | Başarılı – Yalnızca 2 numaralı kategoriye ait makaleler listelendi. |
| 8 | `GET /articles?categoryId=abc` | Başarılı – Model Binding başarısız oldu, categoryId null kaldı ve bütün makaleler listelendi. |
| 9 | `GET /categories/details/1` | Başarılı – Network kategorisi ve makaleleri listelendi. |
| 10 | `GET /Articles/Details/1` | Başarılı – Makale detay sayfası açıldı. |
| 11 | `GET /foo/bar` | Başarılı – 404 Not Found döndü. |
| 12 | `POST /articles/details/1` | HTTP metodu kısıtlaması olmadığı için Details Action metoduna ulaşabilir. Sonuç, makalenin bulunup bulunmamasına göre değişir. |

---

## 2. Teorik Sorular ve Cevaplar

### Soru 1: `/articles/details/abc` isteği neden 400 Bad Request dönmedi?

Details metodunda `id` parametresi `int` türündedir. URL üzerinden gönderilen `abc` değeri integer türüne dönüştürülemediği için Model Binding işlemi başarısız olur.

Ancak klasik MVC Controller içerisinde Model Binding hatası oluşması otomatik olarak 400 Bad Request dönülmesini sağlamaz.

Non-nullable `int` parametresi varsayılan değer olan `0` değerini alır. Action metodu çalışmaya devam eder. ID değeri 0 olan makale bulunamadığı için `NotFound()` çağrılır ve 404 Not Found döner.

### Soru 2: `/articles?categoryId=abc` isteğinde neden bütün makaleler listelendi?

`categoryId` parametresi `int?` türündedir. Gönderilen `abc` değeri integer türüne dönüştürülemediği için Model Binding başarısız olur ve parametre `null` kalır.

Controller içerisindeki `categoryId.HasValue` kontrolü false döndürür. Bu nedenle `GetArticles()` metodu çalışır ve bütün makaleler listelenir.

### Soru 3: Web API Controller içerisinde `[ApiController]` kullanılsaydı ne olurdu? MVC ile aynı davranış mı gerçekleşirdi?

`[ApiController]` attribute'u kullanılan Web API Controller'larında geçersiz ModelState durumlarında otomatik olarak HTTP 400 Bad Request yanıtı döndürülür.

Klasik MVC Controller'larında bu otomatik davranış varsayılan olarak bulunmaz. ModelState hatalarını kontrol etmek ve uygun yanıtı döndürmek geliştiricinin sorumluluğundadır.

### Soru 4: Route tanımında `{id:int?}` kullanılsaydı ne değişirdi?

Mevcut route tanımımız:

`{controller=Articles}/{action=Index}/{id?}`

Şu şekilde değiştirilseydi:

`{controller=Articles}/{action=Index}/{id:int?}`

`id` parametresinin integer olması şartı getirilmiş olurdu.

- `/articles/details/1` adresi route ile eşleşirdi.
- `/articles/details/abc` adresi route ile eşleşmezdi ve 404 Not Found dönerdi.
- `/articles/details` adresi ise ID opsiyonel olduğu için route ile eşleşebilirdi.

Route constraint, Model Binding işleminden önce URL'nin route ile eşleşip eşleşmediğini kontrol eder.

### Soru 5: `<b>Dikkat</b> yeni VPN` başlığı View içerisinde nasıl görüntülendi? `@Html.Raw()` kullanılsaydı ne olurdu?

Razor View içerisinde `@article.Title` kullanıldığında varsayılan olarak HTML Encoding uygulanır.

Bu nedenle `<b>Dikkat</b> yeni VPN` ifadesi HTML etiketi olarak çalıştırılmaz, düz metin olarak görüntülenir.

Eğer `@Html.Raw(article.Title)` kullanılsaydı HTML Encoding uygulanmazdı. Böylece `<b>` etiketi tarayıcı tarafından yorumlanır ve Dikkat kelimesi kalın görüntülenirdi.

Ancak kullanıcı tarafından gönderilen güvenilmeyen içeriklerde `Html.Raw()` kullanılması XSS (Cross-Site Scripting) güvenlik açığına neden olabilir. Zararlı JavaScript kodları tarayıcıda çalıştırılabilir.

### Soru 6: Singleton yerine Transient kullanılsaydı kullanıcı deneyimi değişir miydi? Veritabanı kullanılsaydı hangi yaşam döngüsü tercih edilirdi?

Singleton kullanıldığında uygulama boyunca tek bir ArticleService nesnesi kullanılır.

Transient kullanıldığında ise her Dependency Injection çözümlemesinde yeni bir servis nesnesi oluşturulur.

Bu projede veriler servis içerisindeki sabit listelerde tutulduğu için Transient kullanılması durumunda her yeni servis örneğinde listeler yeniden oluşturulurdu. Mevcut sabit veriler açısından kullanıcı deneyiminde büyük bir fark görülmeyebilirdi.

Veritabanı ve EF Core kullanıldığında genellikle Scoped yaşam döngüsü tercih edilir. Çünkü EF Core DbContext varsayılan olarak Scoped çalışır ve aynı HTTP isteği boyunca servis ile DbContext'in aynı scope içerisinde kullanılması uygundur.

### Soru 7: Details metodunda neden `IActionResult` kullandık? Neden `ActionResult<Article>` tercih etmedik?

Details metodu iki farklı sonuç döndürebilir:

- Makale bulunamazsa `NotFound()` ile HTTP 404 yanıtı döndürür.
- Makale bulunursa `View(article)` ile Razor View döndürür.

`IActionResult`, farklı Action sonuçlarını döndürmeye olanak sağlar.

`ActionResult<Article>` ise Article türünde bir veri veya Action sonucu döndürebilir. Ancak bu projede bir Web API yanıtı yerine MVC Razor View döndürdüğümüz için `IActionResult` kullanmak daha uygundur.

---

## 3. Genel Değerlendirme

Bu ödev kapsamında aşağıdaki konular uygulamalı olarak gerçekleştirilmiştir:

- ASP.NET Core MVC proje yapısı oluşturuldu.
- Model ve ViewModel sınıfları oluşturuldu.
- Interface ve Service katmanı geliştirildi.
- Dependency Injection kullanıldı.
- Singleton servis yaşam döngüsü uygulandı.
- Controller ve Action metotları oluşturuldu.
- Razor View ve Model Binding kullanıldı.
- Kategoriye göre makale filtreleme gerçekleştirildi.
- Routing ve HTTP istekleri test edildi.
- HTML Encoding ve XSS güvenliği incelendi.
- MVC ve Web API arasındaki ModelState davranış farklılıkları öğrenildi.

**Sonuç:** KnowledgeBaseMvc projesinin geliştirme ve test aşamaları tamamlanmıştır.