# ☕ Coffee Shop Application - Kapsamlı Dokümantasyon

**Proje Adı:** CoffeeApp  
**Teknoloji:** .NET 8 Backend + Angular Frontend  
**Veritabanı:** SQL Server  
**Kimlik Doğrulama:** JWT (JSON Web Token) + ASP.NET Identity  

---

## 📋 İçindekiler

1. [Proje Hakkında](#proje-hakkında)
2. [Proje Mimarisi](#proje-mimarisi)
3. [Teknoloji Stack](#teknoloji-stack)
4. [Kurulum ve Konfigürasyon](#kurulum-ve-konfigürasyon)
5. [Veritabanı Tabloları](#veritabanı-tabloları)
6. [Mail Sistemi Ayarlaması](#mail-sistemi-ayarlaması)
7. [Admin Kullanıcı Oluşturma](#admin-kullanıcı-oluşturma)
8. [API Endpoints](#api-endpoints)
9. [Frontend Özellikleri](#frontend-özellikleri)
10. [Ekran Görüntüleri](#ekran-görüntüleri)

---

## 🎯 Proje Hakkında

**CoffeeApp**, kapsamlı bir kahve dükkanı yönetim sistemidir. İşletmeciler için dashboard, müşteriler için ise ürünleri görüntüleme, rezervasyon yapma ve iletişim kurma imkanı sağlar.

**Temel Özellikler:**
- 👤 Kullanıcı Kimlik Doğrulama (JWT / Identity)
- 🛒 Ürün Yönetimi (Kategoriler, Fiyatlar, Resimleri)
- 📅 Rezervasyon Sistemi
- 💬 İletişim Formu
- 📧 Email Bildirimleri
- 📊 Admin Dashboard
- ⭐ Müşteri Yorumları (Testimonials)
- 🏆 Özel Teklifler
- 🌐 Sosyal Medya Entegrasyonu
- ⏰ Çalışma Saatleri Yönetimi

---

## 🏗️ Proje Mimarisi

```
CoffeeApp/
├── JWT/
│   └── JwtWithIdentity.API/          # Backend (.NET 8 API)
│       ├── Controllers/               # API Endpoints
│       ├── Services/                  # Business Logic
│       ├── Repositories/              # Veri Erişim Katmanı
│       ├── Entities/                  # Veritabanı Modelleri
│       ├── DTOs/                      # Data Transfer Objects
│       ├── Context/                   # DbContext
│       ├── Seeders/                   # Başlangıç Verileri
│       ├── Migrations/                # EF Core Migrasyonları
│       ├── Settings/                  # Konfigürasyon Ayarları
│       └── appsettings.json           # Ortam Ayarları
│
├── CoffeeShopApp/
│   └── CoffeeShop-ui/                 # Frontend (Angular)
│       ├── src/
│       │   ├── app/
│       │   ├── assets/
│       │   └── styles/
│       └── package.json
│
└── screenshots/                       # Proje Ekran Görüntüleri
	├── login.png
	├── dashboard.png
	├── products.png
	├── reservations.png
	└── ...
```

---

## 🔧 Teknoloji Stack

### **Backend (.NET 8)**
| Teknoloji | Amaç |
|-----------|------|
| ASP.NET Core 8 | Web API Framework |
| Entity Framework Core | ORM (Veritabanı) |
| ASP.NET Identity | Kimlik Doğrulama |
| JWT Bearer | Token Kimlik Doğrulama |
| MailKit | Email Gönderimi |
| AutoMapper | DTO Mapping |
| FluentValidation | Model Validasyon |
| SQL Server | Veritabanı |

### **Frontend (Angular)**
| Teknoloji | Amaç |
|-----------|------|
| Angular 18+ | Framework |
| TypeScript | Programlama Dili |
| Bootstrap / Tailwind | UI Framework |
| HttpClient | API Çağrıları |
| RxJS | Reactive Programming |

---

## 🚀 Kurulum ve Konfigürasyon

### **Ön Gereksinimler**
- .NET 8 SDK
- SQL Server
- Node.js 18+
- npm veya yarn
- Visual Studio / VS Code

### **1. Backend Kurulumu**

#### **Adım 1: Proje Dizinine Gidin**
```powershell
cd JWT/JwtWithIdentity.API
```

#### **Adım 2: NuGet Paketlerini Yükleyin**
```powershell
dotnet restore
```

#### **Adım 3: appsettings.json Dosyasını Ayarlayın**

`appsettings.example.json` dosyasını kopyalayıp `appsettings.json` olarak düzenleyin:

```json
{
  "ConnectionStrings": {
	"DefaultConnection": "Server=.;Database=CoffeeShopDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "JwtOptions": {
	"Issuer": "CoffeeApp",
	"Audience": "CoffeeAppUsers",
	"Key": "EN-AZ-32-KARAKTERLIK-GIZLI-BIR-ANAHTAR-YAZIN",
	"ExpireInMinutes": 10
  },
  "MailSettings": {
	"Host": "smtp.gmail.com",
	"Port": 587,
	"Email": "ornek@gmail.com",
	"Password": "UYGULAMA-SIFRESI",
	"DisplayName": "Koppee"
  },
  "AdminSeed": {
	"UserName": "admin",
	"Email": "admin@example.com",
	"Password": "ILK-ADMIN-SIFRESI"
  }
}
```

#### **Adım 4: Veritabanı Migrasyonlarını Uygulayın**
```powershell
dotnet ef database update
```

Bu otomatik olarak tüm tabloları oluşturacak ve AdminSeeder ile admin kullanıcısını ekleyecektir.

#### **Adım 5: Backend'i Çalıştırın**
```powershell
dotnet run
```

Backend `https://localhost:5001` adresinde çalışacaktır.

---

### **2. Frontend Kurulumu**

#### **Adım 1: Frontend Dizinine Gidin**
```powershell
cd CoffeeShopApp/CoffeeShop-ui
```

#### **Adım 2: npm Paketlerini Yükleyin**
```powershell
npm install
```

#### **Adım 3: Ortam Ayarlarını Yapılandırın**

`src/environments/environment.ts` dosyasını kontrol edin:
```typescript
export const environment = {
  production: false,
  apiUrl: 'https://localhost:5001/api'
};
```

#### **Adım 4: Frontend'i Çalıştırın**
```powershell
ng serve
# veya
npm start
```

Frontend `http://localhost:4200` adresinde açılacaktır.

---

## 📊 Veritabanı Tabloları

### **1. AspNetUsers (Kullanıcılar)**
ASP.NET Identity tarafından yönetilen tablo.

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| Id | int | Kullanıcı ID |
| UserName | nvarchar(256) | Kullanıcı Adı |
| Email | nvarchar(256) | Email Adresi |
| PasswordHash | nvarchar(max) | Şifrelenmiş Şifre |
| FirstName | nvarchar(max) | Ad |
| LastName | nvarchar(max) | Soyad |
| EmailConfirmed | bit | Email Doğrulandı mı? |

### **2. AspNetRoles (Roller)**
Kullanıcı Rolleri (Admin, User, vb.)

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| Id | int | Rol ID |
| Name | nvarchar(256) | Rol Adı (Admin, User) |

### **3. AspNetUserRoles (Kullanıcı Rolleri)**
Kullanıcı-Rol İlişkisi

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| UserId | int | Kullanıcı ID |
| RoleId | int | Rol ID |

### **4. Categories (Kategoriler)**
Ürün Kategorileri

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| Id | int | Kategori ID |
| Name | nvarchar(max) | Kategori Adı (Kahveler, Pastalar) |

### **5. Products (Ürünler)**
Satılık Ürünler

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| Id | int | Ürün ID |
| Name | nvarchar(max) | Ürün Adı |
| Description | nvarchar(max) | Ürün Açıklaması |
| Price | decimal(18,2) | Fiyat |
| ImageUrl | nvarchar(max) | Ürün Resmi URL |
| IsActive | bit | Aktif mi? |
| CategoryId | int | Kategori ID (Foreign Key) |

### **6. Reservations (Rezervasyonlar)**
Müşteri Rezervasyonları

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| Id | int | Rezervasyon ID |
| Name | nvarchar(max) | Müşteri Adı |
| Email | nvarchar(max) | Müşteri Email |
| Message | nvarchar(max) | Not/Mesaj |
| ReservationDate | datetime2 | Rezervasyon Tarihi |
| ReservationTime | nvarchar(max) | Saat (13:30, 20:00) |
| PersonCount | int | Kişi Sayısı |
| ReservationStatus | int | Durum (Pending=0, Approved=1, Rejected=2) |

### **7. Contacts (İletişim Mesajları)**
Müşteri İletişim Formları

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| Id | int | Mesaj ID |
| Name | nvarchar(max) | Gönderici Adı |
| Email | nvarchar(max) | Gönderici Email |
| Subject | nvarchar(max) | Konu |
| Message | nvarchar(max) | Mesaj İçeriği |
| AdminReply | nvarchar(max) | Admin Yanıtı |
| IsReplied | bit | Yanıtlandı mı? |
| RepliedAt | datetime2 | Yanıt Tarihi |
| CreatedDate | datetime2 | Oluşturulma Tarihi |

### **8. ContactInfos (İletişim Bilgileri)**
Mağazanın İletişim Detayları

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| Id | int | ID |
| PhoneNumber | nvarchar(max) | Telefon Numarası |
| MapLocation | nvarchar(max) | Harita Konumu |
| OpeningHours | nvarchar(max) | Açılış Saatleri |
| Email | nvarchar(max) | İş Email |

### **9. Banners (Bannerlar)**
Anasayfa Bannerları/Slideshow

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| Id | int | Banner ID |
| Subtitle | nvarchar(max) | Alt Başlık |
| Title | nvarchar(max) | Başlık |
| Description | nvarchar(max) | Açıklama |
| ImageUrl | nvarchar(max) | Banner Resmi |

### **10. Services (Hizmetler)**
İşletmenin Sunduğu Hizmetler

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| Id | int | Hizmet ID |
| Title | nvarchar(max) | Hizmet Adı |
| Description | nvarchar(max) | Hizmet Açıklaması |
| IconUrl | nvarchar(max) | İkon Resmi |

### **11. Testimonials (Müşteri Yorumları)**
Müşteri Yorum ve Puanları

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| Id | int | Yorum ID |
| Name | nvarchar(max) | Müşteri Adı |
| Surname | nvarchar(max) | Müşteri Soyadı |
| Title | nvarchar(max) | Yorum Başlığı |
| Comment | nvarchar(max) | Yorum Metni |
| Rating | int | 1-5 Yıldız Puanı |
| ImageUrl | nvarchar(max) | Profil Resmi |

### **12. SpecialOffers (Özel Teklifler)**
Zaman Sınırlı Özel Fiyatlandırma

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| Id | int | Teklif ID |
| Title | nvarchar(max) | Teklif Başlığı |
| Description | nvarchar(max) | Teklif Açıklaması |
| ImageUrl | nvarchar(max) | Teklif Resmi |
| Discount | int | İndirim % |
| StartDate | datetime2 | Başlangıç Tarihi |
| EndDate | datetime2 | Bitiş Tarihi |

### **13. Subscribers (Email Aboneleri)**
Newsletter Aboneleri

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| Id | int | Abone ID |
| Email | nvarchar(max) | Email Adresi |
| SubscriptionDate | datetime2 | Abone Olma Tarihi |
| IsActive | bit | Aktif mi? |

### **14. About (Hakkında)**
Mağaza ile İlgili Bilgiler

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| Id | int | ID |
| Title | nvarchar(max) | Başlık |
| Description | nvarchar(max) | Açıklama |
| ImageUrl | nvarchar(max) | Resim URL |

### **15. SocialMedias (Sosyal Medya)**
Sosyal Medya Bağlantıları

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| Id | int | ID |
| Platform | nvarchar(max) | Platform (Facebook, Instagram) |
| Url | nvarchar(max) | Profil URL |
| Icon | nvarchar(max) | İkon |

### **16. WorkingHours (Çalışma Saatleri)**
Günlük Açılış/Kapanış Saatleri

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| Id | int | ID |
| DayName | nvarchar(max) | Gün Adı (Pazartesi, Salı) |
| OpeningHour | nvarchar(max) | Açılış Saati (09:00) |
| ClosingHour | nvarchar(max) | Kapanış Saati (22:00) |

### **17. Offers (Teklifler)**
Genel Teklifler ve Promosyonlar

| Sütun | Tip | Açıklama |
|-------|-----|----------|
| Id | int | Teklif ID |
| Title | nvarchar(max) | Teklif Başlığı |
| Description | nvarchar(max) | Teklif Açıklaması |
| ImageUrl | nvarchar(max) | Teklif Resmi |

---

## 📧 Mail Sistemi Ayarlaması

### **Gmail ile Email Gönderimi Ayarlanması**

Mail sistemi, **Gmail SMTP** üzerinden email gönderir. İşte adım adım kurulum:

#### **Adım 1: Gmail Hesabı Hazırlayın**

1. [Google Hesabı Security Ayarlarını](https://myaccount.google.com/security) açın
2. **2-Adımlı Doğrulama** ile hesabınızı secure hale getirin

#### **Adım 2: Uygulama Şifresi Oluşturun**

⚠️ **ÖNEMLİ:** Google, standart şifrenizi kullanamaya izin vermez. Bunun yerine "Uygulama Şifresi" oluşturmalısınız.

1. [Google Hesabı Security Sayfasına](https://myaccount.google.com/security) gidin
2. Sol menüde **"Uygulamalara yönelik şifreniz"** seçeneğine tıklayın
3. Uygulama olarak **"Mail"** seçin
4. Cihaz olarak **"Windows Bilgisayar"** (veya ilgili cihaz) seçin
5. **Şifre Oluştur** düğmesine tıklayın
6. Google tarafından verilen **16 karakterlik şifreyi kopyalayın**

**Örnek:** `abcd efgh ijkl mnop` gibi görünecek

#### **Adım 3: appsettings.json Dosyasını Güncelleyin**

```json
"MailSettings": {
  "Host": "smtp.gmail.com",
  "Port": 587,
  "Email": "sizin-email@gmail.com",
  "Password": "UYGULAMA-SIFRESI-BURAYA",
  "DisplayName": "Koppee"
}
```

#### **Adım 4: Şifre Kontrolü**

- Sadece harfler ve boşlukları kopyalayın (boşlukları silebilirsiniz)
- Örneğin: `abcdefghijklmnop`

---

### **Email Template'leri**

Backend, otomatik olarak aşağıdaki durumlarda email gönderir:

#### **1. Yeni Rezervasyon Onayı**
Müşteri, rezervasyon yaptığında otomatik email alır.

```
Konu: "Rezervasyonunuz Alındı"
İçerik: Rezervasyon tarihi, saat, kişi sayısı ve durum gösterilir
```

#### **2. Rezervasyon Durum Güncellenmesi**
Admin, rezervasyonu onayladıktan sonra email gönderilir.

```
Konu: "Rezervasyonunuz Onaylandı" / "Rezervasyonunuz Reddedildi"
```

#### **3. İletişim Formu Yanıtı**
Admin, bir iletişim mesajına cevap verdiğinde email gönderilir.

#### **4. Newsletter Emaili**
Abonelere gönderilen kampanya ve özel teklif emailleri.

#### **5. Admin Bildirimleri**
Yeni rezervasyon veya mesaj geldiğinde admin'e bildirim emaili.

---

## 👨‍💼 Admin Kullanıcı Oluşturma

### **Otomatik Admin Oluşturma (Seeder ile)**

Backend ilk kez çalıştırıldığında, `AdminSeeder` otomatik olarak admin kullanıcı oluşturur.

**appsettings.json'daki AdminSeed Ayarları:**

```json
"AdminSeed": {
  "UserName": "admin",
  "Email": "admin@example.com",
  "Password": "ILK-ADMIN-SIFRESI"
}
```

**Seeder Nasıl Çalışır:**

1. `dotnet ef database update` komutu çalıştırıldığında
2. AdminSeeder otomatik olarak:
   - "Admin" rolünü oluşturur (eğer yoksa)
   - Belirtilen email ve kullanıcı adı ile admin hesabı oluşturur
   - Admin rolünü kullanıcıya atar

**Seeder Kodu (AdminSeeder.cs):**

```csharp
public static async Task SeedAsync(IServiceProvider services)
{
	var roleManager = services.GetRequiredService<RoleManager<AppRole>>();
	var userManager = services.GetRequiredService<UserManager<AppUser>>();
	var config = services.GetRequiredService<IConfiguration>();

	const string adminRole = "Admin";

	// Admin rolü yoksa oluştur
	if (!await roleManager.RoleExistsAsync(adminRole))
	{
		await roleManager.CreateAsync(new AppRole { Name = adminRole });
	}

	// appsettings.json'dan admin bilgilerini al
	var email = config["AdminSeed:Email"];
	var userName = config["AdminSeed:UserName"];
	var password = config["AdminSeed:Password"];

	// Boş değer kontrolü
	if (string.IsNullOrWhiteSpace(email) || 
		string.IsNullOrWhiteSpace(userName) || 
		string.IsNullOrWhiteSpace(password))
	{
		return;
	}

	// Admin kullanıcı yoksa oluştur
	var admin = await userManager.FindByNameAsync(userName);
	if (admin is null)
	{
		admin = new AppUser
		{
			UserName = userName,
			Email = email,
			FirstName = "Admin",
			LastName = "Admin",
			EmailConfirmed = true
		};

		var result = await userManager.CreateAsync(admin, password);
		if (!result.Succeeded) return;
	}

	// Admin rolünü atama
	if (!await userManager.IsInRoleAsync(admin, adminRole))
	{
		await userManager.AddToRoleAsync(admin, adminRole);
	}
}
```

### **Admin Rolü ve Yetkilendirme**

Admin kullanıcının yetkileri:
- ✅ Kullanıcı yönetimi
- ✅ Ürün yönetimi
- ✅ Kategoriler
- ✅ Rezervasyon yönetimi
- ✅ İletişim mesajlarına yanıt
- ✅ Dashboard erişimi
- ✅ Sistemi yönetimi

Controller'larda yetkilendirme:

```csharp
[Authorize(Roles = "Admin")]  // Sadece Admin erişebilir
public class UsersController : ControllerBase
{
}
```

---

## 🔌 API Endpoints

### **Kimlik Doğrulama (Auth)**

#### **Giriş (Login)**
```
POST /api/users/login
Content-Type: application/json

{
  "usernameOrEmail": "admin",
  "password": "ILK-ADMIN-SIFRESI"
}

Response:
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expireTime": "2024-12-10T15:30:00"
}
```

#### **Kullanıcı Kaydı (Admin)"**
```
POST /api/users/register
Authorization: Bearer {token}
Content-Type: application/json

{
  "email": "user@example.com",
  "userName": "baran",
  "password": "Secure123!",
  "firstName": "Baran",
  "lastName": "Gül"
}
```

---

### **Ürünler (Products)**

#### **Tüm Ürünleri Getir**
```
GET /api/products
```

#### **Ürün Detayı**
```
GET /api/products/{id}
```

#### **Ürün Oluştur (Admin)**
```
POST /api/products
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "Espresso",
  "description": "Güçlü kahve",
  "price": 15.00,
  "imageUrl": "https://...",
  "isActive": true,
  "categoryId": 1
}
```

#### **Ürün Güncelle (Admin)**
```
PUT /api/products/{id}
Authorization: Bearer {token}
Content-Type: application/json
```

#### **Ürün Sil (Admin)**
```
DELETE /api/products/{id}
Authorization: Bearer {token}
```

---

### **Kategoriler (Categories)**

#### **Tüm Kategoriler**
```
GET /api/categories
```

#### **Kategori ile Ürünleri Getir**
```
GET /api/categories/{id}/with-products
```

#### **Kategori Oluştur (Admin)**
```
POST /api/categories
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "Kahveler"
}
```

---

### **Rezervasyonlar (Reservations)**

#### **Rezervasyon Yap**
```
POST /api/reservations
Content-Type: application/json

{
  "name": "Ahmet Yılmaz",
  "email": "ahmet@example.com",
  "message": "Dış mekan tercih ederim",
  "reservationDate": "2024-12-15T00:00:00",
  "reservationTime": "19:30",
  "personCount": 4
}
```

#### **Tüm Rezervasyonları Getir (Admin)**
```
GET /api/reservations
Authorization: Bearer {token}
```

#### **Rezervasyon Durum Güncelle (Admin)**
```
PUT /api/reservations/{id}
Authorization: Bearer {token}
Content-Type: application/json

{
  "reservationStatus": 1  // 0: Pending, 1: Approved, 2: Rejected
}
```

---

### **İletişim (Contact)**

#### **Mesaj Gönder**
```
POST /api/contacts
Content-Type: application/json

{
  "name": "Mehmet Kaya",
  "email": "mehmet@example.com",
  "subject": "Fiyat Sorusu",
  "message": "Kilo kahve için fiyat nedir?"
}
```

#### **Tüm Mesajları Getir (Admin)**
```
GET /api/contacts
Authorization: Bearer {token}
```

#### **Mesajı Yanıtla (Admin)**
```
POST /api/contacts/{id}/reply
Authorization: Bearer {token}
Content-Type: application/json

{
  "adminReply": "Teşekkür ederiz. 50 TL fiyatla sahip olabilirsiniz."
}
```

---

### **Dashboard (Admin)**

#### **Dashboard İstatistikleri**
```
GET /api/dashboards
Authorization: Bearer {token}

Response:
{
  "productsCount": 15,
  "categoriesCount": 5,
  "customersCount": 48,
  "reservationsCount": 23,
  "pendingReservations": 5,
  "totalRevenue": 12500.50
}
```

---

## 🎨 Frontend Özellikleri

### **Sayfalar ve Bileşenler**

#### **1. Anasayfa (Home)**
![Carousel](./screenshots/carousel.png)

- **Slider/Carousel:** Kampanya görselleri dönen banner
- **Kategoriler Vitrin:** Popüler kategoriler
- **Öne Çıkan Ürünler:** En çok satılan ürünler
- **Müşteri Yorumları:** Yıldız puanı ile testimonials
- **Özel Teklifler:** Zaman sınırlı indirimler
- **Email Abone:** Newsletter forma

#### **2. Menü/Ürünler (Menu)**
![Menü](./screenshots/menu.png)

- Kategori filtrelemesi
- Ürün detayları (fiyat, açıklama, resim)
- Sepete ekleme (gelecek sürümde)

#### **3. Ürünler Sayfası**
![Ürünler](./screenshots/products.png)

- Tüm ürünleri listeleme
- Kategori başına filtreleme
- Resimleri ile ürün gösterimi

#### **4. Hizmetler (Services)**
![Hizmetler](./screenshots/service.png)

- Mağazanın sunduğu hizmetlerin açıklaması
- İkonlar ile görsel sunum

#### **5. Hakkında (About)**
![Hakkında](./screenshots/about.png)

- Mağaza hikayesi
- Misyon ve vizyonu
- Kurucu bilgisi

#### **6. Rezervasyon (Reservation)**
![Rezervasyonlar](./screenshots/reservations.png)

- Tarih seçimi
- Saat seçimi
- Kişi sayısı
- Form doğrulama
- Başarı/Hata mesajları

**Rezervasyon Durumları:**
- ![Pending](./screenshots/reservation-pending.png) **Beklemede:** Admin tarafından inceleniyor
- ![Approved](./screenshots/reservation-approved.png) **Onaylandı:** Rezervasyon kabul edildi

#### **7. İletişim (Contact)**
![İletişim](./screenshots/contact.png)

- Form: Ad, Email, Konu, Mesaj
- Google Maps harita entegrasyonu
- Mağaza adresi ve telefon
- İletişim bilgileri

**İletişim Mesajı Göndermek:**
![Mesaj Gönder](./screenshots/contact-message.png)

**Admin Yanıtı:**
![Admin Yanıtı](./screenshots/contact-answer.png)

#### **8. Admin Dashboard**
![Admin Dashboard](./screenshots/dashboard.png)

- Genel İstatistikler
- Beklemede Rezervasyonlar
- ![Gelen Mesajlar](./screenshots/dashboard-coming-messages.png)
- ![Müşteriler](./screenshots/dashboard-customers.png)
- ![Hizmetler](./screenshots/dashboard-services.png)
- Hızlı İşlemler

#### **9. Admin Yönetim Panelleri**

**Kullanıcılar:**
- Yeni müşteri oluşturma
- Kullanıcı listesi

**Ürünler:**
- Ürün ekleme/düzenleme/silme
- Kategori yönetimi

**Rezervasyonlar Yönetimi:**
![Rezervasyonlar Yönetimi](./screenshots/dashboard-reservations.png)
- Durumu güncelleme
- Müşteriye email gönderme

**Mesajlar Yönetimi:**
![Mesaj Detayı](./screenshots/dashboard-message-detail.png)
- Mesajlara yanıt verme
- Otomatik email gönderimi

#### **10. İstatistikler (Analytics)**

- Aylık satış grafiği
- Kategori başına ürün dağılımı
- Müşteri segmentasyonu
- Rezervasyon trendi

#### **11. 404 Sayfası**
![404 Sayfası](./screenshots/404-page.png)

#### **12. 401 Kimlik Doğrulama Hatası**
![401 Sayfası](./screenshots/401-page.png)

> Yetkisiz erişim denemesi

#### **13. 403 Yasaklanmış Erişim**
![403 Sayfası](./screenshots/403-page.png)

> Yetki yetersiz

---

## 📸 Ekran Görüntüleri

### **Müşteri Arayüzü**

| Sayfa | Resim | Açıklama |
|-------|-------|----------|
| Giriş | ![Login](./screenshots/login.png) | Kullanıcı giriş sayfası |
| Anasayfa Slider | ![Carousel](./screenshots/carousel.png) | Kampanya sliderı |
| Menü | ![Menu](./screenshots/menu.png) | Ürünler menüsü |
| Ürünler | ![Products](./screenshots/products.png) | Ürün listesi ve filtreleme |
| Hizmetler | ![Services](./screenshots/service.png) | Sunulan hizmetler |
| Hakkında | ![About](./screenshots/about.png) | Mağaza hakkında bilgi |
| İletişim | ![Contact](./screenshots/contact.png) | İletişim formu ve bilgiler |

### **Rezervasyon Sistemi**

| Durum | Resim | Açıklama |
|-------|-------|----------|
| Beklemede | ![Pending](./screenshots/reservation-pending.png) | Rezervasyon işleniyor |
| Onaylandı | ![Approved](./screenshots/reservation-approved.png) | Rezervasyon kabul edildi |
| Mesaj Gönder | ![Message](./screenshots/contact-message.png) | Müşteri mesajı formu |
| Admin Yanıtı | ![Reply](./screenshots/contact-answer.png) | Admin tarafından yapılan yanıt |

### **Admin Dashboard**

| Özellik | Resim | Açıklama |
|---------|-------|----------|
| Ana Sayfa | ![Dashboard](./screenshots/dashboard.png) | Genel istatistikler ve özet |
| Gelen Mesajlar | ![Messages](./screenshots/dashboard-coming-messages.png) | Müşteri mesajları |
| Müşteriler | ![Customers](./screenshots/dashboard-customers.png) | Müşteri listesi |
| Hizmetler | ![Services](./screenshots/dashboard-services.png) | Hizmet yönetimi |
| Rezervasyonlar | ![Reservations](./screenshots/dashboard-reservations.png) | Rezervasyon yönetimi |
| Mesaj Detayı | ![Message Detail](./screenshots/dashboard-message-detail.png) | Mesaj detayları ve yanıt |

### **Hata Sayfaları**

| Kod | Resim | Açıklama |
|-----|-------|----------|
| 404 | ![404](./screenshots/404-page.png) | Sayfa bulunamadı |
| 401 | ![401](./screenshots/401-page.png) | Kimlik doğrulama hatası |
| 403 | ![403](./screenshots/403-page.png) | Erişim reddedildi |

### **Email Şablonları**

| Tipi | Resim | Açıklama |
|------|-------|----------|
| Özel Teklif | ![Special Offer Mail](./screenshots/special-offer-mail.png) | Email ile gönderilen kampanya |
| Abone | ![Subscriber Mail](./screenshots/subsriber-mail.png) | Newsletter abonesi maili |

---

## 🔐 Güvenlik

### **JWT Token Yapısı**

```json
{
  "header": {
	"alg": "HS256",
	"typ": "JWT"
  },
  "payload": {
	"sub": "1",
	"name": "admin",
	"email": "admin@example.com",
	"roles": ["Admin"],
	"iat": 1702200000,
	"exp": 1702200600
  },
  "signature": "..."
}
```

### **Token Süresi**

- **Varsayılan Süresi:** 10 dakika (appsettings.json'da ExpireInMinutes)
- **Token Yenileme:** Yeni oturum açılması gereklidir

### **Şifre Güvenliği**

- **Hashing:** ASP.NET Identity tarafından otomatik olarak şifrelenir
- **Email Validasyonu:** Unique email zorunluluğu
- **Password Policy:** Karmaşık şifre gereklilikleri

---

## 🛠️ Troubleshooting

### **Veritabanı Bağlantı Hatası**

```
Error: SqlException: Cannot open server
```

**Çözüm:**
1. SQL Server kontrolü yapın: `services.msc`
2. SqlLocalDB ayarını kontrol edin
3. ConnectionString'i düzenleyin:
```json
"DefaultConnection": "Server=(LocalDb)\\mssqllocaldb;Database=CoffeeShopDb;..."
```

---

### **JWT Validation Hatası**

```
Error: Unable to validate the token
```

**Çözüm:**
1. `JwtOptions:Key` değer kontrol edin (en az 32 karakter)
2. Backend ve Frontend'deki token timeout'u senkronize edin
3. Clock sync kontrol edin

---

### **Email Gönderme Hatası**

```
Error: Authentication failed
```

**Çözüm:**
1. Gmail Uygulama Şifresi doğru mu?
2. 2-Faktor Kimlik Doğrulama aktif mi?
3. SMTP Port (587) açık mı?
4. Email adresi doğru mu?

---

### **CORS Hatası**

```
Error: Access to XMLHttpRequest blocked by CORS policy
```

**Çözüm:**
1. Backend'de CORS ayarını kontrol edin (ServiceExtensions.cs)
2. Frontend URL'si eklenmiş mi?
```csharp
policy.WithOrigins("http://localhost:4200")
```

---

## 📚 Eklenmiş Paketler

| Paket | Versiyon | Amaç |
|-------|----------|------|
| Microsoft.EntityFrameworkCore.SqlServer | 8.0 | SQL Server Desteği |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 8.0 | Identity Framework |
| System.IdentityModel.Tokens.Jwt | 7.0 | JWT Token |
| MailKit | 4.0 | Email Gönderimi |
| AutoMapper | 13.0 | DTO Mapping |
| FluentValidation | 11.0 | Model Validasyon |

---

## 🚀 Dağıtım (Deployment)

### **Azure'a Dağıtım**

1. **API Yayınlama:**
```powershell
dotnet publish -c Release
```

2. **Frontend Build:**
```powershell
ng build --configuration production
```

3. **Azure App Service oluşturma:**
```powershell
az webapp create --resource-group myResourceGroup --plan myAppServicePlan --name myCoffeeApp
```

---


## 📋 Hızlı Referans Komutları

```powershell
# Backend kurulum
cd JWT/JwtWithIdentity.API
dotnet restore
dotnet ef database update
dotnet run

# Frontend kurulum
cd CoffeeShopApp/CoffeeShop-ui
npm install
ng serve

# API Test
curl -X POST https://localhost:5001/api/users/login

# Veritabanı migration oluştur
dotnet ef migrations add YourMigrationName -o Migrations

# Publish etme
dotnet publish -c Release
```

---


