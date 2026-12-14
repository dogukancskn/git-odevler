# HelpDeskApi Kurulum

## Proje Adresi
BASE: https://localhost:xxxx

## IdentityDbContext

IdentityDbContext<ApplicationUser>, normal DbContext'ten farklı olarak
kullanıcı, rol ve yetkilendirme tablolarını otomatik oluşturur.

Tickets dışında 7 Identity tablosu oluşur:

- AspNetUsers
- AspNetRoles
- AspNetUserClaims
- AspNetUserLogins
- AspNetUserTokens
- AspNetUserRoles
- AspNetRoleClaims

## Foreign Key İlişkileri

CreatedById ve AssignedToId, ApplicationUser.Id ile aynı türdedir.
IdentityUser.Id varsayılan olarak nvarchar(450) türündedir.

AssignedToId nullable olduğu için NULL kabul eder.
Çünkü bir talep henüz Agent'a atanmamış olabilir.

Tickets tablosundan AspNetUsers tablosuna iki FK oluşur:

- CreatedById
- AssignedToId

CreatedBy ilişkisi Restrict, AssignedTo ilişkisi SetNull kullanır.

CreatedBy zorunlu olduğu için kullanıcı silinmesi engellenir.
AssignedTo kullanıcısı silinirse talep korunur ve atama alanı NULL olur.

## Roles

Static Roles sınıfı kullanmak, sihirli string kullanımını önler,
yazım hatalarını azaltır ve rol isimlerini merkezi olarak yönetir.

## Production

Üretim ortamında roller kontrollü bir deployment işlemi veya
yetkili bir yönetim aracı üzerinden oluşturulmalıdır.