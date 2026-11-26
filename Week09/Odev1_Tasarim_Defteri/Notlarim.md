1-)
Eğitmen–Kurs => bire-çok Çünkü bir eğitmen birden fazla kurs verebilir ancak her kursun yalnızca bir eğitmeni vardır.

Öğrenci–Kurs => çoktan-çoğa Çünkü bir öğrenci birden fazla kursa kayıt olabilir ve aynı kursa birden fazla öğrenci kayıt olabilir.

Kurs–Kayıt => bire-çok Çünkü bir kursa birçok öğrenci kayıt olabilir ve her kayıt satırı yalnızca bir kursa aittir.

Enrollments tabosunu farklı tablolar arası ilişki kurmamızı ve bir tabloda sadece ona ait olması gereken bilgileri tutmamızı sağlar.
Ayrıca Enrollments tablosu (EnrolledAt) ve aldığı puan (Score) gibi ilişkiye ait bilgileri de saklar.

2-) 0 bir değerdir örneğin not gibi ama null henüz boş böyle bir durumda yeni değer için uygun demek olur

3-)
 Fiyat negatif olamaz => Bu kural hem veritabanında hem de C# servis katmanında kontrol edilmelidir. Veritabanında CHECK kısıtı kullanılarak fiyatın sıfırdan küçük olması engellenir. C# servis katmanında da kullanıcıdan gelen fiyat kontrol edilir

 Aynı e-posta ile iki öğrenci olamaz => Bu kural veritabanında UNIQUE kısıtı ve C# servis katmanında kontrol edilmelidir.

 Kontenjan dolunca kayıt alınmaz =>Bu kural hem C# servis katmanında hem de veritabanı işlemleriyle güvence altına alınmalıdır.

 Yayınlanmamış kursa kayıt alınmaz => Bu kural öncelikle C# servis katmanında kontrol edilmelidir.

 4-)
    - SqlConnection: C# uygulaması ile SQL Server veritabanı arasında bağlantı kurmak ve bu bağlantıyı yönetmek için kullanılır.

    - SqlCommand: Veritabanında çalıştırılacak SQL sorgularını veya komutlarını temsil eder ve bunların çalıştırılmasını sağlar.

    - SqlDataReader: SQL sorgusu sonucunda dönen verileri satır satır, ileri yönde ve salt okunur şekilde okumak için kullanılır.

    - SqlParameter: SQL sorgularına dışarıdan gönderilen değerleri parametre olarak ekleyerek sorgunun güvenli ve kontrollü çalışmasını sağlar.
5-)
SQL Injection, kullanıcı tarafından girilen verilerin SQL sorgusunun yapısını değiştirmek amacıyla kullanılmasıdır. Bu saldırı sonucunda veritabanındaki yetkisiz bilgilere erişilebilir veya veriler üzerinde istenmeyen işlemler gerçekleştirilebilir.1=1 ifadesi her zaman doğru olduğu için sorgunun koşulu bütün kayıtlar açısından sağlanmış olur.

6-)
EnsureCreated(), veritabanı mevcut değilse Entity Framework Core modeline göre veritabanını ve tablolarını doğrudan oluşturur. Ancak veritabanı şemasındaki değişiklikleri takip etmez ve migration geçmişi oluşturmaz.
Migration ise veritabanı şemasındaki değişiklikleri adım adım takip etmeyi sağlar. Örneğin bir tabloya yeni bir sütun eklendiğinde, bu değişikliği migration dosyasıyla kaydedebilir ve daha sonra veritabanına uygulayabiliriz.