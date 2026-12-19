# ERPulseAI.NET

Kurumsal ERP süreçleri için geliştirilmiş; **mesai/fazla mesai takibi**, **mola ve kural ihlali yönetimi**, **proje-görev efor analizi**, **gerçek zamanlı bildirimler**, **asenkron olay yayını** ve **OpenAI destekli yönetici karar destek (DSS) özellikleri** sunan ASP.NET Core Web API uygulaması.

## Öne Çıkan Özellikler

- **Yetki ve Veri Kapsamı (Data Scope) Yönetimi:** JWT Bearer kimlik doğrulama, rol/yetki kontrolü (`IPermissionGuard`, `ICurrentUserService`) ve kullanıcı kapsamına göre filtrelenen sorgular (`IDataScopeResolver`).
- **Mesai ve Kural İhlali Takibi:** Vardiya giriş/çıkış kayıtları, geç kalma ve mola aşımı kurallarının takibi, efor ve ihlal servisleri (`IAttendanceService`, `IEffortAndViolationService`).
- **AI Karar Destek Katmanı:** Kural/ceza açıklamaları, ihlal özetleri, proje eforu ve mesai analizlerini birleştiren `AiDecisionService` ile `OpenAiDecisionService` (`gpt-4o-mini` uyumlu yapı; API anahtarı tanımlı değilse deterministik özet yanıtına güvenli geri dönüş).
- **Olay Odaklı Altyapı & Canlı Arayüz:** RabbitMQ entegrasyonu (`IRabbitMqPublisher`), SignalR hub altyapısı ve `wwwroot/index.html` üzerinden sunulan operasyon/denetim paneli.
- **Dayanıklı Başlangıç ve Docker Orkestrasyonu:** SQL Server ve RabbitMQ ile birlikte çalışan `docker-compose.yml` kurgusu, yeniden deneme destekli EF Core migration/seed akışı.

## Mimari ve Teknoloji Yığını

- **Backend:** ASP.NET Core Web API (.NET 10), C#
- **Veri Erişimi:** Entity Framework Core, SQL Server
- **Kimlik Doğrulama:** JWT Bearer Authentication
- **Mesajlaşma ve Gerçek Zamanlı İletişim:** RabbitMQ, SignalR
- **Yapay Zeka Entegrasyonu:** OpenAI Chat Completions API (`IOpenAiDecisionService` / `OpenAiDecisionService`)
- **Konteynerizasyon:** Docker & Docker Compose

## Proje Yapısı

```text
ERPulseAI.WebApi/
├── Controllers/          # API uç noktaları (örn. OperationsController)
├── Data/                 # AppDbContext, migrations, DataSeeder
├── DTOs/                 # İstek/yanıt modelleri (AiAskResponse vb.)
├── Services/             # AiDecisionService, OpenAiDecisionService, Attendance/Effort servisleri
├── wwwroot/              # Web arayüzü (index.html)
├── Program.cs            # DI kayıtları, middleware, migration/seed ve pipeline
└── docker-compose.yml    # Web API, SQL Server ve RabbitMQ servis tanımları
