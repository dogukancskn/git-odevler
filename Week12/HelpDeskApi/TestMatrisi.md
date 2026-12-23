
## Test Özeti

- **Toplam senaryo:** 60
- **PASS:** 60
- **FAIL:** 0
- **Başarı oranı:** %100

### En çok zorlanılan üç konu

1. **JWT ve Authentication:** Token payload değişikliği, imza doğrulaması ve token süresi testleri.
2. **Veritabanı başlangıç durumu:** Bloklar arasında veritabanının sıfırlanması ve test verilerinin doğru sırayla yeniden oluşturulması.
3. **Durum geçişleri:** Talep durumlarının iş kurallarına uygun değiştirilmesi ve 404, 403, 409, 400 yanıtlarının ayrıştırılması.

### Test sürecinde karşılaşılan sorunlar

- Customer 1 token'ının hatalı kullanılması nedeniyle alınan 401 yanıtı, yeniden login yapılarak düzeltildi.
- Assign endpoint'indeki yazım hatası düzeltildi.
- #44 testinde başlangıç verisinin yanlış durumda olması nedeniyle alınan 409 ve 404 yanıtları, başlangıç verisi yeniden oluşturularak giderildi.
- JWT Key silindikten sonra güvenli anahtar yeniden oluşturuldu.

**Sonuç:** 60 senaryo test edildi ve beklenen sonuçlar doğrulandı.
