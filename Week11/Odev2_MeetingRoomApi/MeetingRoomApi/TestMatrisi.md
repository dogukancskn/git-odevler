# MeetingRoomApi – Test Matrisi

## 1. Test Bilgileri

| Bilgi | Değer |
|---|---|
| Proje | MeetingRoomApi |
| Framework | .NET 10 |
| Test Aracı | Scalar |
| API | REST API |
| Toplam Test Sayısı | 71 |
| Başarılı Test | 71 |
| Başarısız Test | 0 |
| Genel Durum | BAŞARILI |

## 2. Test Sonuçları

**Durum açıklaması:**
- PASS: Test başarıyla tamamlandı.
- FAIL: Test beklenen sonucu vermedi.

### A – Temel API ve HTTP İşlemleri

| No | Senaryo | İstek | Beklenen Sonuç | Gerçek Sonuç | Durum |
|---:|---|---|---|---|---|
| 1 | Tüm rezervasyonları listeleme | GET /api/bookings | 200 OK, totalCount: 3 | Beklenen sonuç alındı | PASS |
| 2 | ID ile rezervasyon getirme | GET /api/bookings/1 | 200 OK | Beklenen sonuç alındı | PASS |
| 3 | Olmayan ID ile rezervasyon arama | GET /api/bookings/999 | 404 Not Found | Beklenen sonuç alındı | PASS |
| 4 | Sayısal olmayan ID gönderme | GET /api/bookings/abc | 404 Not Found | Beklenen sonuç alındı | PASS |
| 5 | Negatif ID gönderme | GET /api/bookings/-1 | 404 Not Found | Beklenen sonuç alındı | PASS |
| 6 | ID olmadan DELETE isteği | DELETE /api/bookings | 405 Method Not Allowed | Beklenen sonuç alındı | PASS |

### B – Rezervasyon Oluşturma (POST)

| No | Senaryo | İstek | Beklenen Sonuç | Gerçek Sonuç | Durum |
|---:|---|---|---|---|---|
| 7 | Geçerli rezervasyon oluşturma | POST /api/bookings | 201 Created, varsayılan channel: web | Beklenen sonuç alındı | PASS |
| 8 | Header üzerinden mobile channel gönderme | POST + X-Booking-Channel: mobile | 201 Created, channel: mobile | Beklenen sonuç alındı | PASS |
| 9 | RoomCode boşluk ve küçük harf içeriyor | roomCode: " c-303 " | 201 Created, roomCode: C-303 | Beklenen sonuç alındı | PASS |
| 10 | Purpose yalnızca boşluklardan oluşuyor | purpose: "   " | 201 Created, purpose: null | Beklenen sonuç alındı | PASS |
| 11 | İstemcinin sistem alanlarını değiştirmeye çalışması | id, createdAt ve channel gönderme | Sunucu kendi değerlerini oluşturmalı | Beklenen sonuç alındı | PASS |
| 12 | Bugünün tarihine rezervasyon oluşturma | bookingDate: 2026-12-07 | 201 Created | Beklenen sonuç alındı | PASS |
| 13 | 90 gün sonrasına rezervasyon oluşturma | bookingDate: 2027-03-07 | 201 Created | Beklenen sonuç alındı | PASS |
| 14 | Oda kapasitesinin tam sınırında rezervasyon | B-205, attendeeCount: 12 | 201 Created | Beklenen sonuç alındı | PASS |
| 15 | İzin verilen maksimum süre | 08:00–12:00 | 201 Created | Beklenen sonuç alındı | PASS |

### C – Model Validation ve İş Kuralları

| No | Senaryo | İstek | Beklenen Sonuç | Gerçek Sonuç | Durum |
|---:|---|---|---|---|---|
| 16 | Boş JSON gönderme | {} | 400 Bad Request, validation hataları | Beklenen sonuç alındı | PASS |
| 17 | Geçersiz oda kodu | roomCode: D-101 | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 18 | Geçersiz oda kodu formatı | roomCode: A-1 | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 19 | Oda kodu içerisinde geçersiz metin | roomCode: "xx A-101 yy" | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 20 | Çok kısa BookedBy | bookedBy: A | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 21 | Geçersiz e-posta | contactEmail: yanlis | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 22 | Geçmiş tarih gönderme | bookingDate: dün | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 23 | 90 günden ileri tarih gönderme | bookingDate: 2027-03-08 | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 24 | Başlangıç saatinin 08:00 öncesi olması | startTime: 07:30 | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 25 | Bitiş saatinin 20:00 sonrası olması | endTime: 20:30 | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 26 | Dakika değeri 00 veya 30 değil | startTime: 10:15 | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 27 | Başlangıç ve bitiş saatlerinin aynı olması | 10:00–10:00 | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 28 | Bitiş saatinin başlangıçtan önce olması | 11:00–10:00 | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 29 | Dört saatten uzun rezervasyon | 09:00–14:00 | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 30 | Katılımcı sayısının sıfır olması | attendeeCount: 0 | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 31 | Katılımcı sayısının maksimum kapasiteyi aşması | attendeeCount: 21 | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 32 | A-101 odasının kapasitesini aşma | attendeeCount: 7 | 400 Bad Request, iş kuralı hatası | Beklenen sonuç alındı | PASS |
| 33 | Birden fazla hatalı alan gönderme | attendeeCount: 0 ve geçersiz saat | 400 Bad Request, attribute validation hatası | Beklenen sonuç alındı | PASS |
| 34 | Attribute hatası düzeltildikten sonra iş kuralı hatası | Geçersiz saat aralığı | 400 Bad Request, ProblemDetails | Beklenen sonuç alındı | PASS |
| 35 | Purpose maksimum uzunluğunu aşma | 201 karakter | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 36 | JSON alan adını yanlış yazma | bookedByy | 400 Bad Request, BookedBy hatası | Beklenen sonuç alındı | PASS |
| 37 | Geçersiz rezervasyon kanalı gönderme | X-Booking-Channel: tablet | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 38 | Geçersiz header ve geçersiz body gönderme | Geçersiz channel + validation hatası | 400 Bad Request, otomatik validation | Beklenen sonuç alındı | PASS |

### D – JSON Binding ve Content-Type

| No | Senaryo | İstek | Beklenen Sonuç | Gerçek Sonuç | Durum |
|---:|---|---|---|---|---|
| 39 | Geçersiz tarih formatı | bookingDate: 2030-13-45 | 400 Bad Request, JSON binding hatası | Beklenen sonuç alındı | PASS |
| 40 | Sayısal alana metin gönderme | attendeeCount: "beş" | 400 Bad Request, JSON binding hatası | Beklenen sonuç alındı | PASS |
| 41 | Boş HTTP body gönderme | Empty body | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 42 | Bozuk JSON gönderme | {"roomCode": | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 43 | Yanlış Content-Type kullanma | Content-Type: text/plain | 415 Unsupported Media Type | Beklenen sonuç alındı | PASS |

### E – Rezervasyon Çakışması (Conflict)

Başlangıç verileri:
- A-101 / 2026-12-14 / 10:00–12:00
- A-101 / 2026-12-14 / 14:00–15:30
- B-202 / 2026-12-15 / 09:00–10:00

| No | Senaryo | İstek | Beklenen Sonuç | Gerçek Sonuç | Durum |
|---:|---|---|---|---|---|
| 44 | Mevcut rezervasyonla saat çakışması | A-101 / 11:00–12:30 | 409 Conflict | Beklenen sonuç alındı | PASS |
| 45 | Rezervasyon bitiş ve başlangıç saatlerinin birbirine değmesi | A-101 / 12:00–14:00 | 201 Created | Beklenen sonuç alındı | PASS |
| 46 | Mevcut rezervasyonla tekrar çakışma | A-101 / 12:00–14:30 | 409 Conflict | Beklenen sonuç alındı | PASS |
| 47 | Farklı oda için aynı saat aralığı | B-202 / 10:00–12:00 | 201 Created | Beklenen sonuç alındı | PASS |
| 48 | Farklı tarih için aynı oda ve saat | A-101 / farklı tarih | 201 Created | Beklenen sonuç alındı | PASS |
| 49 | Conflict yanıtının içerik kontrolü | Çakışan POST isteği | application/problem+json, 409, errors anahtarı yok | Beklenen sonuç alındı | PASS |

### F – PUT ve DELETE İşlemleri

| No | Senaryo | İstek | Beklenen Sonuç | Gerçek Sonuç | Durum |
|---:|---|---|---|---|---|
| 50 | Mevcut rezervasyonu aynı değerlerle güncelleme | PUT /api/bookings/1 | 204 No Content | Beklenen sonuç alındı | PASS |
| 51 | Rezervasyonu kendi kayıt aralığı içinde güncelleme | PUT /1, 10:30–11:30 | 204 No Content | Beklenen sonuç alındı | PASS |
| 52 | Güncelleme sırasında başka rezervasyonla çakışma | PUT /1, 14:00–15:00 | 409 Conflict | Beklenen sonuç alındı | PASS |
| 53 | Olmayan rezervasyonu güncelleme | PUT /999, geçerli body | 404 Not Found | Beklenen sonuç alındı | PASS |
| 54-a | Olmayan ID ve attribute validation hatası | PUT /999, attendeeCount: 0 | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 54-b | Olmayan ID ve iş kuralı hatası | PUT /999, geçersiz saat aralığı | 404 Not Found | Beklenen sonuç alındı | PASS |
| 55 | Güncellemede geçersiz katılımcı sayısı | PUT /1, attendeeCount: 0 | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 56 | PUT sırasında sistem alanlarını değiştirmeye çalışma | id: 2, channel: kiosk | 204 No Content, mevcut ID ve channel korunmalı | Beklenen sonuç alındı | PASS |
| 57 | Aynı kaydı tekrar silme | DELETE /3, ardından tekrar DELETE /3 ve GET /3 | 204 → 404 → 404 | Beklenen sonuç alındı | PASS |
| 58 | Sayısal olmayan ID ile silme | DELETE /abc | 404 Not Found | Beklenen sonuç alındı | PASS |

### G – Filtreleme, Sıralama ve Sayfalama

| No | Senaryo | İstek | Beklenen Sonuç | Gerçek Sonuç | Durum |
|---:|---|---|---|---|---|
| 59 | Oda koduna göre filtreleme | ?roomCode=A-101 | 200 OK, totalCount: 2 | Beklenen sonuç alındı | PASS |
| 60 | Küçük harfli oda koduyla filtreleme | ?roomCode=a-101 | 200 OK, totalCount: 2 | Beklenen sonuç alındı | PASS |
| 61 | Tarihe göre filtreleme | ?bookingDate=2026-12-14 | 200 OK, totalCount: 2 | Beklenen sonuç alındı | PASS |
| 62 | Minimum katılımcı sayısına göre filtreleme | ?minAttendees=5 | 200 OK, totalCount: 1 | Beklenen sonuç alındı | PASS |
| 63 | Sayfalama | ?pageSize=2&page=2 | 200 OK, 1 kayıt | Beklenen sonuç alındı | PASS |
| 64 | Kayıt bulunmayan sayfa | ?pageSize=2&page=99 | 200 OK, boş liste | Beklenen sonuç alındı | PASS |
| 65 | Azalan başlangıç saatine göre sıralama | ?sort=-start | 200 OK, en geç başlangıç saati ilk sırada | Beklenen sonuç alındı | PASS |
| 66 | Geçersiz sayfa numarası | ?page=0 | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 67 | Maksimum sayfa boyutunu aşma | ?pageSize=51 | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 68 | Desteklenmeyen sıralama alanı | ?sort=ad | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 69 | Geçersiz tarih filtresi | ?bookingDate=abc | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 70 | Geçersiz minimum katılımcı filtresi | ?minAttendees=abc | 400 Bad Request | Beklenen sonuç alındı | PASS |
| 71 | Formatı geçersiz oda kodu filtresi | ?roomCode=Z-9 | 400 Bad Request | Beklenen sonuç alındı | PASS |

## 3. Genel Test Özeti

| Test Grubu | Test Sayısı | Başarılı | Başarısız |
|---|---:|---:|---:|
| A – Temel API ve HTTP | 6 | 6 | 0 |
| B – POST | 9 | 9 | 0 |
| C – Validation ve iş kuralları | 23 | 23 | 0 |
| D – JSON Binding ve Content-Type | 5 | 5 | 0 |
| E – Conflict | 6 | 6 | 0 |
| F – PUT ve DELETE | 10 | 10 | 0 |
| G – Filtreleme, sıralama ve sayfalama | 12 | 12 | 0 |
| **TOPLAM** | **71** | **71** | **0** |

## 4. Sonuç

MeetingRoomApi projesi kapsamında belirlenen 71 test senaryosu Scalar üzerinden çalıştırılmıştır.

Testler sonucunda:

- HTTP durum kodları kontrol edilmiştir.
- POST, GET, PUT ve DELETE işlemleri test edilmiştir.
- Model validation ve iş kuralları kontrol edilmiştir.
- JSON binding ve Content-Type davranışları test edilmiştir.
- Rezervasyon çakışması kontrolü doğrulanmıştır.
- Güncelleme ve silme işlemleri test edilmiştir.
- Filtreleme, sıralama ve sayfalama işlemleri doğrulanmıştır.

**Genel sonuç: 71 test başarılı, 0 test başarısız.**

Proje test senaryoları kapsamında beklenen davranışları sağlamıştır.