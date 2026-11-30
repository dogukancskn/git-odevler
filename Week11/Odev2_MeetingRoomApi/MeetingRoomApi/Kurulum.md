## Ödev Notları

- **Terminalde gördüğüm adres:** `{BASE}` (http://localhost:5268)

- **ConnectionStrings anahtar adı neden birebir aynı olmalı?**  
  `GetConnectionString()` verilen isimle `appsettings.json` içindeki bağlantı ayarını bulduğu için isimlerin aynı olması gerekir.

- **Migrations klasöründe hangi dosyalar oluştu, Up ve Down ne işe yarar?**  
  Migration dosyası ve Model Snapshot dosyası oluştu. `Up` veritabanına uygulanacak değişiklikleri, `Down` ise bu değişiklikleri geri almayı tanımlar.

- **DateOnly, TimeOnly ve DateTime SQL karşılıkları:**  
  `DateOnly` → `date`, `TimeOnly` → `time`, `DateTime` → `datetime2`.

- **RoomCode `[MaxLength(5)]` kolon türü:**  
  `nvarchar(5)` olarak oluşturuldu. Yazmasaydık varsayılan olarak `nvarchar(max)` oluşturulabilirdi.

- **EnsureCreated yerine Migration kullanmanın avantajı:**  
  Migration kullanarak veritabanı şemasındaki değişiklikleri adım adım takip edebilir ve mevcut verileri koruyarak güncelleme yapabiliriz.
