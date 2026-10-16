# ساختار Infrastructure

Infrastructure پیاده‌سازی قراردادهای Domain و Common.Application را نگه می‌دارد. قواعد بیزنس در Domain و ترتیب اجرای use case و Save در Application باقی می‌مانند.

## پوشه‌ها

```text
Shop.Infrastructure/
  Persistent.Ef/
    Catalog/{Books,Editions,Categories,Reviews}/
    Marketplace/{Listings,Sellers}/
    Sales/Orders/
    Customers/{Users,Wallets,Wishlists}/
    Identity/Roles/
    Geography/{Cities,States}/
    Content/
    Shared/BaseRepository.cs
    Migrations/
    ShopContext.cs
  Persistent.Dapper/DapperContext.cs
  DomainServices/{Catalog,Customers,Geography,Identity,Marketplace}/
  Files/
  Imaging/
  Security/Legacy/
  InfrastructureBootstrapper.cs
```

Configuration و Repository در فایل‌های مستقل و کنار Aggregate مربوط قرار دارند. نام‌های ProductRepository و ProductConfiguration به BookRepository و BookConfiguration، و WalletRepository/Configuration به WalletAccountRepository/Configuration تغییر کرده‌اند. نام و namespace عمومی ShopContext و مسیر migrationها حفظ شده‌اند.

namespaceهای قدیمی Repositoryهای عمومی City، Comment و State و BaseRepository به مسیرهای بالا تغییر کرده‌اند؛ مصرف‌کننده بیرون این Solution باید usingهای خود را اصلاح کند. property بلااستفاده DapperContext.Inventories که به جدول قدیمی اشاره می‌کرد حذف شده است. قراردادهای Repository در Domain تغییر نکرده‌اند.

## ذخیره و خواندن

ShopContext و Repositoryها scoped هستند. خواندن معمولی NoTracking و خواندن برای نوشتن صریحاً tracking دارد. سفارش و رزرو با همان Context و یک Save ثبت می‌شوند. نام جدول‌ها، ستون‌ها، کلیدها، concurrency tokenها و migrationهای موجود در این بازآرایی تغییر نکرده‌اند؛ تغییر مسیر و نام Configuration به تنهایی migration نمی‌خواهد.

در بررسی بعدی روابط، migration مستقل `CompleteDomainRelationships` برای FKهای snapshot/مرسوله و اصلاح رفتار حذف اضافه شد. شرح اثر داده، پیش‌بررسی ناسازگاری و SQL فعلی در `docs/DATABASE.md` است؛ این تغییر با بازآرایی صرف پوشه‌ها تفاوت دارد.

شش Domain Service مستقل جایگزین سرویس چندمسئولیتی شده‌اند. بررسی مسیر سه‌سطحی دسته‌بندی و بررسی شهر/فروشنده، شرط‌های مرتبط خود را در یک query بررسی می‌کنند؛ unique constraint دیتابیس همچنان برای رقابت درج لازم است.

## تنظیم فایل در میزبان

overload چهارپارامتری `InfrastructureBootstrapper.Init`، یک `LocalFileStorageOptions` دریافت می‌کند. برای مسیرهای پیش‌فرض از `LocalFileStorageOptions.ForWebRoot(contentRoot)` استفاده شود؛ میزبان باید contentRoot معتبر خود را بدهد. گزینه‌ها نگاشت areaها را کپی می‌کنند و مسیر خارج root را نمی‌پذیرند. overload سه‌پارامتری برای سازگاری مسیرهای فعلی مبتنی بر current directory را نگه می‌دارد.

ذخیره فایل از نام تولیدشده و CreateNew استفاده می‌کند. اندازه واقعی با مقدار اعلامی تطبیق دارد؛ لغو حتی در EOF بررسی می‌شود و فایل ناقص پاک می‌شود. اگر cleanup هم شکست بخورد، FileStorageCleanupException خطای عملیات و cleanup را در InnerException نگه می‌دارد. حذف فایل ناموجود idempotent است. نام‌های مبهم و مسیرهای دارای link رد می‌شوند؛ درخت ذخیره‌سازی نباید برای کاربران غیرمجاز سیستم‌عامل قابل تغییر باشد.

System.Drawing فعلاً Windows-only است. ImageConverter ورودی و خروجی مستقل و قابل خواندن/نوشتن می‌خواهد؛ streamهای متعلق به فراخواننده را نمی‌بندد. فایل و تصویر ورودی محدودیت اندازه و پیکسل دارند. hashهای PBKDF2 و SHA256 قدیمی همچنان قابل verify هستند؛ rehash خودکار و adapter واقعی درگاه پرداخت اضافه نشده‌اند.

## بررسی

از ریشه مخزن:

```powershell
dotnet build KetabKhone.slnx --no-restore
dotnet test Test/Test.Infrastructure/Test.Infrastructure.csproj --no-restore
dotnet run --project tools/DatabaseScripts/DatabaseScripts.csproj --no-restore -- --check
$env:KETABKHONE_TEST_LOCALDB = "1"
dotnet test Test/Test.Domain/Test.Domain.csproj --no-restore
```

بررسی snapshot به دیتابیس متصل نمی‌شود. تست‌های opt-in SQL فقط دیتابیس‌های موقت KetabKhone_Test_<GUID> خودشان را می‌سازند و حذف می‌کنند؛ دیتابیس واقعی هدف این فرمان‌ها نیست.
