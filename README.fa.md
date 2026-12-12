<a id="top"></a>

<div align="center">

# 📚 KetabKhone — .NET Bookstore

### بک‌اند یک فروشگاه کتاب چندفروشندگی با ASP.NET Core 10

<p>
  <strong>فارسی</strong> · <a href="README.md">English</a>
</p>

<p>
  <a href="https://github.com/matinamking1/dotnet-bookstore/stargazers"><img src="https://img.shields.io/github/stars/matinamking1/dotnet-bookstore?style=for-the-badge&logo=github&color=yellow" alt="GitHub stars"></a>
  <a href="https://github.com/matinamking1/dotnet-bookstore/network/members"><img src="https://img.shields.io/github/forks/matinamking1/dotnet-bookstore?style=for-the-badge&logo=git&color=blue" alt="GitHub forks"></a>
  <a href="https://github.com/matinamking1/dotnet-bookstore/issues"><img src="https://img.shields.io/github/issues/matinamking1/dotnet-bookstore?style=for-the-badge&logo=github" alt="GitHub issues"></a>
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 10">
  <img src="https://img.shields.io/badge/Architecture-Modular%20Monolith-0A7EA4?style=for-the-badge" alt="Modular Monolith">
  <img src="https://img.shields.io/badge/Design-DDD%20%7C%20CQRS-6741D9?style=for-the-badge" alt="DDD and CQRS">
</p>

**KetabKhone** یک پروژه بک‌اند برای فروشگاه کتاب چندفروشندگی است؛ جایی که چند فروشنده می‌توانند نسخه‌های نو و دست‌دوم کتاب‌ها را از طریق عرضه‌های مستقل به مشتریان ارائه کنند.

این پروژه با تمرکز بر **Domain-Driven Design**، الگوی **CQRS**، اصول **Clean Architecture** و معماری **Modular Monolith** توسعه داده می‌شود.

> 🚧 **وضعیت پروژه:** پروژه در حال توسعه است. برخی Integrationها و کارهای موردنیاز برای استفاده Production هنوز تکمیل نشده‌اند. قبل از استفاده واقعی، بخش [محدودیت‌های فعلی](#current-limitations) را مطالعه کنید.

</div>

---

## 📖 فهرست مطالب

- [معرفی پروژه](#project-overview)
- [قابلیت‌های اصلی](#features)
- [مدل دامنه](#domain-model)
- [معماری](#architecture)
- [ساختار مخزن](#repository-structure)
- [تکنولوژی‌ها](#technology-stack)
- [راه‌اندازی پروژه](#getting-started)
- [اجرای تست‌ها](#running-tests)
- [معرفی API](#api-overview)
- [مستندات](#documentation)
- [محدودیت‌های فعلی](#current-limitations)
- [نقشه راه](#roadmap)
- [مشارکت](#contributing)
- [مجوز استفاده](#license)

<a id="project-overview"></a>
## 🔎 معرفی پروژه

KetabKhone با نگاه به نیازهای واقعی یک فروشگاه چندفروشندگی طراحی شده است؛ بنابراین هر کتاب صرفاً یک رکورد ساده محصول نیست.

در مدل دامنه پروژه:

- `Book` معرف خود اثر کتاب است.
- `BookEdition` یک نسخه انتشار یا ترجمه مشخص از آن اثر را نشان می‌دهد.
- `Listing` عرضه یک نسخه توسط یک فروشنده است و قیمت، وضعیت فیزیکی و موجودی مستقل خودش را دارد.

این تفکیک اجازه می‌دهد چند فروشنده یک نسخه مشخص از کتاب را با قیمت، وضعیت و موجودی متفاوت عرضه کنند.

**نکته معماری:** این پروژه از معماری `Modular Monolith` استفاده می‌کند. بخش‌های کسب‌وکار در ماژول‌ها و پروژه‌های جدا سازمان‌دهی شده‌اند، اما Microservice مستقل با استقرار جداگانه نیستند.

<a id="features"></a>
## ✨ قابلیت‌های اصلی

موارد زیر در کد فعلی پروژه پیاده‌سازی شده‌اند. قابلیت‌هایی که به Integration خارجی نیاز دارند یا هنوز کامل نشده‌اند، در بخش محدودیت‌ها جداگانه مشخص شده‌اند.

| حوزه | قابلیت‌ها |
|---|---|
| 📚 کاتالوگ | کتاب، نویسنده، نسخه انتشار، دسته‌بندی، تصویر کتاب، مشخصات و نظر کاربران |
| 🏪 Marketplace | فروشنده، عرضه فروشنده، وضعیت فیزیکی، قیمت، تخفیف و رزرو موجودی |
| 🛒 فروش | سبد خرید، Checkout، Snapshot سفارش، مرسوله‌های مستقل فروشندگان و چرخه عمر سفارش |
| 👤 مشتریان | پروفایل کاربر، آدرس‌ها، علاقه‌مندی‌ها و حساب کیف پول |
| 🔐 احراز هویت و دسترسی | ثبت‌نام، JWT، چرخش Refresh Token، ابطال نشست، نقش‌ها و مجوزها |
| 🧩 محتوای سایت | بنرها و اسلایدرها |
| 🗺️ جغرافیا | استان‌ها، شهرها و اطلاعات مرتبط با آدرس |
| 🧪 تست | پروژه‌های تست Domain، Application، Infrastructure، Query و Presentation/Facade |

<a id="domain-model"></a>
## 🧠 مدل دامنه

در طراحی کاتالوگ، اثر کتاب از نسخه انتشار و عرضه فروشنده جدا شده است.

```mermaid
classDiagram
    class Book {
      +Title
      +Description
      +Images
      +Specifications
    }
    class Author {
      +Name
      +Slug
      +Biography
    }
    class BookEdition {
      +Publisher
      +Translator
      +ISBN
      +Language
      +Format
    }
    class Seller {
      +Status
    }
    class Listing {
      +Price
      +Discount
      +Condition
      +AvailableStock
    }
    class StockReservation {
      +Quantity
      +ExpiresAt
    }
    class Order {
      +Status
    }
    class OrderItem {
      +PurchaseSnapshot
      +Quantity
      +UnitPrice
    }
    class OrderShipment {
      +SellerId
      +Status
    }

    Book "many" --> "many" Author : BookAuthors
    Book "1" --> "many" BookEdition
    BookEdition "1" --> "many" Listing
    Seller "1" --> "many" Listing
    Listing "1" --> "many" StockReservation
    Order "1" --> "many" OrderItem
    Order "1" --> "many" OrderShipment
```

چند تصمیم مهم در مدل دامنه:

- قیمت و موجودی متعلق به `Listing` هستند، نه `Book` یا `BookEdition`.
- چند فروشنده می‌توانند یک نسخه از کتاب را به‌صورت مستقل عرضه کنند.
- عرضه کتاب دست‌دوم وضعیت فیزیکی دارد و ثبت تصویر واقعی برای آن الزامی است.
- اطلاعات اقلام سفارش در زمان خرید به شکل Snapshot نگهداری می‌شود تا تغییرات بعدی کاتالوگ، سابقه سفارش را تغییر ندهد.
- در فرآیند Checkout، اعتبار عرضه و فروشنده دوباره بررسی و موجودی در جریان سفارش رزرو می‌شود.

برای قوانین کامل کسب‌وکار، فایل [`docs/DOMAIN.md`](docs/DOMAIN.md) را ببینید.

<a id="architecture"></a>
## 🏗️ معماری

Solution مسئولیت قوانین دامنه، هماهنگی Use Caseها، Queryهای خواندنی، زیرساخت و ارائه HTTP را از هم جدا می‌کند.

```mermaid
flowchart TB
    Client[HTTP Client]
    Api[Shop.Api]
    Facade[Presentation Facade]
    App[Shop.Application\nCommands and use cases]
    Query[Shop.Query\nRead models and queries]
    Domain[Shop.Domain\nEntities, aggregates and rules]
    Infra[Shop.Infrastructure\nEF Core, SQL Server, repositories]
    CommonDomain[Common.Domain]
    CommonApp[Common.Application]
    CommonQuery[Common.Query]
    Config[Shop.Config\nComposition and dependency registration]

    Client --> Api
    Api --> Facade
    Facade --> App
    Facade --> Query
    App --> Domain
    App --> CommonApp
    CommonApp --> CommonDomain
    Domain --> CommonDomain
    Infra --> Domain
    Infra --> CommonApp
    Query --> CommonQuery
    Query --> Infra
    Config -. configures .-> Api
    Config -. registers .-> App
    Config -. registers .-> Query
    Config -. registers .-> Infra
```

### اصول معماری

- **Domain-Centric Design:** قوانین و Invariantهای کسب‌وکار در لایه Domain قرار دارند.
- **CQRS:** مسئولیت مسیرهای نوشتن و خواندن از هم جداست؛ این موضوع به معنی نیاز به دو دیتابیس نیست.
- **Dependency Direction:** لایه Application موارد کاربرد را هماهنگ می‌کند و به EF Core یا میزبان API وابسته نیست.
- **Persistence Isolation:** جزئیات EF Core و SQL Server در Infrastructure قرار دارند.
- **Concurrency Awareness:** Aggregateهای حساس به رقابت از Concurrency Token برای محافظت در برابر به‌روزرسانی‌های هم‌زمان استفاده می‌کنند.
- **Modular Monolith:** ماژول‌ها در یک برنامه یکپارچه اجرا می‌شوند و Microservice مستقل نیستند.

<a id="repository-structure"></a>
## 🗂️ ساختار مخزن

```text
.
├── Commin/                  # بلوک‌های سازنده مشترک
├── Shop/                    # پروژه‌های کسب‌وکار و Application فروشگاه
│   └── EndPoints/Shop.Api   # میزبان REST API با ASP.NET Core
├── Test/                    # پروژه‌های تست خودکار
├── docs/                    # مستندات Domain، Application، Database و API
├── tools/DatabaseScripts/   # تولید SQL و بررسی هماهنگی Model/Snapshot
├── AGENTS.md                # راهنمای مهندسی مخصوص مخزن
└── KetabKhone.slnx          # Solution اصلی
```

<a id="technology-stack"></a>
## 🛠️ تکنولوژی‌های استفاده‌شده

| تکنولوژی | کاربرد |
|---|---|
| C# / .NET 10 | پلتفرم اصلی برنامه |
| ASP.NET Core | میزبان REST API |
| Entity Framework Core 10 | ORM و نگاشت اطلاعات |
| SQL Server | پایگاه داده رابطه‌ای |
| FluentValidation | اعتبارسنجی ورودی Commandها |
| JWT (RS256) | Access Token امضاشده |
| CQRS | تفکیک مسئولیت مسیرهای خواندن و نوشتن |
| LocalDB / Automated Tests | بررسی‌های یکپارچگی دیتابیس در محیط‌های پشتیبانی‌شده |

<a id="getting-started"></a>
## 🚀 راه‌اندازی پروژه

### پیش‌نیازها

- نصب .NET 10 SDK
- SQL Server برای اجرای برنامه با دیتابیس
- Windows برای مسیر فعلی پردازش تصویر (`System.Drawing`)
- گواهی توسعه HTTPS برای اجرای API با HTTPS

> **نکته پلتفرم:** پیاده‌سازی فعلی پردازش تصویر به Windows/GDI+ وابسته است. ممکن است Build پروژه روی سیستم‌عامل‌های دیگر امکان‌پذیر باشد، اما آپلود تصویر در حال حاضر یک مسیر چندسکویی پشتیبانی‌شده نیست. آپلود تصویر در Linux/Docker اعتبارسنجی نشده است.

### ۱. دریافت پروژه

```bash
git clone https://github.com/matinamking1/dotnet-bookstore.git
cd dotnet-bookstore
```

### ۲. Restore و Build

```bash
dotnet restore KetabKhone.slnx
dotnet build KetabKhone.slnx --no-restore
```

### ۳. تنظیمات برنامه

قبل از اجرای `Shop.Api`، تنظیمات موردنیاز را از طریق Environment Variable یا Secret Manager تعریف کنید. اطلاعات محرمانه، Connection String واقعی و کلید خصوصی را داخل Git Commit نکنید.

| تنظیم | توضیح |
|---|---|
| `ConnectionStrings__DefaultConnection` | Connection String مربوط به SQL Server |
| `Jwt__Issuer` | صادرکننده JWT |
| `Jwt__Audience` | مخاطب JWT |
| `Jwt__PrivateKeyPem` | کلید خصوصی RSA با قالب PEM و حداقل ۲۰۴۸ بیت |
| `Checkout__PerSellerShippingCost` | هزینه ارسال به‌ازای هر فروشنده، بر حسب ریال |
| `Checkout__ReservationMinutes` | مدت رزرو موجودی بر حسب دقیقه؛ پیش‌فرض ۱۵ |
| `AllowedHosts` | نام میزبان‌های مجاز API |
| `Cors__AllowedOrigins__0` | مبدأ مجاز اختیاری برای کلاینت مرورگر |

API به تنظیمات معتبر JWT و HTTPS نیاز دارد. برای توسعه محلی، کلید RSA مستقل بسازید؛ کلید خصوصی را در Source Control قرار ندهید و به کلاینت‌ها تحویل ندهید.

### ۴. آماده‌سازی دیتابیس

برنامه هنگام Startup به‌صورت خودکار Migration اجرا نمی‌کند. قبل از اعمال تغییرات Schema روی دیتابیس توسعه، فایل [`docs/DATABASE.md`](docs/DATABASE.md) و SQL تولیدشده را بررسی کنید. ابزار `tools/DatabaseScripts` وضعیت Snapshot را بررسی و SQL تولید می‌کند؛ این ابزار به دیتابیس متصل نمی‌شود و آن را به‌روزرسانی نمی‌کند.

برای بررسی هماهنگی اسکریپت دیتابیس:

```bash
dotnet run --project tools/DatabaseScripts/DatabaseScripts.csproj -- --check
```

### ۵. اجرای API

پس از تنظیم مقادیر لازم، آماده‌سازی دیتابیس توسعه و پیکربندی گواهی HTTPS محلی:

```bash
dotnet run --project Shop/EndPoints/Shop.Api --urls https://localhost:7140
```

برای جزئیات Endpointها، احراز هویت و تنظیمات امنیتی، فایل [`docs/API.md`](docs/API.md) را مطالعه کنید.

<a id="running-tests"></a>
## 🧪 اجرای تست‌ها

برای اجرای تست‌های Solution:

```bash
dotnet test KetabKhone.slnx --no-restore
```

بعضی تست‌های یکپارچگی مبتنی بر SQL به‌صورت پیش‌فرض اجرا نمی‌شوند و با فعال‌سازی صریح از دیتابیس موقت SQL Server LocalDB استفاده می‌کنند. در Windows PowerShell:

```powershell
$env:KETABKHONE_TEST_LOCALDB = "1"
dotnet test Test/Test.Infrastructure/Test.Infrastructure.csproj --no-restore
dotnet test Test/Test.Query/Test.Query.csproj --no-restore
```

این تست‌ها برای ایجاد و حذف دیتابیس موقت مخصوص خود طراحی شده‌اند. تنظیمات تست را به دیتابیس Production یا دیتابیس مشترک متصل نکنید. توضیحات بیشتر در [`docs/DATABASE.md`](docs/DATABASE.md) قرار دارد.

<a id="api-overview"></a>
## 🌐 معرفی API

میزبان REST API پروژه `Shop.Api` است و مسیرها با نسخه `v1` زیر `/api/v1` ارائه می‌شوند.

چند نمونه از Routeها:

| روش | مسیر | دسترسی |
|---|---|---|
| `POST` | `/api/v1/auth/registrations` | ثبت‌نام عمومی |
| `POST` | `/api/v1/auth/tokens` | ورود |
| `POST` | `/api/v1/auth/tokens/refresh` | چرخش Refresh Token |
| `GET` | `/api/v1/books` | `ManageCatalog` |
| `GET` | `/api/v1/book-offers` | مشاهده عمومی عرضه‌ها |
| `GET` | `/api/v1/categories` | مشاهده عمومی دسته‌بندی‌ها |
| `GET` | `/api/v1/users/me` | کاربر احراز هویت‌شده |
| `GET` | `/api/v1/users/me/wishlist` | علاقه‌مندی‌های کاربر احراز هویت‌شده |

نمونه درخواست ثبت‌نام:

```http
POST /api/v1/auth/registrations
Content-Type: application/json

{
  "email": "developer@example.com",
  "password": "Replace-With-A-Strong-Password"
}
```

طبق قرارداد فعلی، طول رمز عبور ثبت‌نام باید بین ۱۲ تا ۳۰ کاراکتر باشد. احراز هویت از Access Token امضاشده با RS256 (با اعتبار ۱۵ دقیقه) و Refresh Token چرخشی (با حداکثر اعتبار ۷ روز) استفاده می‌کند. Payload توکن امضاشده است، نه رمزنگاری‌شده؛ بنابراین اطلاعات محرمانه را داخل Claimهای JWT قرار ندهید.

> مستند OpenAPI در محیط Development از مسیر `/openapi/v1.json` و فقط برای کاربری با مجوز `ManageRoles` قابل دسترسی است. فهرست کامل Routeها، Permissionها و جزئیات امنیت در [`docs/API.md`](docs/API.md) آمده است.

<a id="documentation"></a>
## 📚 مستندات پروژه

مستندات فنی تفصیلی موجود در مخزن در حال حاضر فارسی هستند. این README نقطه شروع انگلیسی پروژه است و می‌توان ترجمه انگلیسی مستندات عمیق‌تر معماری را به‌مرور به مجموعه اضافه کرد.

| مستند | توضیحات |
|---|---|
| [مدل دامنه](docs/DOMAIN.md) | Aggregateها، Invariantها، کاتالوگ، عرضه‌ها، سفارش، رزرو موجودی و کیف پول |
| [طراحی Application](docs/APPLICATION.md) | ساختار Command و Query، Use Caseها و اعتبارسنجی |
| [پایگاه داده](docs/DATABASE.md) | نگاشت EF Core، Migration، اسکریپت SQL، Schema و تست دیتابیس |
| [REST API](docs/API.md) | احراز هویت، مجوزها، تنظیمات، Routeها و محدودیت‌های API |
| [راهنمای Agentها](AGENTS.md) | راهنمای کدنویسی و قوانین معماری مخصوص مخزن |

<a id="current-limitations"></a>
## ⚠️ محدودیت‌های فعلی

این پروژه در حال توسعه است و در وضعیت فعلی نباید Production-ready در نظر گرفته شود. مهم‌ترین محدودیت‌ها:

- Adapter واقعی درگاه پرداخت هنوز پیاده‌سازی نشده است؛ جریان تأیید سفارش از طریق درگاه واقعی در دسترس نیست.
- درخواست شارژ کیف پول به‌صورت Pending ثبت می‌شود و به‌صورت خودکار موجودی کیف پول را افزایش نمی‌دهد.
- تأیید ایمیل، بازیابی رمز عبور، MFA و Providerهای ارسال پیام برای محیط Production هنوز پیاده‌سازی نشده‌اند.
- پردازش تصویر فعلی به Windows وابسته است. آپلود تصویر در Linux/Docker اعتبارسنجی نشده است.
- Rate Limiter درون حافظه هر Process کار می‌کند. برای استقرار چند Instance به راهکار مشترک در Gateway یا یک مؤلفه مشترک نیاز است.
- استقرار Production همچنان به کارهای عملیاتی مانند مدیریت Secret، Monitoring، Audit، Backup و بازبینی امنیت متناسب با محیط نیاز دارد.

این محدودیت‌ها عمداً شفاف نوشته شده‌اند تا مشخص باشد کدام بخش‌ها آماده‌اند و چه مواردی به توسعه بیشتر نیاز دارند.

<a id="roadmap"></a>
## 🗺️ نقشه راه

موارد زیر مسیر کلی توسعه پروژه هستند و به معنی شروع یا تکمیل‌شدن فعلی آن‌ها نیستند.

- [ ] پیاده‌سازی و اعتبارسنجی Adapter واقعی درگاه پرداخت.
- [ ] تکمیل جریان تأیید ایمیل و بازیابی رمز عبور.
- [ ] بررسی و پیاده‌سازی MFA.
- [ ] جایگزینی یا انتزاع وابستگی پردازش تصویر Windows-only برای میزبانی چندسکویی.
- [ ] تکمیل مثال‌های End-to-End برای API و مجموعه درخواست‌های کلاینت.
- [ ] افزودن GitHub Actions برای Build و تست‌های خودکار.
- [ ] ترجمه مستندات تفصیلی معماری و دامنه به انگلیسی.

<a id="contributing"></a>
## 🤝 مشارکت در پروژه

ایده‌ها، گزارش باگ و بحث‌های معماری ارزشمند هستند.

۱. قبل از ایجاد Issue جدید، [Issueهای موجود](https://github.com/matinamking1/dotnet-bookstore/issues) را بررسی کنید تا گزارش تکراری ثبت نشود.
۲. در گزارش باگ، رفتار مورد انتظار، رفتار واقعی، مراحل بازتولید و اطلاعات محیط را بنویسید. هیچ Secret یا داده شخصی ارسال نکنید.
۳. برای تغییرات بزرگ، ابتدا یک Issue ایجاد کنید تا اثر تغییر بر Domain و معماری بررسی شود.
۴. Pull Requestها را متمرکز نگه دارید و برای رفتارهای کسب‌وکار تغییرکرده تست بنویسید.

قبل از مشارکت، [`AGENTS.md`](AGENTS.md) و مستند مرتبط در پوشه [`docs/`](docs/) را مطالعه کنید.

<a id="license"></a>
## 📄 مجوز استفاده

در حال حاضر فایل `LICENSE` به مخزن اضافه نشده است. تا زمانی که مجوز مشخصی منتشر نشده، فرض نکنید کد تحت یک مجوز Open Source قابل بازنشر یا استفاده مجدد است. پیش از دعوت گسترده از دیگران برای استفاده مجدد از کد، باید مجوز مناسب به مخزن اضافه شود.

---

<div align="center">

### ⭐ این پروژه برات مفید بود؟

اگر KetabKhone به یادگیری .NET Backend، مفاهیم DDD، CQRS یا معماری Modular Monolith کمک کرد، با دادن یک **Star** به مخزن کمک کن توسعه‌دهنده‌های بیشتری آن را پیدا کنند.

**ساخته‌شده با علاقه به یادگیری و C#.**

[⬆ بازگشت به بالا](#top)

</div>
