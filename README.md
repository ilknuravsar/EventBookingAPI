#  Etkinlik Rezervasyon Sistemi (Event Booking API)

Bu proje, bir konser/etkinlik rezervasyon sisteminin backend altyapısını içeren bir .NET 8 Web API projesidir.

##  Öne Çıkan Özellikler

- **JWT Auth & Rol Yönetimi:** Kullanıcılar giriş yaptıktan sonra aldıkları Token ile işlem yaparlar. Admin ve User rolleri ayrılmıştır.
- **Güvenli Şifreleme:** Kullanıcı şifreleri `BCrypt` algoritması ile hash'lenerek saklanır.
- **Hold-Confirm Mekanizması:** Koltuklar 5 dakika boyunca rezerve edilir (Hold). Bu sürede onaylanmayan biletler otomatik olarak boşa çıkar.
  (Herhangi bir manuel müdahale gerekmeksizin sistem tarafından otomatik olarak geçersiz kabul edilir ve kontenjanı anlık olarak serbest bırakır.)


## Dinamik Kontenjan Hesaplama
Sistemde 'RemainingCapacity' (Kalan Kontenjan) bilgisi şu formül ile gerçek zamanlı hesaplanır:
'Kalan Kontenjan = Toplam Kapasite - (Onaylı Biletler + Aktif Beklemedeki Biletler)'
Bu sayede kullanıcılar ödeme adımına geçmeden önce en tutarlı doluluk bilgisini görürler.

##  Kullanılan Teknolojiler

- **Backend:** .NET 8 / ASP.NET Core Web API
- **ORM:** Entity Framework Core
- **Veritabanı:** PostgreSQL
- **Güvenlik:** JSON Web Token (JWT) & BCrypt.Net


## API Kullanım Akışı

1. **Kayıt & Giriş:** `POST /api/auth/register` ile kayıt olunur. `POST /api/auth/login` ile Token alınır.
2. **Etkinlik Tanımlama (Admin):** Admin rolü ile `POST /api/events/createEvent` üzerinden etkinlikler oluşturulur.
3. **Rezervasyon (Hold):** `POST /api/reservation/hold` ile 5 dakikalık geçici rezervasyon yapılır.
4. **Kesinleştirme (Confirm):** `POST /api/reservation/confirm/{reservationId}` ile bilet satın alınır.
5. **Etkinlik Listeleme:** `GET /api/events/getEvents/` ile aktif etkinlikler ve doluluk oranları listelenir.
6. **Etkinlik Durumu Sorgulama:** `GET /api/events/{eventId}/status` ile belirli bir etkinliğin detaylı durumu sorgulanır. 

##  Kurulum

1. Projeyi klonlayın.
2. `appsettings.json` dosyasındaki `ConnectionStrings` bölümünü kendi PostgreSQL bilgilerinizle güncelleyin.
3.**Veritabanını Oluşturun:**
   Visual Studio içinde **Package Manager Console** ekranını açın.
   - Eğer projede `Migrations` klasörü mevcutsa, sadece şu komutu çalıştırın:
     ```powershell
     Update-Database
     ```
   - Eğer klasör mevcut değilse veya hata alırsanız, sırasıyla şu komutları çalıştırın:
     ```powershell
     Add-Migration InitialCreate
     Update-Database
     ```
4. Çalıştırın: Projeyi başlatın, Swagger arayüzü otomatik olarak açılacaktır.

##  Kurulum Notları
1. **Admin Testi Hakkında:** Projede rol tabanlı yetkilendirme bulunmaktadır. createEvent gibi Admin yetkisi isteyen endpoint'leri test etmek için; 
   önce bir kullanıcı kaydedilmeli, ardından veritabanı üzerinden bu kullanıcının Role alanı manuel olarak Admin olarak güncellenmelidir.