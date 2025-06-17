<div align="center">
  <img src="YurttaYika.Web/wwwroot/img/favicon.svg" alt="" width="88" />
  <h1>Yurtta Yıka</h1>
  <p>Yurt çamaşırhaneleri için randevu ve QR kodlu bilet sistemi.</p>
  <p><a href="https://yurttayika.runasp.net"><strong>yurttayika.runasp.net</strong></a></p>

  <img src="https://img.shields.io/badge/C%23_14-512BD4?style=for-the-badge" alt="C# 14" />
  <img src="https://img.shields.io/badge/.NET_10-512BD4?style=for-the-badge&amp;logo=dotnet&amp;logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/ASP.NET_Core_MVC-5C2D91?style=for-the-badge&amp;logo=dotnet&amp;logoColor=white" alt="ASP.NET Core MVC" />
  <img src="https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge" alt="SQL Server" />
  <img src="https://img.shields.io/badge/ADO.NET-512BD4?style=for-the-badge&amp;logo=dotnet&amp;logoColor=white" alt="ADO.NET" />
  <img src="https://img.shields.io/badge/AutoMapper-BE161D?style=for-the-badge" alt="AutoMapper" />
  <img src="https://img.shields.io/badge/BCrypt-1F2A3A?style=for-the-badge" alt="BCrypt" />
  <img src="https://img.shields.io/badge/Sass-CC6699?style=for-the-badge&amp;logo=sass&amp;logoColor=white" alt="Sass" />
  <img src="https://img.shields.io/badge/JavaScript-F7DF1E?style=for-the-badge&amp;logo=javascript&amp;logoColor=black" alt="JavaScript" />
  <img src="https://img.shields.io/badge/Google_OAuth-4285F4?style=for-the-badge&amp;logo=google&amp;logoColor=white" alt="Google OAuth" />
  <img src="https://img.shields.io/badge/Microsoft_OAuth-0078D4?style=for-the-badge" alt="Microsoft OAuth" />
  <img src="https://img.shields.io/badge/MailKit_%2B_Gmail-EA4335?style=for-the-badge&amp;logo=gmail&amp;logoColor=white" alt="MailKit ve Gmail" />
  <img src="https://img.shields.io/badge/QRCoder-138A8A?style=for-the-badge" alt="QRCoder" />
  <img src="https://img.shields.io/badge/Serilog-1F2A3A?style=for-the-badge" alt="Serilog" />
  <img src="https://img.shields.io/badge/GitHub_Actions-2088FF?style=for-the-badge&amp;logo=githubactions&amp;logoColor=white" alt="GitHub Actions" />
  <img src="https://img.shields.io/badge/MonsterASP.NET-2E8B4F?style=for-the-badge" alt="MonsterASP.NET" />
</div>

## Özet

Yurtta Yıka, yurtta kalan öğrencinin çamaşırhanedeki boş makineyi telefonundan görüp kendine uygun saate randevu almasını sağlar. Randevu, sinema bileti gibi QR kodlu bir bilete dönüşür; çamaşırhane görevlisi girişte bileti okutur. Yurt yöneticisi çamaşırhanesini, makinelerini ve kurallarını kendisi düzenler.

Bir üniversite dersinin final ödevi olarak başlayan proje baştan tasarlanıp yeniden yazıldı. Ticari amacı yoktur ve hiçbir resmî kurumla bağlantısı bulunmaz.

## Ekran Görüntüleri


**Tanıtım sayfası**

![Tanıtım sayfası](.github/screenshots/01-landing.webp)


**Makine seçimi**

![Randevu alırken yerleşim üzerinden makine seçimi](.github/screenshots/02-booking.webp)


**QR kodlu bilet**

![QR kodlu bilet](.github/screenshots/03-ticket.webp)


**Yurt yöneticisi paneli**

![Yurt yöneticisinin genel bakış sayfası](.github/screenshots/04-dashboard.webp)


**Çamaşırhane yerleşimi**

![Sürükle bırak yerleşim düzenleyici](.github/screenshots/05-layout.webp)


## Öne Çıkan Özellikler

* **Yerleşim üzerinden makine seçimi:** Öğrenci çamaşırhaneyi, işlemi, tarihi ve saati seçer; makineyi çamaşırhanenin gerçek yerleşimi üzerinde görüp işaretler. Yıkama ve kurutma art arda tek işlemde alınabilir.
* **Çift randevu engeli:** Aynı makine ve saat için yarışan isteklerden yalnızca biri kazanır. Koruma veritabanındadır: prosedürdeki kilit ve koşullu unique index.
* **QR kodlu bilet:** Bilet tahmin edilemeyen bir anahtar ve 8 karakterlik bir kod taşır, kişisel veri taşımaz. Görevli bileti kamerayla okutur veya kodu elle girer.
* **Sürükle bırak yerleşim:** Yönetici makine, masa, kapı ve pencereleri ızgara üzerinde fareyle, dokunarak veya klavyeyle yerleştirir. Makineler üst üste konabilir.
* **Yurda özel kurallar:** Çalışma saatleri, kapalı günler, seans süresi, günlük hak, iptal sınırı ve gelinmeyen randevuların sonucu her yurt için ayrı belirlenir.
* **Yurt sınırı:** Her kullanıcı yalnızca kendi yurdunun verisine ulaşır. Yurt bilgisi istekten okunmaz, oturumdaki kullanıcıdan bulunur.
* **Kişisel veriler:** T.C. kimlik numarası saklanmaz; yalnızca anahtarlı özeti ve son iki hanesi tutulur. Şifreler BCrypt ile özetlenir.
* **Tek tasarım dili:** Bütün ekranlar aynı Tag Helper bileşenlerini ve Sass değişkenlerini kullanır. Harici bir arayüz framework'ü yoktur.

## Roller

| Rol | Yapabildikleri |
|---|---|
| Süper Admin | Yurt açar, yurt yöneticisi atar, sistem duyurusu yayımlar, iletişim mesajlarını okur |
| Yurt Yöneticisi | Çamaşırhaneleri, makineleri, kuralları, görevlileri, öğrenci başvurularını ve yurt duyurularını yönetir |
| Görevli | Bilet okutur, günün randevularını görür, arıza bildirir |
| Öğrenci | Yurduna başvurur, randevu alır, biletini gösterir, randevusunu iptal eder |

## Sistem Mimarisi

![Sistem mimarisi: tarayıcı, Web, Service, Repository, Infrastructure ve Entity katmanları, SQL Server, Gmail ve OAuth sağlayıcıları](.github/architecture.svg)

* **Tek uygulama, katmanlı mimari.** Bağımlılık yukarıdan aşağıyadır; iş kuralları ve transaction sınırı yalnızca `Service` katmanındadır.
* **Veritabanına yalnızca stored procedure ve function'larla erişilir.** ORM kullanılmaz; şema sürümlü script'lerdedir.
* **Zaman UTC saklanır,** Türkiye saatine tek bir yerde çevrilir. Tamamlanan ve gelinmeyen randevular arka plan işi olmadan, okunurken saate göre hesaplanır.

## Veritabanı Şeması

![Veritabanı şeması: 18 tablo, sütunları ve aralarındaki ilişkiler](.github/database.svg)

* Her tabloda ayrıca `created_at`, `updated_at` ve `deleted_at` sütunları vardır; kayıtlar silinmez, `deleted_at` ile işaretlenir.
* `users` tablosuna birden fazla anahtarla bağlanan tablolarda (`checked_in_by_id`, `reviewed_by_id` gibi) ilişki tek çizgiyle gösterilir.
* `dormitory_id` değeri boş olan duyuru, bütün yurtlara gösterilen sistem duyurusudur.

## Proje Yapısı

```text
yurtta-yika/
├── YurttaYika.Web/             # Controller, Razor view, Tag Helper, Sass ve JavaScript
│   ├── TagHelpers/             # Ortak arayüz bileşenleri
│   ├── Styles/                 # Tasarım değişkenleri ve bileşen stilleri
│   └── wwwroot/js/             # ES modülleri
├── YurttaYika.Service/         # İş kuralları, hata kodları, eşlemeler
├── YurttaYika.Repository/      # ADO.NET erişimi ve UnitOfWork
│   └── Scripts/                # Sürümlü SQL script'leri (tablolar, prosedürler, fonksiyonlar, başlangıç verisi)
├── YurttaYika.Infrastructure/  # E-posta, Google ve Microsoft girişi, QR, cache
├── YurttaYika.Entity/          # Modeller, DTO'lar, enum'lar
├── .github/workflows/          # Her push'ta derleme ve yayın
├── CITATION.cff                # Kaynak gösterme bilgisi
└── LICENSE
```

## Kurulum ve Çalıştırma

Gereksinimler: [.NET 10 SDK](https://dotnet.microsoft.com/download) ve SQL Server (Express yeterlidir). Sass derlemesi `dotnet build` içinde yapılır, Node.js gerekmez.

### 1. Veritabanı

Veritabanını oluşturup script'leri sırayla çalıştırın:

```bash
sqlcmd -S .\SQLEXPRESS -E -C -Q "CREATE DATABASE [yurtta-yika-dev-db] COLLATE Turkish_CI_AS"
cd YurttaYika.Repository/Scripts
sqlcmd -S .\SQLEXPRESS -E -C -b -I -f 65001 -d yurtta-yika-dev-db -i V1__init.sql
sqlcmd -S .\SQLEXPRESS -E -C -b -I -f 65001 -d yurtta-yika-dev-db -i V2__procedures.sql
sqlcmd -S .\SQLEXPRESS -E -C -b -I -f 65001 -d yurtta-yika-dev-db -i V3__functions.sql
sqlcmd -S .\SQLEXPRESS -E -C -b -I -f 65001 -d yurtta-yika-dev-db -i V5__seed_data.sql
```

### 2. Ayarlar

`YurttaYika.Web/appsettings.json` boş bir şablondur. Aynı klasörde `appsettings.Development.json` adıyla kopyalayıp doldurun; bu dosya depoya girmez.

| Bölüm | Değer |
|---|---|
| `ConnectionStrings` | SQL Server bağlantısı |
| `OAuthSettings` | Google ve Microsoft istemci bilgileri, dönüş yolları |
| `MailSettings` | Gmail adresi ve uygulama şifresi |
| `SecuritySettings` | Kimlik özeti anahtarı: Base64 biçiminde en az 32 rastgele bayt |
| `AutoMapperSettings` | AutoMapper lisans anahtarı (geliştirmede boş kalabilir) |
| `AppSettings` | Uygulamanın adresi: `https://localhost:7128` |

### 3. Uygulama

```bash
dotnet run --project YurttaYika.Web --launch-profile https
```

Uygulama [https://localhost:7128](https://localhost:7128) adresinde açılır.

### 4. İlk giriş

`V5__seed_data.sql` ilk süper admini şifresiz ekler. Script'teki e-posta adresini kendi adresinizle değiştirin, sonra giriş sayfasındaki **Şifremi Unuttum** bağlantısıyla şifrenizi belirleyin. Bunun için `MailSettings` dolu olmalıdır.

## Kaynak Gösterme

Projeyi bir çalışmada kullanırsanız [CITATION.cff](CITATION.cff) dosyasındaki bilgiyle atıf yapabilirsiniz.

## Lisans

Kaynak kod [MIT](LICENSE) lisanslıdır.
