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

