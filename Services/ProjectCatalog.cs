namespace HakanBeratDemircan.Services;

// Verified public repository data shared by the homepage, catalogue and case studies.
public static class ProjectCatalog
{
    public static IReadOnlyList<PortfolioProject> All { get; } =
    [
        new("DiveHub Management Platform", "divehub-management-platform", "fullstack", "DiveHubPlatformDesc", 2026, true,
            [".NET 10", "ASP.NET Core", "Blazor", ".NET MAUI", "EF Core", "SQL Server"],
            "https://github.com/hakanberat/DiveHub-Management-Platform", "LayeredArchitecture", "SqlServerEfCore", "Identity, RBAC, antiforgery, rate limiting, upload validation and optimistic concurrency. Tests, Docker and CI/CD are documented as roadmap work.", "Identity, rol tabanlı yetkilendirme, antiforgery, rate limiting, dosya doğrulama ve optimistic concurrency. Test, Docker ve CI/CD çalışmaları yol haritasındadır.",
            CaseStudies.DiveHubPlatform),

        new("Dive Center Manager — Web", "dive-center-manager", "fullstack", "DiveCenterManagerDesc", 2026, true,
            [".NET 10", "ASP.NET Core MVC", "Dapper", "SQL Server"],
            "https://github.com/hakanberat/Dive-Center-Manager", "MvcServiceArchitecture", "SqlServerDapper", "25 unit and SQL Server integration tests; Docker/CI pipeline with image scanning, backup, health check and rollback steps.", "25 birim ve SQL Server entegrasyon testi; imaj tarama, yedekleme, health check ve rollback adımlarına sahip Docker/CI hattı.",
            CaseStudies.DiveCenterManager),

        new("Scuba Diving Marketplace", "scuba-diving-marketplace", "fullstack", "DiveMarketplaceDesc", 2026, true,
            [".NET 10", "ASP.NET Core MVC", "Dapper", "SQL Server"],
            "https://github.com/hakanberat/Scuba-Diving-Marketplace", "MvcServiceArchitecture", "SqlServerDapper", "Server-side authorization and price validation, parameterized Dapper queries, upload controls, unit/integration/smoke tests and hardened Docker networking.", "Sunucu tarafı yetkilendirme ve fiyat doğrulama, parametreli Dapper sorguları, dosya kontrolleri, birim/entegrasyon/smoke testleri ve sıkılaştırılmış Docker ağı.",
            CaseStudies.ScubaMarketplace),

        new("LifeDeck", "lifedeck", "pwa", "LifeDeckDesc", 2026, true,
            [".NET 10", "Blazor WebAssembly", "PWA", "REST API", "localStorage"],
            "https://github.com/hakanberat/LifeDeck", "ClientSideArchitecture", "BrowserStorage", "Installable offline PWA with update flow; xUnit and Playwright coverage across Chromium, Firefox and WebKit plus container and security-header checks.", "Güncelleme akışına sahip kurulabilir çevrimdışı PWA; Chromium, Firefox ve WebKit üzerinde xUnit/Playwright ile container ve güvenlik başlığı kontrolleri.",
            CaseStudies.LifeDeck),

        new("Dive Center Manager — Desktop", "dive-center-manager-desktop", "desktop", "DesktopDiveCenterDesc", 2026, false,
            [".NET 10", "WPF", "MVVM", "EF Core", "SQLite"],
            "https://github.com/hakanberat/Dive-Center-Manager-Desktop", "DesktopMvvmArchitecture", "LocalSqlite", "Service-layer validation, constraints, concurrency handling and backup checks; CI and release-candidate workflows, without automatic deployment.", "Servis katmanı doğrulaması, kısıtlar, eşzamanlılık ve yedek kontrolleri; otomatik dağıtım yapmayan CI ve release-candidate iş akışları."),

        new("Dive Hub — .NET MAUI", "divehub-maui", "mobile", "DiveHubMauiDesc", 2026, false,
            [".NET 10", ".NET MAUI", "XAML", "MVVM", "SQLite"],
            "https://github.com/hakanberat/DiveHub-MAUI", "MauiMvvmArchitecture", "LocalSqlite", "Offline-first mobile guide, gallery and validated logbook built with MAUI Shell and MVVM.", "MAUI Shell ve MVVM ile geliştirilen çevrimdışı mobil rehber, galeri ve doğrulamalı kayıt defteri."),

        new("Dive Hub Logbook", "divehub-logbook", "mobile", "DiveHubLogbookDesc", 2026, false,
            [".NET 10", ".NET MAUI", "MVVM", "SQLite"],
            "https://github.com/hakanberat/DiveHub-Logbook-MAUI", "MauiMvvmArchitecture", "LocalSqlite", "Searchable offline dive records, equipment details and dashboard statistics.", "Aranabilir çevrimdışı dalış kayıtları, ekipman ayrıntıları ve gösterge istatistikleri."),

        new("Personal Finance Tracker", "personal-finance-tracker", "mobile", "PersonalAccountingDesc", 2026, false,
            [".NET 10", ".NET MAUI", "XAML", "SQLite"],
            "https://github.com/hakanberat/Personal-Finance-Tracker-MAUI", "MauiCodeBehindArchitecture", "LocalSqlite", "Offline income, expense and card tracking with currency balances kept separate.", "Para birimi bakiyelerini ayrı tutan çevrimdışı gelir, gider ve kredi kartı takibi."),

        new("NFC Card Reader", "nfc-card-reader", "mobile", "NfcReaderDesc", 2026, false,
            [".NET 10", ".NET MAUI", "Android", "NFC", "NDEF"],
            "https://github.com/hakanberat/NFC-Card-Reader-MAUI", "MauiAndroidArchitecture", "NoDatabase", "Native Android NFC reader mode for UID, technology and supported NDEF records; physically tested on Samsung Galaxy Note8.", "UID, teknoloji ve desteklenen NDEF kayıtları için yerel Android NFC reader modu; Samsung Galaxy Note8 üzerinde fiziksel olarak test edildi."),

        new("Hakan Berat Demircan — Portfolio", "portfolio", "web", "PortfolioProjectDesc", 2026, false,
            [".NET 10", "Blazor WebAssembly", "GitHub Pages", "HTML", "CSS"],
            "https://github.com/hakanberat/hakanberat.github.io", "ClientSideArchitecture", "NoDatabase", "Bilingual static Blazor WebAssembly portfolio with a searchable project catalogue, technical case studies and GitHub Pages delivery.", "Aranabilir proje kataloğu, teknik vaka incelemeleri ve GitHub Pages teslimatı içeren iki dilli statik Blazor WebAssembly portfolyosu.",
            LiveDemoUrl: "https://hakanberat.github.io/"),

        new("Dive Hub — Android (Legacy)", "divehub-android-legacy", "legacy", "DiveHubLegacyDesc", 2014, false,
            ["Java", "Android", "XML", "SQLite"],
            "https://github.com/hakanberat/DiveHub-Android-Legacy", "AndroidActivityArchitecture", "PrototypeSqlite", "Historical prototype retained for context; the logbook is unfinished and there is no automated test suite.", "Bağlamı korumak için tutulan tarihsel prototip; kayıt defteri tamamlanmamıştır ve otomatik test paketi yoktur."),

        new("EMU SCT — Android Application (Legacy)", "emu-sct-android-legacy", "legacy", "EmuSctDesc", 2014, false,
            ["Java", "Android", "PHP", "MySQL"],
            "https://github.com/hakanberat/EMU-SCT-Android-Application-Legacy", "LegacyClientServerArchitecture", "LegacyMySql", "Historical master’s project using an Android client and legacy PHP endpoints; presented with its original technical limitations.", "Android istemcisi ve eski PHP uç noktalarını kullanan tarihsel yüksek lisans projesi; özgün teknik sınırlamalarıyla sunulur.")
    ];

    public static PortfolioProject? FindBySlug(string slug) =>
        All.FirstOrDefault(project => string.Equals(project.Slug, slug, StringComparison.OrdinalIgnoreCase));

    private static class CaseStudies
    {
        public static readonly ProjectCaseStudy DiveHubPlatform = new(
            new("A unified product for real dive-center operations: public discovery, customer reservations, content administration and an independent API.", "Gerçek dalış merkezi operasyonlarını tek üründe birleştirir: ziyaretçi içerikleri, müşteri rezervasyonları, içerik yönetimi ve bağımsız API."),
            [
                new("Public activity, course, dive-site and instructor catalogues", "Aktivite, kurs, dalış noktası ve eğitmen katalogları"),
                new("Customer registration, reservation history, status tracking and notifications", "Müşteri kaydı, rezervasyon geçmişi, durum takibi ve bildirimler"),
                new("Administrative content, reservation, boat, instructor and media management", "İçerik, rezervasyon, tekne, eğitmen ve medya yönetimi"),
                new("REST endpoints for public content, authentication, reservations and administration", "Genel içerik, kimlik doğrulama, rezervasyon ve yönetim REST uçları")
            ],
            [
                new("Reservations require approval and respect the minimum advance-booking period.", "Rezervasyonlar onay gerektirir ve minimum ön rezervasyon süresine uyar."),
                new("Participant and boat capacities are validated before confirmation.", "Katılımcı ve tekne kapasiteleri onaydan önce doğrulanır."),
                new("Boat-required activities cannot be confirmed without a boat and instructor assignment.", "Tekne gerektiren aktiviteler tekne ve eğitmen atanmadan onaylanamaz."),
                new("Boats and instructors cannot be assigned to conflicting confirmed reservations.", "Tekne ve eğitmenler çakışan onaylı rezervasyonlara atanamaz."),
                new("Reservation prices are calculated by the application and status changes create customer notifications.", "Rezervasyon fiyatı uygulama tarafından hesaplanır; durum değişiklikleri müşteri bildirimi üretir.")
            ],
            new("SQL Server with EF Core Code First migrations stores Identity users, content, resources, reservations, notifications and media metadata. Media files use external local storage.", "EF Core Code First migrationlarıyla yönetilen SQL Server; Identity kullanıcılarını, içerikleri, kaynakları, rezervasyonları, bildirimleri ve medya metadatasını saklar. Medya dosyaları harici yerel depolama kullanır."),
            new("ASP.NET Core Identity, role-based authorization, cookie and bearer authentication, antiforgery, login rate limiting, server validation, optimistic concurrency and image upload validation.", "ASP.NET Core Identity, rol tabanlı yetkilendirme, cookie ve bearer kimlik doğrulama, antiforgery, giriş rate limiting, sunucu doğrulaması, optimistic concurrency ve görsel yükleme doğrulaması."),
            new("The repository documents unit, integration and smoke tests as roadmap work; no completed automated suite is claimed.", "Depo birim, entegrasyon ve smoke testlerini yol haritası olarak belgeliyor; tamamlanmış bir otomatik test paketi iddia edilmiyor."),
            new("Active development. Docker, CI/CD, production deployment and monitoring are roadmap items; no public live demo is documented.", "Aktif geliştirme aşamasında. Docker, CI/CD, production deployment ve monitoring yol haritasında; belgelenmiş public canlı demo yok."),
            [
                new("Blazor web", "Blazor web"), new("ASP.NET Core API", "ASP.NET Core API"),
                new("Application + domain", "Uygulama + domain"), new("Infrastructure + EF Core", "Altyapı + EF Core"),
                new("SQL Server + media storage", "SQL Server + medya depolama")
            ]);

        public static readonly ProjectCaseStudy DiveCenterManager = new(
            new("A production-oriented web system that brings dive-center reservations, resources, finance, reporting and user administration into one operational workspace.", "Dalış merkezi rezervasyonlarını, kaynakları, finansı, raporlamayı ve kullanıcı yönetimini tek operasyon çalışma alanında birleştiren production odaklı web sistemi."),
            [
                new("Operational and financial dashboards, reports and a reservation calendar", "Operasyon ve finans panoları, raporlar ve rezervasyon takvimi"),
                new("Boat, staff, equipment, activity and dive-site management", "Tekne, personel, ekipman, aktivite ve dalış noktası yönetimi"),
                new("Multi-currency income and expense tracking with historical reservation price snapshots", "Geçmiş rezervasyon fiyat kayıtlarıyla çok para birimli gelir ve gider takibi"),
                new("Administrator setup, application roles and user administration", "Yönetici kurulumu, uygulama rolleri ve kullanıcı yönetimi")
            ],
            [
                new("Boat capacity and resource availability are checked transactionally.", "Tekne kapasitesi ve kaynak uygunluğu transaction içinde doğrulanır."),
                new("Reservation status transitions and historical prices are preserved.", "Rezervasyon durum geçişleri ve geçmiş fiyatlar korunur."),
                new("Operational roles remain separate from application authorization roles.", "Operasyon rolleri uygulama yetkilendirme rollerinden ayrı tutulur."),
                new("The final active administrator cannot be removed.", "Son aktif yönetici kaldırılamaz."),
                new("Currencies are configured explicitly and financial values remain currency-specific.", "Para birimleri açıkça yapılandırılır; finansal değerler para birimine göre ayrı tutulur.")
            ],
            new("Dapper and Microsoft.Data.SqlClient access SQL Server. Versioned, idempotent SQL migrations use SHA-256 checksums and schema history; only approved reference data is seeded.", "Dapper ve Microsoft.Data.SqlClient ile SQL Server kullanılır. Sürümlü ve idempotent SQL migrationları SHA-256 checksum ve şema geçmişi tutar; yalnızca onaylı referans veri eklenir."),
            new("Cookie authentication, ASP.NET Core PasswordHasher, server-side RBAC, global antiforgery, rate limiting, session invalidation, parameterized SQL, least-privilege database access and protected Data Protection keys.", "Cookie authentication, ASP.NET Core PasswordHasher, sunucu tarafı RBAC, global antiforgery, rate limiting, session invalidation, parametreli SQL, least-privilege veritabanı erişimi ve korunan Data Protection anahtarları."),
            new("25 automated unit and isolated SQL Server integration tests cover installation, backup/restore, authentication, authorization, CSRF, concurrency, capacity, price snapshots, production configuration and health checks.", "25 otomatik birim ve izole SQL Server entegrasyon testi; kurulum, backup/restore, kimlik doğrulama, yetkilendirme, CSRF, eşzamanlılık, kapasite, fiyat kayıtları, production yapılandırması ve health check alanlarını kapsar."),
            new("GitHub Actions validates the Release build and tests; Docker/GHCR delivery includes image scanning, backup, health verification and rollback steps.", "GitHub Actions Release build ve testleri doğrular; Docker/GHCR teslim hattında imaj tarama, yedekleme, health doğrulaması ve rollback adımları bulunur."),
            [
                new("Browser + HTTPS", "Tarayıcı + HTTPS"), new("Caddy proxy", "Caddy proxy"),
                new("ASP.NET Core MVC", "ASP.NET Core MVC"), new("Services + Dapper", "Servisler + Dapper"),
                new("SQL Server + verified backups", "SQL Server + doğrulanan yedekler")
            ]);

        public static readonly ProjectCaseStudy ScubaMarketplace = new(
            new("A marketplace that connects activity discovery and customer reservation requests with independently managed dive-center operations.", "Aktivite keşfi ve müşteri rezervasyon taleplerini bağımsız dalış merkezi operasyonlarıyla buluşturan pazar yeri."),
            [
                new("Activity and dive-center discovery with filtering, profiles, galleries and map locations", "Filtreleme, profiller, galeriler ve harita konumlarıyla aktivite ve dalış merkezi keşfi"),
                new("Customer accounts, reservation requests, cancellation, status tracking and notifications", "Müşteri hesapları, rezervasyon talepleri, iptal, durum takibi ve bildirimler"),
                new("Dive-center applications, delegated center management and reservation processing", "Dalış merkezi başvuruları, yetkilendirilmiş merkez yönetimi ve rezervasyon işlemleri"),
                new("Administrative approval, permission, category and visibility controls", "Yönetici onayı, izin, kategori ve görünürlük kontrolleri")
            ],
            [
                new("Reservation ownership and allowed state transitions are enforced on the server.", "Rezervasyon sahipliği ve izin verilen durum geçişleri sunucuda uygulanır."),
                new("Prices are calculated server-side and participant limits are validated concurrently.", "Fiyatlar sunucuda hesaplanır; katılımcı sınırları eşzamanlı olarak doğrulanır."),
                new("Center users are restricted to resources owned by their authorized center.", "Merkez kullanıcıları yalnızca yetkilendirildikleri merkezin kaynaklarına erişebilir."),
                new("Administrator promotion is explicit; no default privileged account is created.", "Yönetici yükseltmesi açık bir işlemdir; varsayılan ayrıcalıklı hesap oluşturulmaz."),
                new("Uploaded gallery media is checked for signature, size and ownership.", "Yüklenen galeri medyası imza, boyut ve sahiplik açısından doğrulanır.")
            ],
            new("Dapper uses parameterized queries against SQL Server. Versioned SQL scripts separate schema, migrations and approved reference categories; application startup does not run migrations.", "Dapper, SQL Server üzerinde parametreli sorgular kullanır. Sürümlü SQL scriptleri şema, migration ve onaylı referans kategorilerini ayırır; uygulama başlangıcı migration çalıştırmaz."),
            new("Cookie authentication, role and resource-ownership authorization, lockout, rate limiting, antiforgery, account/session validation, upload controls, restricted database credentials, encrypted SQL connections and hardened containers.", "Cookie authentication, rol ve kaynak sahipliği yetkilendirmesi, lockout, rate limiting, antiforgery, hesap/session doğrulaması, yükleme kontrolleri, kısıtlı veritabanı kimlikleri, şifreli SQL bağlantıları ve sıkılaştırılmış containerlar."),
            new("31 automated unit, isolated SQL Server integration and HTTP smoke tests cover authentication, cross-center access, reservations, concurrency, finance, notifications, uploads and database isolation.", "31 otomatik birim, izole SQL Server entegrasyon ve HTTP smoke testi; kimlik doğrulama, merkezler arası erişim, rezervasyon, eşzamanlılık, finans, bildirim, yükleme ve veritabanı izolasyonunu kapsar."),
            new("GitHub Actions performs locked restore, Release build, isolated tests, publish and Docker verification. GHCR images use immutable digests and provenance; pull-based deployment verifies health and can roll back.", "GitHub Actions kilitli restore, Release build, izole testler, publish ve Docker doğrulaması yapar. GHCR imajları immutable digest ve provenance kullanır; pull tabanlı deployment health doğrular ve rollback yapabilir."),
            [
                new("Browser + HTTPS", "Tarayıcı + HTTPS"), new("Caddy / Tailscale", "Caddy / Tailscale"),
                new("ASP.NET Core MVC", "ASP.NET Core MVC"), new("Services + Dapper", "Servisler + Dapper"),
                new("SQL Server + persistent storage", "SQL Server + kalıcı depolama")
            ]);

        public static readonly ProjectCaseStudy LifeDeck = new(
            new("A modular, local-first productivity PWA that combines everyday records and utilities in one installable Blazor workspace.", "Günlük kayıtları ve araçları kurulabilir tek Blazor çalışma alanında birleştiren modüler, local-first üretkenlik PWA'sı."),
            [
                new("Dive logbook, todo, notebook, calendar, finance and local blog modules", "Dalış günlüğü, görev, not, takvim, finans ve yerel blog modülleri"),
                new("Weather, currency conversion and calculator utilities", "Hava durumu, döviz çevirici ve hesap makinesi araçları"),
                new("JSON backup/restore plus TXT and native Open XML spreadsheet exports", "JSON backup/restore ile TXT ve yerel Open XML hesap tablosu dışa aktarma"),
                new("Installable offline PWA, update handling and light/dark appearance", "Kurulabilir çevrimdışı PWA, güncelleme yönetimi ve açık/koyu görünüm")
            ],
            [
                new("Currency balances remain separated rather than being combined into an invented total.", "Para birimi bakiyeleri hayalî bir toplamda birleştirilmeden ayrı tutulur."),
                new("JSON restore validates structure, previews counts and asks before replacing records.", "JSON restore yapıyı doğrular, kayıt sayılarını gösterir ve mevcut kayıtları değiştirmeden önce onay ister."),
                new("Browser-storage writes attempt rollback on failure but are not presented as database transactions.", "Tarayıcı depolama yazımları hatada geri almaya çalışır ancak veritabanı transactionı olarak sunulmaz."),
                new("Weather and exchange rates require network access; core records remain local.", "Hava durumu ve döviz kurları ağ erişimi gerektirir; temel kayıtlar yerelde kalır."),
                new("Offline availability depends on successful service-worker installation and caching.", "Çevrimdışı kullanılabilirlik service worker kurulumuna ve cache işlemine bağlıdır.")
            ],
            new("There is no backend database. User records stay in browser localStorage and can be exported; clearing site data can remove them, so versioned JSON backups are supported.", "Backend veritabanı yoktur. Kullanıcı kayıtları tarayıcı localStorage alanında kalır ve dışa aktarılabilir; site verilerinin temizlenmesi kayıtları silebileceği için sürümlü JSON yedekleri desteklenir."),
            new("No authentication or cloud synchronization is claimed. The static delivery includes CSP/security headers, locked NuGet dependencies, dependency and container scanning, non-root execution and image provenance verification.", "Kimlik doğrulama veya bulut senkronizasyonu iddia edilmez. Statik teslimat CSP/güvenlik başlıkları, kilitli NuGet bağımlılıkları, bağımlılık ve container tarama, non-root çalışma ve imaj provenance doğrulaması içerir."),
            new("Validated repository results document 43 unit/integration, 21 cross-browser and 7 production-container browser executions: 71 successful automated checks in total.", "Depoda doğrulanan sonuçlar 43 birim/entegrasyon, 21 cross-browser ve 7 production-container tarayıcı çalıştırmasını belgeliyor: toplam 71 başarılı otomatik kontrol."),
            new("GitHub Actions validates build, tests, publish output, browsers and containers before GHCR image publication. The documented Ubuntu/Tailscale environment uses manual deployment; automatic server deployment is present but not enabled.", "GitHub Actions GHCR imaj yayını öncesinde build, test, publish çıktısı, tarayıcılar ve containerları doğrular. Belgelenen Ubuntu/Tailscale ortamında manuel deployment kullanılır; otomatik sunucu deploymentı mevcut ancak etkin değildir."),
            [
                new("Browser / installed PWA", "Tarayıcı / kurulu PWA"), new("Blazor WebAssembly", "Blazor WebAssembly"),
                new("Application services", "Uygulama servisleri"), new("localStorage + interop", "localStorage + interop"),
                new("Backup/export + REST APIs", "Backup/export + REST API'ler")
            ]);
    }
}

public sealed record PortfolioProject(
    string Name,
    string Slug,
    string Category,
    string DescriptionKey,
    int Year,
    bool Featured,
    string[] Technologies,
    string GitHubUrl,
    string ArchitectureKey,
    string DatabaseKey,
    string EngineeringEn,
    string EngineeringTr,
    ProjectCaseStudy? CaseStudy = null,
    string? LiveDemoUrl = null);

public sealed record ProjectCaseStudy(
    LocalizedText Purpose,
    IReadOnlyList<LocalizedText> Features,
    IReadOnlyList<LocalizedText> BusinessRules,
    LocalizedText DataManagement,
    LocalizedText Security,
    LocalizedText Testing,
    LocalizedText Delivery,
    IReadOnlyList<LocalizedText> ArchitectureSteps);

public sealed record LocalizedText(string En, string Tr)
{
    public string In(string language) => language == "tr" ? Tr : En;
}
