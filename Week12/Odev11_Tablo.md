# ÖDEV 11 – Tablolar

## Tablo 1 – HelpDeskApi Route ve Status Code'lar

| İş | Method | URL | Kim | Başarı | Olası hata kodları (hangi sebeple?) |
|---|---|---|---|---|---|
| Kayıt | POST | `/api/auth/register` | Herkes | 200 | 400 (geçersiz DTO), 409 (e-posta zaten kayıtlı), 415 (yanlış Content-Type), 500 (beklenmeyen sunucu hatası) |
| Giriş | POST | `/api/auth/login` | Herkes | 200 | 400 (geçersiz DTO), 401 (hatalı kullanıcı adı veya parola), 415 (yanlış Content-Type), 500 (beklenmeyen sunucu hatası) |
| Liste | GET | `/api/tickets` | Customer, Agent, Admin | 200 | 401 (token yok veya geçersiz), 500 (sunucu hatası) |
| Detay | GET | `/api/tickets/{id}` | Customer, Agent, Admin | 200 | 401 (token yok), 404 (talep bulunamadı veya Customer'a ait değil), 500 (sunucu hatası) |
| Talep aç | POST | `/api/tickets` | Customer | 201 | 400 (geçersiz DTO veya iş kuralı), 401 (token yok), 415 (yanlış Content-Type), 500 (sunucu hatası) |
| Ata | PUT | `/api/tickets/{id}/assign` | Agent, Admin | 200 | 400 (geçersiz atama bilgisi), 401 (token yok), 403 (yetki yok), 404 (talep bulunamadı), 500 (sunucu hatası) |
| Durum değiştir | PUT | `/api/tickets/{id}/status` | Yetkili kullanıcı | 200 | 400 (geçersiz istek), 401 (token yok), 403 (yetki veya sahiplik yok), 404 (talep bulunamadı), 409 (geçersiz durum geçişi), 500 (sunucu hatası) |
| Sil | DELETE | `/api/tickets/{id}` | Admin | 204 | 401 (token yok), 403 (Admin değil), 404 (talep bulunamadı), 500 (sunucu hatası) |

## Tablo 2 – İstek Yolculuğu

Geçerli bir Customer token'ı ile `POST /api/tickets` isteği gönderildiğinde işlemler şu şekilde gerçekleşir:

1. **Kestrel:** HTTP isteğini karşılar. İstek alınamazsa bağlantı seviyesinde hata oluşabilir.
2. **Routing Middleware:** İstek için uygun endpoint'i bulur ve `TicketsController` içerisindeki POST metodunu belirler. Eşleşme bulunamazsa 404 döner.
3. **Authentication Middleware:** Bearer token kontrol edilir. Token yoksa veya geçersizse 401 döner.
4. **Authorization Middleware:** Kullanıcının endpoint'e erişim yetkisi kontrol edilir. Yetki yoksa 403 döner.
5. **Controller DI:** `TicketsController` oluşturulurken gerekli servisler Dependency Injection ile verilir. Servis kaydı eksikse 500 hatası oluşabilir.
6. **Model Binding:** İstek gövdesindeki JSON verileri DTO nesnesine dönüştürülür. Geçersiz JSON veya dönüştürme hatası olursa 400 dönebilir.
7. **Validation:** DTO üzerindeki Required, StringLength gibi kurallar kontrol edilir. Doğrulama başarısızsa 400 döner.
8. **Controller:** Kullanıcının ID bilgisi token içerisindeki claim'lerden alınır ve talep oluşturma işlemi TicketService'e gönderilir.
9. **Service:** TicketService iş kurallarını kontrol eder. Örneğin kullanıcının en fazla 3 açık talebi olabilir. Bu kural ihlal edilirse 400 döner.
10. **Repository:** TicketService, ITicketRepository üzerinden yeni talebi veritabanına kaydeder. Veritabanı işlemi başarısız olursa 500 oluşabilir.
11. **Response:** İşlem başarılıysa Controller `201 Created` yanıtını ve oluşturulan talep bilgilerini döndürür.

## Tablo 3 – Ömür (Lifetime) Tablosu

| Servis | Hangi ömürle kaydettiniz? | Neden? | Başka bir ömür olsaydı ne bozulurdu? |
|---|---|---|---|
| HelpDeskDbContext | Scoped | Her HTTP isteği için ayrı DbContext kullanılır. | Singleton kullanılırsa thread güvenliği ve veri takibi sorunları oluşabilir. |
| ITicketRepository | Scoped | DbContext ile aynı istek süresince çalışır. | Singleton olursa Scoped DbContext kullanımı sorun oluşturur. |
| TicketService | Scoped | Her istekte iş mantığını yürütür ve Scoped repository kullanır. | Singleton olursa Scoped repository ile yaşam döngüsü uyuşmazlığı oluşur. |
| IPrioritySuggestionService | Scoped | TicketService ile aynı istek kapsamında kullanılır. | Singleton kullanılırsa paylaşılan durum ve thread güvenliği sorunları oluşabilir. |
| JwtTokenService | Scoped | Token oluşturma işlemlerinde kullanılan bağımlılıklarla aynı scope içerisinde çalışır. | Singleton kullanımı gereksiz uzun ömürlü bir servis oluşturabilir. |
| UserManager<ApplicationUser> | Scoped | ASP.NET Core Identity tarafından varsayılan olarak Scoped kaydedilir. | Singleton kullanımı Identity servislerinin yaşam döngüsüyle uyuşmaz. |
| (MVC) IArticleService | Singleton | Veriler bellekte sabit listeler olarak tutulur. | Transient olsaydı her yeni örnekte listeler yeniden oluşturulurdu. |

## Tablo 4 – Hangi Kural Hangi Katmanda?

| Kural | Katman | Gerekçe |
|---|---|---|
| `title` 5–100 karakter | DTO attribute | StringLength gibi attribute'lar ile giriş verisi kontrol edilir. |
| Customer yalnızca kendi taleplerini listeler | Repository (sorgu) | Veritabanı sorgusunda kullanıcının ID bilgisine göre filtreleme yapılır. |
| En fazla 3 açık talep | Service | Bu bir iş kuralıdır ve talep oluşturulmadan önce kontrol edilmelidir. |
| `Closed → Open` yapılamaz | Service | Durum geçişlerinin kuralları iş mantığı içerisinde kontrol edilir. |
| Yalnızca Admin silebilir | Middleware / Policy | Kullanıcının rolüne göre endpoint erişimi sınırlandırılır. |
| `409`'u `Problem(...)` ile döndürmek | Controller | Service tarafından bildirilen iş kuralı hatası uygun HTTP yanıtına dönüştürülür. |
| Token'ın imzası ve süresi | Middleware / Policy | Authentication middleware token'ın geçerliliğini kontrol eder. |
| Parolanın hash'lenmesi | Identity (UserManager) | Parolalar Identity tarafından güvenli şekilde hash'lenerek saklanır. |

### Controller'da hâlâ hangi işler kalmalı?

Controller, HTTP isteklerini karşılamalı, kullanıcı bilgilerini claim'lerden almalı, gerekli Service metodunu çağırmalı ve işlem sonucuna göre uygun HTTP status code ile response döndürmelidir.