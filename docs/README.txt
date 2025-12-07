===============================================================================
                              KAKU CMS WEB API
                          Content Management System
===============================================================================

ICINDEKILER
===============================================================================
1. Proje Hakkinda
2. Mimari ve Teknolojiler
3. Kurulum ve Calistirma
4. Veritabani Yapilandirmasi
5. Guvenlik Yapilandirmasi
6. API Endpoint'leri
7. Authentication & Authorization
8. Gelistirme Notlari
9. Production Deployment
10. Sorun Giderme
11. Unit Testing
12. Health Checks
13. Rate Limiting
14. API Versioning


1. PROJE HAKKINDA
===============================================================================
KakuCms.Web, modern web uygulamalari icin gelistirilmis guclu ve esnek bir 
icerik yonetim sistemidir (CMS). Clean Architecture prensipleri ile tasarlanmis, 
CQRS pattern kullanarak gelistirilmistir.

Temel Ozellikler:
  - Blog post ve sayfa yonetimi
  - Kategori ve etiket sistemi
  - Medya dosyasi yonetimi (resim, video, audio)
  - Slider yonetimi
  - Tema ve reklam ayarlari
  - JWT tabanli authentication
  - Soft delete ozelligi
  - Audit trail (kim ne zaman olusturdu/degistirdi)
  - RESTful API architecture
  - Health checks
  - Rate limiting
  - API versioning


2. MIMARI VE TEKNOLOJILER
===============================================================================

Mimari Yapi: Clean Architecture
-------------------------------------------------------------------------------
  +-------------------------------------------------------------+
  |                   Presentation Layer                        |
  |              (KakuCms.WebApi)                              |
  |  - Controllers                                              |
  |  - Middleware (Exception Handling)                         |
  |  - API Configuration                                       |
  +-------------------------------------------------------------+
                          ^
                          |
  +-------------------------------------------------------------+
  |              Infrastructure Layer                           |
  |  - KakuCms.Persistence (EF Core, Repositories)             |
  |  - KakuCms.Infrastructure (Security, External Services)    |
  +-------------------------------------------------------------+
                          ^
                          |
  +-------------------------------------------------------------+
  |                   Application Layer                         |
  |              (KakuCms.Application)                         |
  |  - CQRS (Commands, Queries)                                |
  |  - MediatR Handlers                                        |
  |  - Validators (FluentValidation)                          |
  |  - DTOs                                                    |
  |  - Behaviors (Validation, Logging)                        |
  +-------------------------------------------------------------+
                          ^
                          |
  +-------------------------------------------------------------+
  |                    Domain Layer                             |
  |              (KakuCms.Domain)                              |
  |  - Entities (Rich Domain Models)                           |
  |  - Value Objects                                           |
  |  - Enums                                                   |
  |  - Domain Interfaces                                       |
  +-------------------------------------------------------------+

Kullanilan Teknolojiler:
-------------------------------------------------------------------------------
  - .NET 8.0
  - ASP.NET Core Web API
  - Entity Framework Core (SQL Server)
  - MediatR (CQRS Pattern)
  - FluentValidation
  - AutoMapper
  - JWT Bearer Authentication
  - Serilog (Structured Logging)
  - BCrypt.Net (Password Hashing)
  - Swagger/OpenAPI
  - xUnit (Unit Testing)
  - AspNetCore.HealthChecks
  - AspNetCoreRateLimit


3. KURULUM VE CALISTIRMA
===============================================================================

Gereksinimler:
-------------------------------------------------------------------------------
  - .NET 8.0 SDK veya uzeri
  - SQL Server 2019 veya uzeri (veya SQL Server Express)
  - Visual Studio 2022 / Visual Studio Code / Rider
  - Git (opsiyonel)

Kurulum Adimlari:
-------------------------------------------------------------------------------

1. Projeyi klonlayin veya indirin:
   ---------------------------------------------------------------------
   git clone <repository-url>
   cd KakuCms.Web

2. NuGet paketlerini geri yukleyin:
   ---------------------------------------------------------------------
   dotnet restore

3. Veritabani baglanti ayarlarini yapilandirin (bkz. Bolum 4)

4. Veritabani migration'larini uygulayın:
   ---------------------------------------------------------------------
   cd src/Presentation/KakuCms.WebApi
   dotnet ef database update

5. Projeyi calistirin:
   ---------------------------------------------------------------------
   dotnet run --project src/Presentation/KakuCms.WebApi

6. Tarayicinizda Swagger UI'yi acin:
   ---------------------------------------------------------------------
   https://localhost:7XXX/swagger

7. Health check endpoint'ini kontrol edin:
   ---------------------------------------------------------------------
   https://localhost:7XXX/health


4. VERITABANI YAPILANDIRMASI
===============================================================================

GUVENLIK UYARISI: Connection string'leri asla kaynak koduna commit etmeyin!
-------------------------------------------------------------------------------

Development Ortami icin User Secrets Kullanimi (ONERILEN):
-------------------------------------------------------------------------------
cd src/Presentation/KakuCms.WebApi
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=KakuCmsDB;Trusted_Connection=True;TrustServerCertificate=True"

Alternatif: appsettings.Development.json dosyasini duzenleyin:
-------------------------------------------------------------------------------
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=KakuCmsDB;Trusted_Connection=True;TrustServerCertificate=True"
  }
}

Production Ortami icin Environment Variables kullanin:
-------------------------------------------------------------------------------
Windows:
  set ConnectionStrings__DefaultConnection=Server=...;Database=...;User Id=...;Password=...

Linux/macOS:
  export ConnectionStrings__DefaultConnection="Server=...;Database=...;User Id=...;Password=..."

Azure App Service:
  Application Settings -> Connection Strings -> Add Connection String


Yeni Migration Olusturma:
-------------------------------------------------------------------------------
cd src/Presentation/KakuCms.WebApi
dotnet ef migrations add YourMigrationName --project ../../Infrastructure/KakuCms.Persistence
dotnet ef database update


5. GUVENLIK YAPILANDIRMASI
===============================================================================

JWT Configuration:
-------------------------------------------------------------------------------
PRODUCTION'DA MUTLAKA DEGISTIRIN!

Development icin appsettings.Development.json:
{
  "Jwt": {
    "Issuer": "KakuCms",
    "Audience": "KakuCmsAdmin",
    "Key": "YOUR_SECRET_KEY_AT_LEAST_32_CHARACTERS_LONG",
    "ExpiresMinutes": 60
  }
}

Production icin ENVIRONMENT VARIABLES kullanin:
  Jwt__Key=<strong-random-key-from-key-vault>
  Jwt__Issuer=KakuCms
  Jwt__Audience=KakuCmsAdmin
  Jwt__ExpiresMinutes=30

JWT Key Olusturma (Onerilen):
-------------------------------------------------------------------------------
PowerShell'de rastgele key olusturma:
  -bor ([char[]]([char]33..[char]95) + [char[]]([char]97..[char]122) | Get-Random -Count 64) -join ''

Veya online araclar:
  https://generate-random.org/api-token-generator


CORS Configuration:
-------------------------------------------------------------------------------
Production'da "AllowAll" KULLANMAYIN!

Program.cs'de CORS politikasini production icin guncelleyin:

builder.Services.AddCors(options =>
{
    options.AddPolicy("ProductionPolicy", policy =>
    {
        policy.WithOrigins(
            "https://yourdomain.com",
            "https://www.yourdomain.com"
        )
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials();
    });
});


6. API ENDPOINT'LERI
===============================================================================

Public Endpoints (Authentication gerektirmez):
-------------------------------------------------------------------------------
Authentication:
  POST   /api/v1/Auth/login         - Kullanici girisi
  POST   /api/v1/Auth/register      - Yeni kullanici kaydi

Posts:
  GET    /api/v1/Posts              - Tum postlari listele (paginated)
  GET    /api/v1/Posts/{id}         - Post detayi

Categories:
  GET    /api/v1/Categories/tree    - Kategori agaci
  GET    /api/v1/Categories/{id}    - Kategori detayi

Tags:
  GET    /api/v1/Tags               - Tum etiketler
  GET    /api/v1/Tags/{id}          - Etiket detayi

Pages:
  GET    /api/v1/Pages              - Tum sayfalar
  GET    /api/v1/Pages/{id}         - Sayfa detayi
  GET    /api/v1/Pages/by-slug/{slug} - Slug ile sayfa

Sliders:
  GET    /api/v1/Sliders            - Tum slider'lar
  GET    /api/v1/Sliders/{id}       - Slider detayi

Settings:
  GET    /api/v1/Settings/theme     - Tema ayarlari
  GET    /api/v1/Settings/home-sections - Ana sayfa bolum gorunurlugu

Health & Monitoring:
  GET    /health                    - Genel saglik durumu
  GET    /health/ready              - Hazirlik durumu
  GET    /health/live               - Canlilik durumu


Protected Endpoints (JWT Authentication gerektirir):
-------------------------------------------------------------------------------
Posts:
  POST   /api/v1/Posts              - Yeni post olustur
  PUT    /api/v1/Posts/{id}         - Post guncelle
  DELETE /api/v1/Posts/{id}         - Post sil (soft delete)

Categories:
  POST   /api/v1/Categories         - Yeni kategori
  PUT    /api/v1/Categories/{id}    - Kategori guncelle
  DELETE /api/v1/Categories/{id}    - Kategori sil

Tags:
  POST   /api/v1/Tags               - Yeni etiket
  PUT    /api/v1/Tags/{id}          - Etiket guncelle
  DELETE /api/v1/Tags/{id}          - Etiket sil

Pages:
  POST   /api/v1/Pages              - Yeni sayfa
  PUT    /api/v1/Pages/{id}         - Sayfa guncelle
  POST   /api/v1/Pages/{id}/publish - Sayfayi yayinla
  DELETE /api/v1/Pages/{id}         - Sayfa sil

Sliders:
  POST   /api/v1/Sliders            - Yeni slider
  PUT    /api/v1/Sliders/{id}       - Slider guncelle
  POST   /api/v1/Sliders/{id}/items - Slider'a item ekle
  DELETE /api/v1/Sliders/{id}       - Slider sil

Media:
  POST   /api/v1/Media/upload       - Dosya yukle (max 50MB)
  GET    /api/v1/Media              - Medya dosyalari listesi
  DELETE /api/v1/Media/{id}         - Medya dosyasi sil

Settings:
  PUT    /api/v1/Settings/theme     - Tema ayarlarini guncelle
  PUT    /api/v1/Settings/ads       - Reklam ayarlarini guncelle
  PUT    /api/v1/Settings/home-sections - Ana sayfa bolum ayarlari


7. AUTHENTICATION & AUTHORIZATION
===============================================================================

Login Islemi:
-------------------------------------------------------------------------------
1. POST /api/v1/Auth/login endpoint'ine istek gonderin:

   Request:
   {
     "userName": "admin",
     "password": "your_password"
   }

   Response (200 OK):
   {
     "succeeded": true,
     "data": {
       "token": "eyJhbGciOiJIUzI1NiIs...",
       "userName": "admin",
       "expiresAt": "2025-12-06T12:00:00Z"
     }
   }

2. Token'i sonraki isteklerde Authorization header'inda kullanin:
   Authorization: Bearer eyJhbGciOiJIUzI1NiIs...


Kullanici Kaydi:
-------------------------------------------------------------------------------
POST /api/v1/Auth/register

Request:
{
  "userName": "newuser",
  "email": "user@example.com",
  "password": "SecurePassword123!",
  "displayName": "New User"
}


Protected Endpoint Cagrisi Ornegi:
-------------------------------------------------------------------------------
curl -X POST "https://localhost:7xxx/api/v1/Posts" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "My First Post",
    "slug": "my-first-post",
    "content": "This is the content...",
    "authorId": "user-guid-here"
  }'


8. GELISTIRME NOTLARI
===============================================================================

Proje Yapisi:
-------------------------------------------------------------------------------
KakuCms.Web/
+-- src/
|   +-- Core/
|   |   +-- KakuCms.Domain/          
|   |   +-- KakuCms.Application/     
|   +-- Infrastructure/
|   |   +-- KakuCms.Persistence/     
|   |   +-- KakuCms.Infrastructure/  
|   +-- Presentation/
|       +-- KakuCms.WebApi/          
+-- test/
|   +-- KakuCms.Application.Tests/
|   +-- KakuCms.Domain.Tests/
+-- docs/
    +-- README.txt


Kullanilan Design Pattern'ler:
-------------------------------------------------------------------------------
  - Clean Architecture
  - CQRS (Command Query Responsibility Segregation)
  - Repository Pattern
  - Unit of Work Pattern
  - Mediator Pattern (MediatR)
  - Result Pattern
  - Factory Pattern
  - Specification Pattern (partially)
  - Pipeline Behavior Pattern


Yeni Feature Ekleme:
-------------------------------------------------------------------------------
1. Domain Entity olustur (KakuCms.Domain/Entities/)
2. Repository interface ve implementation ekle
3. Commands ve Queries olustur (KakuCms.Application/Features/)
4. Validators ekle (FluentValidation)
5. Handlers yaz
6. Controller endpoint'lerini ekle
7. Migration olustur ve uygula
8. Unit test'ler yaz


9. PRODUCTION DEPLOYMENT
===============================================================================

Deployment Checklist:
-------------------------------------------------------------------------------
  [ ] Connection string'leri environment variables'a tasidınız mi?
  [ ] JWT Secret Key'i guvenli bir yerden (Key Vault) aliyor musunuz?
  [ ] CORS politikasini production domain'leriyle kisitladiniz mi?
  [ ] Exception middleware production-safe mi? (detaylar gizli mi?)
  [ ] HTTPS zorunlu mu?
  [ ] Rate limiting eklediniz mi?
  [ ] Health check endpoint'leri var mi?
  [ ] Logging production'a uygun yapilandirildi mi?
  [ ] Database backup stratejisi belirlendi mi?
  [ ] Unit test coverage yeterli mi?


Docker ile Deployment:
-------------------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Presentation/KakuCms.WebApi/KakuCms.WebApi.csproj", "Presentation/KakuCms.WebApi/"]
COPY ["src/Core/KakuCms.Application/KakuCms.Application.csproj", "Core/KakuCms.Application/"]
COPY ["src/Core/KakuCms.Domain/KakuCms.Domain.csproj", "Core/KakuCms.Domain/"]
COPY ["src/Infrastructure/KakuCms.Persistence/KakuCms.Persistence.csproj", "Infrastructure/KakuCms.Persistence/"]
COPY ["src/Infrastructure/KakuCms.Infrastructure/KakuCms.Infrastructure.csproj", "Infrastructure/KakuCms.Infrastructure/"]
RUN dotnet restore "Presentation/KakuCms.WebApi/KakuCms.WebApi.csproj"
COPY src/ .
WORKDIR "/src/Presentation/KakuCms.WebApi"
RUN dotnet build "KakuCms.WebApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "KakuCms.WebApi.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "KakuCms.WebApi.dll"]


Azure App Service Deployment:
-------------------------------------------------------------------------------
1. Visual Studio'da projeye sag tiklayin
2. "Publish" secin
3. Azure App Service hedef secin
4. Connection string'i ve JWT ayarlarini Application Settings'e ekleyin
5. Publish


10. SORUN GIDERME
===============================================================================

"Could not find a part of the path" hatasi:
-------------------------------------------------------------------------------
Cozum: wwwroot/uploads klasorunu manuel olusturun veya uygulama otomatik 
        olusturacak sekilde FileUpload kodunu kontrol edin.


"A connection was successfully established... but failed during login":
-------------------------------------------------------------------------------
Cozum: Connection string'e "TrustServerCertificate=True" ekleyin.


"401 Unauthorized" hatasi:
-------------------------------------------------------------------------------
Cozum:
  - JWT token'inizin suresi dolmus olabilir, yeniden login olun
  - Authorization header formati: "Bearer {token}"
  - appsettings'deki Jwt ayarlarini kontrol edin


Migration hatasi:
-------------------------------------------------------------------------------
Cozum:
  cd src/Presentation/KakuCms.WebApi
  dotnet ef database drop
  dotnet ef database update


"The JSON value could not be converted" hatasi:
-------------------------------------------------------------------------------
Cozum: Request body'nizin JSON formatini ve property isimlerini (camelCase) 
       kontrol edin.


"429 Too Many Requests" hatasi:
-------------------------------------------------------------------------------
Cozum: Rate limit'e takildiniz. Bekleme suresi response header'inda 
       "Retry-After" olarak belirtilmistir.


Log Dosyalari:
-------------------------------------------------------------------------------
Log dosyalari su konumda:
  src/Presentation/KakuCms.WebApi/logs/log-YYYYMMDD.txt

Hatalari analiz etmek icin bu dosyalari inceleyin.


11. UNIT TESTING
===============================================================================

Test Calistirma:
-------------------------------------------------------------------------------
Tum testleri calistir:
  dotnet test

Belirli bir test projesini calistir:
  dotnet test test/KakuCms.Application.Tests

Code coverage raporu olustur:
  dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover


Test Yapisi:
-------------------------------------------------------------------------------
Application Tests:
  - Command Handler testleri
  - Query Handler testleri
  - Validator testleri
  - Behavior testleri

Domain Tests:
  - Entity davranis testleri
  - Value Object testleri
  - Domain logic testleri


12. HEALTH CHECKS
===============================================================================

Health Check Endpoints:
-------------------------------------------------------------------------------
GET /health
  Genel saglik durumu (database, memory, disk)
  Response: Healthy, Degraded, Unhealthy

GET /health/ready
  Uygulama istekleri kabul etmeye hazir mi?
  Kubernetes readiness probe icin kullanilabilir

GET /health/live
  Uygulama calisiyor mu?
  Kubernetes liveness probe icin kullanilabilir


Health Check Yapisi:
-------------------------------------------------------------------------------
- SQL Server baglantisi kontrol edilir
- Memory kullanimi kontrol edilir
- Disk alani kontrol edilir


13. RATE LIMITING
===============================================================================

Rate Limit Kurallari:
-------------------------------------------------------------------------------
Genel Kurallar:
  - Ayni IP'den dakikada maksimum 100 istek
  - Authentication endpoint'leri icin dakikada maksimum 10 istek

Endpoint Bazli Kurallar:
  - POST /api/v1/Auth/login: 5 istek/dakika
  - POST /api/v1/Auth/register: 3 istek/dakika
  - POST /api/v1/Media/upload: 10 istek/dakika


Rate Limit Asildigi Zaman:
-------------------------------------------------------------------------------
HTTP Status Code: 429 Too Many Requests
Response Headers:
  - X-Rate-Limit-Limit: Maksimum istek sayisi
  - X-Rate-Limit-Remaining: Kalan istek sayisi
  - X-Rate-Limit-Reset: Rate limit sifirlama zamani
  - Retry-After: Kaç saniye sonra tekrar deneyebilirsiniz


14. API VERSIONING
===============================================================================

Versioning Stratejisi:
-------------------------------------------------------------------------------
URL Path versioning kullanilmaktadir:
  /api/v1/Posts
  /api/v2/Posts (gelecekte)

Varsayilan versiyon: v1


Yeni Versiyon Ekleme:
-------------------------------------------------------------------------------
1. Controllers klasorunde yeni versiyon klasoru olustur: V2/
2. Controller'lari kopyalayip [ApiVersion("2.0")] attribute'u ekle
3. Route'u guncelle: [Route("api/v{version:apiVersion}/[controller]")]
4. Swagger'da yeni versiyon gorunecektir


Versiyon Secimi:
-------------------------------------------------------------------------------
URL'de versiyon belirt:
  GET /api/v1/Posts
  GET /api/v2/Posts

Header ile versiyon belirt:
  GET /api/Posts
  Header: api-version: 1.0


===============================================================================
                              ILETISIM & DESTEK
===============================================================================

Sorunlar icin GitHub Issues kullanabilirsiniz.
API dokumantasyonu: https://localhost:7xxx/swagger
Repository: [Buraya repo linki eklenecek]

===============================================================================
                        Son Guncelleme: 2025-12-06
                              Version: 1.0.0
===============================================================================
