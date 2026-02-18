# DenTracking

DenTracking, dis ve agiz sagligi takibini kolaylastirmak icin gelistirilmis .NET 8 tabanli bir uygulamadir. Cozum; API, MVC Web, Business, Data ve Domain katmanlariyla temiz ayrismaya sahiptir. Ek olarak React tabanli bir UI istemcisi (`den-tracking-ui`) bulunur.

## Mimari
- `DenTracking.Api`: ASP.NET Core Web API, JWT auth, Swagger, SMTP test endpoint
- `DenTracking.Web`: ASP.NET Core MVC (mevcut web arayuzu)
- `DenTracking.Business`: is kurallari, servisler, DTO, validasyonlar
- `DenTracking.Data`: EF Core DbContext + migrations
- `DenTracking.Domain`: entity ve domain modelleri
- `den-tracking-ui` (opsiyonel): Vite + React + TypeScript istemci

## Teknolojiler
- ASP.NET Core 8
- Entity Framework Core 8
- SQL Server (SQLEXPRESS)
- Swagger (Swashbuckle)
- SMTP (Gmail App Password)

## Gereksinimler
- .NET SDK 8+
- SQL Server / SQLEXPRESS
- Node.js 20+ (UI kullanilacaksa)
- `dotnet-ef` araci (DB update icin)

## Calistirma
### API
```bash
dotnet run --project .\DenTracking.Api
```
- Swagger: `https://localhost:7091/swagger` veya `http://localhost:5091/swagger`
- SMTP test endpoint: `GET /api/auth/test-email?toEmail=...`

### Web (MVC)
```bash
dotnet run --project .\DenTracking.Web
```

### UI (opsiyonel)
```bash
cd .\den-tracking-ui
npm install
npm run dev
```

## Build
```bash
dotnet clean
dotnet build DenTracking.sln
```

UI build dogrulama (opsiyonel):
```bash
cd .\den-tracking-ui
npm ci
npm run build
```

## Veritabani / Migration
Connection string ornegi:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=DenTrackingDb;Integrated Security=True;TrustServerCertificate=True;"
}
```

EF migration komutlari (cozum kokunden):
```bash
dotnet ef database update -p .\DenTracking.Data -s .\DenTracking.Api
dotnet ef database update -p .\DenTracking.Data -s .\DenTracking.Web
```

Not: API veya Web startup secimine gore uygun komutu kullanin.

## SMTP Kurulumu (User-Secrets)
Gercek bilgiler repoya yazilmaz. Asagidaki komutlari kullanin:

```bash
dotnet user-secrets init --project DenTracking.Api
dotnet user-secrets set "Smtp:Host" "smtp.gmail.com" --project DenTracking.Api
dotnet user-secrets set "Smtp:Port" "587" --project DenTracking.Api
dotnet user-secrets set "Smtp:EnableSsl" "true" --project DenTracking.Api
dotnet user-secrets set "Smtp:Username" "..." --project DenTracking.Api
dotnet user-secrets set "Smtp:Password" "..." --project DenTracking.Api
dotnet user-secrets set "Smtp:FromEmail" "..." --project DenTracking.Api
dotnet user-secrets set "Smtp:FromName" "DenTracking" --project DenTracking.Api
```

Ayrica JWT/guvenlik key de user-secrets ile verilmelidir:
```bash
dotnet user-secrets set "Jwt:Key" "REPLACE_WITH_32_PLUS_CHAR_SECRET" --project DenTracking.Api
dotnet user-secrets set "Security:EncryptionKey" "REPLACE_WITH_STRONG_KEY" --project DenTracking.Api
```

## Guvenlik Notlari
- `appsettings*.json` dosyalarinda sadece placeholder degerler tutulur.
- Gercek SMTP/JWT/Encryption secret degerleri sadece user-secrets veya guvenli ortam degiskenlerinde saklanir.
- `appsettings.*.json` dosyalari bilerek repoda tutulur (template/konfig ornegi olarak).

## Neler Yapildi
- API + Web + Business/Data/Domain yapisi tek cozumde birlestirildi.
- JWT tabanli API auth ve Swagger entegrasyonu eklendi.
- SMTP hatalarinda kayit rollback edilmeyecek sekilde register akisi guclendirildi.
- Development icin `test-email` endpoint ile SMTP diagnostigi eklendi.
- Secrets temizligi, `.gitignore` ve dokumantasyon duzenlendi.
