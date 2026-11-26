InitialCreate migration'ını veritabanına uyguladığımda
__EFMigrationsHistory tablosunda 1 kayıt oluştu.
Bu kayıt, InitialCreate migration'ının uygulandığını ve kullanılan EF Core sürümünü gösteriyor.

Up metodu Courses tablosuna nullable Description sütununu ekler.
Down metodu ise bu sütunu tablodan kaldırarak değişikliği geri alır.

Migration sonrasında mevcut öğrencilerin JoinedAt değeri 01.01.0001 olarak oluştu.

Bio migration'ını geri aldığımda Instructors tablosundaki Bio sütunu silindi.
Bu sütunda bulunan veriler de kayboldu. Canlı sistemde bu işlem tehlikelidir çünkü geri alma işlemi kullanıcıların oluşturduğu verilerin kalıcı kaybına neden olabilir.