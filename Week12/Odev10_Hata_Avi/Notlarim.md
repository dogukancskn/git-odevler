# ÖDEV 10 – Hata Avı

**1.**

- **Belirti:** Uygulama açılırken hata verir.
- **Katman:** DI
- **Çözüm:** TicketService Singleton yerine Scoped olarak kaydedilmelidir.

**2.**

- **Belirti:** API isteği 500 hatası verir.
- **Katman:** DI
- **Çözüm:** TicketService, Dependency Injection içerisine kaydedilmelidir.

**3.**

- **Belirti:** POST başarılı olur ama GET ile kayıt bulunamaz.
- **Katman:** Service / DI
- **Çözüm:** InMemory repository her istekte yeniden oluşturulmamalı, aynı veri kaynağı kullanılmalıdır.

**4.**

- **Belirti:** Geçerli token olmasına rağmen 401 hatası alınır.
- **Katman:** Middleware / Authentication
- **Çözüm:** Önce `UseAuthentication()`, ardından `UseAuthorization()` kullanılmalıdır.

**5.**

- **Belirti:** Token ile istek atıldığında `invalid_audience` hatası alınır.
- **Katman:** Authentication
- **Çözüm:** `Audiance` yazım hatası düzeltilmeli ve Audience değerleri aynı olmalıdır.

**6.**

- **Belirti:** Kullanıcıya Admin rolü verilmesine rağmen 403 hatası alınır.
- **Katman:** Authentication / Authorization
- **Çözüm:** Kullanıcı yeniden giriş yaparak güncel rol bilgilerini içeren yeni token almalıdır.

**7.**

- **Belirti:** Kullanıcı kayıt olurken kendisine Admin rolü verebiliyor.
- **Katman:** Güvenlik / Authorization
- **Çözüm:** Kullanıcı rolünü kendisi belirleyememeli, kayıt olan herkese varsayılan olarak Customer rolü verilmelidir.

**8.**

- **Belirti:** Makale detay sayfası açılırken 500 hatası alınır.
- **Katman:** MVC
- **Çözüm:** View dosyasının klasör adı `Article` yerine `Articles` olmalıdır.

**9.**

Bence ikisi de yanlış değil. 403 kullanıcının bu kayda erişemediğini belirtir. 404 ise kaydın varlığını gizler. Ben kullanıcıların birbirlerinin taleplerini görmesini engellemek için 404 kullanmayı tercih ederdim.

---

**Genel Değerlendirme:**

Bu ödevde DI, Middleware, Authentication, Authorization, JWT, güvenlik ve MVC konularındaki hataları inceleyip çözüm yollarını öğrendim.