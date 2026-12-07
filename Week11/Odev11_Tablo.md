# ÖDEV 11 — Route ve Status Code Tablosu

## Tablo 1 — MeetingRoomApi

| İş | Method | URL | Başarı | Olası hata kodları (hangi sebeple?) |
|---|---|---|---|---|
| Filtreli liste | GET | `/api/bookings?bookingDate=2026-12-14&page=1&pageSize=10` | 200 OK | 400 (geçersiz query parametresi veya hatalı parametre biçimi), 500 (beklenmeyen sunucu/veritabanı hatası) |
| Detay | GET | `/api/bookings/{id}` | 200 OK | 404 (kayıt bulunamadı veya geçersiz ID route eşleşmedi), 405 (bu URL için desteklenmeyen HTTP metodu), 500 (beklenmeyen sunucu/veritabanı hatası) |
| Ekle | POST | `/api/bookings` | 201 Created | 400 (model doğrulaması, geçersiz kanal veya rezervasyon kuralları), 404 (yanlış URL), 405 (yanlış HTTP metodu), 409 (aynı oda ve saatte çakışan rezervasyon), 415 (desteklenmeyen Content-Type), 500 (beklenmeyen sunucu/veritabanı hatası) |
| Güncelle | PUT | `/api/bookings/{id}` | 200 OK | 400 (model doğrulaması veya rezervasyon kuralları), 404 (güncellenecek kayıt bulunamadı), 405 (yanlış HTTP metodu), 409 (başka rezervasyonla saat çakışması), 415 (desteklenmeyen Content-Type), 500 (beklenmeyen sunucu/veritabanı hatası) |
| Sil | DELETE | `/api/bookings/{id}` | 204 No Content | 404 (silinecek kayıt bulunamadı), 405 (yanlış HTTP metodu), 500 (beklenmeyen sunucu/veritabanı hatası) |

> Not: 500, belirli bir iş kuralının sonucu değildir; yakalanmayan bir sunucu veya veritabanı hatası oluşursa görülebilecek genel hata kodudur. GET listeleme için geçersiz query değerlerinin hangi kodu ürettiği, ilgili filtre doğrulamasının uygulanışına bağlıdır.

## Tablo 2 — İstek yolculuğu

`POST /api/bookings` isteğinin routing aşamasından response aşamasına kadar yolculuğu:

| Adım | Aşama | Status Code | MeetingRoomApi örneği |
|---|---|---|---|
| 1 | Routing | 404 veya 405 | `/api/booking` gibi yanlış bir URL gönderilirse 404; doğru URL'ye yanlış HTTP metodu gönderilirse 405 alınabilir. |
| 2 | Content-Type kontrolü | 415 | JSON beklenen endpoint'e desteklenmeyen bir Content-Type gönderilirse 415 döner. |
| 3 | Model Binding | 400 | `bookingDate` alanı hatalı tarih biçiminde gönderilirse model binding başarısız olabilir. |
| 4 | Model Validation | 400 | `roomCode` boş bırakılırsa veya `attendeeCount` izin verilen aralığın dışındaysa `[ApiController]` otomatik olarak 400 döndürür. |
| 5 | Header kontrolü | 400 | `X-Booking-Channel` alanına `desktop` gibi desteklenmeyen bir değer gönderilirse 400 döner. |
| 6 | İş kuralları kontrolü | 400 | Rezervasyon tarihi geçmişteyse, başlangıç saati 08:00'den önceyse veya bitiş saati başlangıçtan sonra değilse 400 döner. |
| 7 | Çakışma kontrolü | 409 | Aynı odada, aynı tarihte ve saat aralığı çakışan başka bir rezervasyon varsa 409 Conflict döner. |
| 8 | Veritabanına kayıt | 500 veya başarılı devam | Veritabanında beklenmeyen bir hata oluşursa 500 görülebilir; kayıt başarılı olursa işlem devam eder. |
| 9 | Response oluşturma | 201 Created | Kayıt başarılıysa `CreatedAtAction` ile 201 ve oluşturulan kaydın adresini içeren Location başlığı döndürülür. |

**Önemli ayrıntı:** `[ApiController]` nedeniyle model doğrulaması action metodundan önce çalışır. Bu yüzden model doğrulaması başarısızsa action içerisindeki iş kuralları ve çakışma kontrolü çalışmaz.

## Tablo 3 — Kaynak seçimi

| Veri | Kaynak | Gerekçe |
|---|---|---|
| `id` | Route | Belirli bir rezervasyonun hangi kayıt olduğunu URL üzerinden belirtir. Örneğin `/api/bookings/4`. |
| `bookingDate` (filtre olarak) | Query | Listeleme sonucunu filtrelemek için kullanılır. Örneğin `?bookingDate=2026-12-14`. |
| `bookedBy` | Body | Rezervasyon oluşturulurken veya güncellenirken gönderilen asıl veri olduğu için JSON gövdesinde bulunur. |
| `X-Booking-Channel` | Header | İsteğin hangi kanaldan geldiğini belirtir. Örneğin `web`, `mobile` veya `kiosk`. |
| `page` | Query | Listeleme sonuçlarında hangi sayfanın getirileceğini belirler. |
| `createdAt` | Sunucu tarafından oluşturulur | İstemcinin göndermesine güvenilmemelidir. Kayıt oluşturulduğu anda sunucu tarafından atanır. |

## Tablo 4 — Validation mı, iş kuralı mı?

| Kural | Sınıf | Gerekçe |
|---|---|---|
| E-posta biçimi | 400 validation | E-posta alanının beklenen biçimde olup olmadığı, istek verisinin doğruluğuyla ilgilidir. |
| Bitiş > başlangıç | 400 validation | Başlangıç ve bitiş saatlerinin mantıksal olarak doğru bir aralık oluşturması gerekir; projede bu kural ihlalinde 400 döner. |
| A blokta en fazla 6 kişi | 400 validation | Odanın kapasitesini aşan kişi sayısı, rezervasyon isteğinin geçersiz olduğunu gösterir ve projede 400 döner. |
| Aynı oda aynı saatte dolu | 409 iş kuralı | İstek kendi başına geçerlidir ancak mevcut bir rezervasyonla çakıştığı için Conflict oluşur. |
| Tarih bugünden önce olamaz | 400 validation | Geçmiş bir tarih için rezervasyon oluşturulması projenin rezervasyon kurallarına aykırıdır ve 400 döner. |
| Aynı kişinin günde en fazla 2 rezervasyonu olması | 409 iş kuralı | Bu kural mevcut kayıtlarla karşılaştırma gerektirir; kişinin aynı gün için iki rezervasyonu varsa yeni istek mevcut durumla çakışır. |

### Son kural için nasıl kontrol yapılır?

Bu haftaki API'de böyle bir kural bulunmuyor. Ancak eklenecek olsaydı veritabanında aynı kişinin aynı tarihteki rezervasyonları sayılırdı.

Örneğin:

- `BookedBy` veya kullanıcı kimliği aynı olmalı.
- `BookingDate` aynı olmalı.
- İptal edilmiş rezervasyonlar sayılmamalı.
- Mevcut rezervasyon sayısı 2 veya daha fazlaysa yeni rezervasyon reddedilmeli.

Mantık olarak SQL sorgusu şu şekilde düşünülebilir:

```sql
SELECT COUNT(*)
FROM Bookings
WHERE BookedBy = @BookedBy
  AND BookingDate = @BookingDate
  AND Status <> 'Cancelled';
```

Sorgu sonucunda iki veya daha fazla rezervasyon varsa yeni isteğe 409 Conflict dönülebilir.

---

## Genel Özet

- **Route:** İsteğin hangi endpoint'e gideceğini belirler.
- **Query:** Listeleme, filtreleme ve sayfalama gibi işlemlerde kullanılır.
- **Header:** İstekle ilgili ek bilgileri taşır.
- **Body:** Oluşturulacak veya güncellenecek veriyi taşır.
- **400 Bad Request:** İstek verisi veya rezervasyon kuralları geçersizdir.
- **404 Not Found:** İstenen endpoint veya kayıt bulunamamıştır.
- **405 Method Not Allowed:** Endpoint için desteklenmeyen HTTP metodu kullanılmıştır.
- **409 Conflict:** İstek mevcut verilerle çakışmaktadır.
- **415 Unsupported Media Type:** Gönderilen içerik türü desteklenmemektedir.
- **500 Internal Server Error:** Sunucuda beklenmeyen bir hata oluşmuştur.

**En önemli ayrım:** Her iş kuralı ihlali 409 değildir. MeetingRoomApi'de saat aralığı, kapasite ve tarih kuralları 400; mevcut rezervasyonla saat çakışması ise 409 üretir.