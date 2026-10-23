# راهنمای کار در KetabKhone

## محدوده و حفاظت از تغییرات کاربر
- این راهنما برای کل مخزن است؛ دستور صریح کاربر اولویت دارد.
- پیش از کار، `git status --short` و diff فایل‌های مرتبط را بخوان. تغییرات staged، unstaged و untracked را متعلق به کاربر بدان مگر خلافش روشن باشد.
- تغییرات کاربر را reset، clean، revert، حذف یا بازنویسی نکن؛ هنگام اصلاح فایل تغییرکرده، محتوای موجود را حفظ و تغییر لازم را روی همان محتوا اعمال کن.
- تغییر و قالب‌بندی را به محدوده درخواست محدود کن. پکیج، ابزار و وابستگی تازه را بدون نیاز به پروژه اضافه نکن. اسرار و connection string واقعی را در کد، تست یا گزارش ننویس.

## ساختار معماری
- Solution ریشه `KetabKhone.slnx` است: سه پروژه Common، پنج پروژه Shop، دو پروژه EndPoints و پنج پروژه تست Domain، Application، Infrastructure، Query و Presentation.Facade؛ هدف همگی net10.0 است. پوشه واقعی مشترک `Commin` است.
- `Common.Domain`: SeedWork، BaseEntity، AggregateRoot، BaseDomainEvent، استثناها، قرارداد Repository و ابزارهای پایه. وابستگی پکیجی ندارد؛ MediatR و نگاشت persistence نباید به آن برگردند.
- `Shop.Domain` فقط به Common.Domain ارجاع دارد. پوشه‌ها بخش‌های کسب‌وکار یک برنامه یکپارچه‌اند، نه microserviceهای مستقل:
  - `Catalog/Books`: اثر کتاب، ارتباط با نویسندگان، تصاویر و مشخصات تکمیلی.
  - `Catalog/Authors`: هویت مستقل نویسنده، slug و بیوگرافی؛ ارتباط چندبه‌چند با کتاب از طریق BookAuthors.
  - `Catalog/Editions`: نسخه انتشار/ترجمه، ناشر، شابک، زبان و قالب.
  - `Catalog/Categories`، `Catalog/Reviews` و `Catalog/Shared`: دسته‌بندی، نظر کتاب و SeoData.
  - `Marketplace/Sellers` و `Marketplace/Listings`: هویت فروشنده و عرضه مستقل با موجودی و رزرو.
  - `Sales/Orders`: سبد، snapshot خرید، پرداخت و مرسوله‌های فروشندگان.
  - `Customers/Users`، `Customers/Wallets` و `Customers/Wishlists`: پروفایل، حساب مالی مستقل و علاقه‌مندی.
  - `Identity/Roles`، `Geography`، `Content` و `Shared`: دسترسی، نشانی جغرافیایی، محتوای سایت و قواعد مشترک همان دامنه.
- `Common.Application` → Common.Domain: قرارداد Command/Handler، OperationResult، اعتبارسنجی و ابزارهای مستقل از تکنولوژی و portهای فایل/امنیت؛ IFormFile، MVC، decoder و الگوریتم hash در آن نیستند.
- `Shop.Application` → Common.Application و Shop.Domain: هماهنگی use caseها؛ دسترسی مستقیم به EF/ShopContext ممنوع است.
- `Common.Query`: قرارداد Query/Handler، DTO و فیلتر مشترک.
- `Shop.Infrastructure` → Shop.Domain و Common.Application: EF Core/SQL Server، Repository، IFileStorage، IFileContentValidator، IPasswordHasher و ابزار پردازش تصویر و DI.
- `Shop.Query` → Common.Query و Shop.Infrastructure: خواندن با EF و DTO. وابستگی مستقیم Query به ShopContext الگوی عمدی موجود است.
- Facade قراردادهای صریح هر حوزه، adapter ورودی HTTP و dispatch به Application/Query را دارد. `Shop/EndPoints/Shop.Api` میزبان REST API و `Shop.Config` محل ترکیب DI هستند؛ قواعد امنیت و راه‌اندازی در `docs/API.md` و `Shop/EndPoints/AGENTS.md` است.
- `tools/DatabaseScripts` ابزار کنسولی خارج از Solution برای تولید SQL و مقایسه snapshot است؛ اتصال به دیتابیس یا اجرای migration انجام نمی‌دهد.
- جزئیات تصمیم‌ها در `docs/DOMAIN.md` و راهنمای داده در `docs/DATABASE.md` است.

## استانداردهای C#
- Nullable و ImplicitUsings فعال‌اند؛ PascalCase برای نوع و عضو عمومی، I برای interface، camelCase برای متغیر/پارامتر و _camelCase برای فیلد خصوصی را رعایت کن.
- سبک فایل مجاور، namespace بلوکی و تورفتگی چهار فاصله را حفظ کن؛ بازقالب‌بندی نامرتبط نکن.
- null واقعی، پروفایل ناقص و نتیجه پیدا‌نشدن را صریح مدل کن؛ از خاموش کردن Nullable یا null-forgiving برای پنهان کردن خطا پرهیز کن.
- I/O را async انجام بده؛ از Result، Wait و async void پرهیز کن. CancellationToken را به APIهای پشتیبان منتقل کن؛ تمام متدهای async Repository توکن می‌پذیرند؛ Handler باید همان توکن درخواست را صریح منتقل کند.
- قراردادها، نام‌ها و مقادیر ذخیره‌شده enum را بدون بررسی مصرف‌کننده و داده تغییر نده. Commandهای Application با واژگان Book، BookEdition و Listing نام‌گذاری می‌شوند؛ شناسه عرضه ListingId است.

## DDD و مرز Aggregate
- Entity فرزند از طریق Root تغییر کند. setter خصوصی کافی نیست: متد عمومی فرزند نباید Guard ریشه را دور بزند.
- مجموعه‌ها را به‌صورت wrapper فقط‌خواندنی بده؛ لیست ورودی و Entityهای owned ورودی را بدون کپی نگه ندار.
- Book، BookEdition و Listing مستقل‌اند؛ Edition با BookId و Listing با BookEditionId و SellerId مرتبط است. یک فروشنده می‌تواند چند عرضه از یک نسخه با سلامت و قیمت متفاوت داشته باشد.
- تصویر واقعی و توضیح وضعیت برای عرضه دست‌دوم الزامی‌اند؛ موجودی صفر معتبر و موجودی منفی نامعتبر است.
- OrderItem، OrderShipment و آدرس سفارش از Root سفارش مدیریت می‌شوند. اطلاعات خرید snapshot است؛ سابقه سفارش را از کاتالوگ زنده بازسازی نکن.
- فقط سفارش Pending قابل تغییر است. Checkout سبد را می‌بندد و AwaitingPayment ایجاد می‌کند؛ پرداخت تأییدشده، سپس ارسال و تحویل، مسیرهای مشخص دارند.
- لغو سفارش پرداخت‌شده از Cancel مجاز نیست؛ بازپرداخت را با تغییر ساده Status شبیه‌سازی نکن.
- رزرو موجودی و سفارش در این برنامه یکپارچه، یک نیاز سازگاری مشترک دارند و با یک SaveChanges تراکنشی ذخیره می‌شوند. برای این عملیات از Contextهای جدا یا Saveهای میان‌راهی استفاده نکن.
- حساب Wallet مستقل از User است؛ شارژ تأییدنشده اعتبار ایجاد نمی‌کند، تأیید/برداشت تکراری نباید دوباره موجودی را تغییر دهد و مانده منفی ممنوع است.
- مبالغ جدید decimal، واحد IRR و حداکثر دو رقم اعشار هستند. حداقل شارژ موجود کسب‌وکار هزار تومان است که در مدل ریالی 10000 ذخیره می‌شود. واحد داده قدیمی را بدون بررسی تبدیل نکن.
- Value Objectهای immutable را با owned Entity اشتباه نگیر. وجود FK به معنی عضویت در یک Aggregate نیست.
- Category فعلاً فقط ایجاد فرزند تازه را پشتیبانی می‌کند؛ تغییر والد/چرخه درخت را بدون سیاست و اعتبارسنجی اضافه نکن.
- Domain Serviceها از قرارداد Domain استفاده کنند و جزئیات EF در Infrastructure بماند.
- DomainEvent فعلاً قرارداد و collection دارد؛ انتشار خودکار و outbox پیاده نشده‌اند و نباید موجود فرض شوند.

## CQRS و هماهنگی use case
- برای توسعه Query، ساختار فعلی Catalog/Authors و Catalog/Books مرجع است: Index، Show، عملیات مرتبط به‌صورت تو‌در‌تو، Query/Handler مستقل و DTOs کنار عملیات. جزئیات در Shop/Shop.Query/AGENTS.md ثبت شده‌اند؛ این نام‌گذاری عملیات خواندن را به پوشه‌بندی Domain یا Commandها تحمیل نکن. قواعد عملکرد با تست SQL و شمارش فرمان تأیید شوند، نه با فرض سریع‌تر بودن EF یا Dapper.
- پوشه‌های Application با بخش‌های کسب‌وکار Domain هماهنگ‌اند؛ راهنمای اختصاصی در Shop/Shop.Application/AGENTS.md و جزئیات در docs/APPLICATION.md است.
- Commandها در Application با IBaseCommand/IBaseCommandHandler و OperationResult باشند؛ Handler هماهنگی می‌کند و invariant در Domain می‌ماند.
- ورودی‌ها با FluentValidation بررسی شوند؛ اعتبارسنجی Handler/Validator جایگزین Guard دامنه نیست. ثبت‌ها در ApplicationBootstrapper و QueryBootstrapper بررسی شوند.
- Queryها فقط DTO بخوانند و هیچ Save، mutation یا عملیات مالی انجام ندهند. فیلتر، شمارش، ترتیب پایدار و صفحه‌بندی تا جای ممکن در SQL اجرا شوند.
- اعتبار قیمت، فعال بودن فروشنده، موجودی و مالکیت در مسیر نوشتن دوباره بررسی شود؛ نتیجه Query مجوز خرید نیست.
- UserId و SellerId فرمان‌ها باید در میزبان از هویت تأییدشده استخراج شوند. عملیات مدیریتی، انقضای رزرو و تأیید پرداخت endpoint عمومی بدون مجوز نیستند.
- ConfirmOrderPayment فقط از IOrderPaymentVerifier استفاده کند؛ adapter باید سفارش، مبلغ، ارز IRR، مرجع و مالکیت پرداخت نزد درگاه را بررسی کند. پیاده‌سازی تستی درگاه را وارد برنامه نکن.
- نرخ ارسال و مدت رزرو از CheckoutPolicy پیکربندی شوند، نه قیمت ارسالی مشتری.
- CQRS نیازمند دو دیتابیس، event sourcing یا message broker نیست؛ بدون نیاز آن‌ها را اضافه نکن.

## EF Core و تغییرات داده
- ShopContext و نگاشت‌های IEntityTypeConfiguration در `Shop.Infrastructure/Persistent.Ef` قرار دارند و خودکار از assembly بارگذاری می‌شوند.
- خواندن پیش‌فرض NoTracking است؛ برای نوشتن از Repository.GetTracking/AsTracking در Infrastructure استفاده کن.
- Rootهای حساس به رقابت مانند Listing، Seller، Order، User، WalletAccount و Wishlist دارای Version به‌عنوان concurrency token هستند؛ در رفتارهای جدید تغییر آن را فراموش نکن.
- DbUpdateConcurrencyException را با موفقیت اشتباه نگیر. retry فقط پس از بارگذاری مجدد و بازاعتبارسنجی کل use case مجاز است؛ تأیید پرداخت نباید دو بار از موجودی کم کند.
- Repositoryها باید در یک scope به همان ShopContext وصل باشند. یک Save، سفارش و تمام رزروهای مربوط را با هم ثبت می‌کند.
- schema/table، FK، index یکتا، precision، owned mapping و رفتار حذف را با مدل هماهنگ کن.
- migration اولیه، ModelSnapshot و SQL در `Persistent.Ef/Migrations` هستند. migration اولیه برای دیتابیس خالی است و وجود schema قدیمی را رد می‌کند.
- روی دیتابیس قدیمی، حذف جدول، ساخت مجدد یا تبدیل خودکار Product به Edition انجام نده. ابتدا نگاشت داده، واحد پول، snapshotهای سفارش و موجودی قدیمی را طبق docs/DATABASE.md تعیین کن.
- migration قبلاً مستقرشده را بازنویسی نکن؛ تغییر جدید migration جدید می‌خواهد. اجرای SQL/migration روی دیتابیس واقعی نیازمند مجوز همان عملیات است.
- SQL دستی پارامتری و connection قابل آزادسازی باشد. هیچ تستی به production وصل نشود.

## Build و تست
- تمام تست‌های جدید و تست‌های ویرایش‌شده، بخش‌های `//Arrange`، `//Acct` و `//Assert` را با همین املای دقیق داشته باشند. قواعد ساختار تست و پوشه‌بندی مدل‌های جدید در `Test/AGENTS.md` است؛ ساختار حوزه/مدل و Builderهای اختصاصی موجود را ادامه بده.
از ریشه مخزن:
```powershell
dotnet build KetabKhone.slnx --no-restore
dotnet test Test/Test.Domain/Test.Domain.csproj --no-restore
```
- SDK باید net10.0 و slnx را پشتیبانی کند؛ global.json وجود ندارد.
- در صورت نیاز به restore و موجود بودن پکیج‌ها در cache، بدون شبکه:
```powershell
dotnet restore KetabKhone.slnx --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
```
- پکیج مفقود یا محدودیت محیط را گزارش کن؛ در درخواست منع دریافت پکیج، restore اینترنتی انجام نده.
- تست‌های رفتار Domain و ساخت مدل EF به دیتابیس نیاز ندارند. تست‌های LocalDB پیش‌فرض skip می‌شوند؛ اجرای صریح:
```powershell
$env:KETABKHONE_TEST_LOCALDB = "1"
dotnet test Test/Test.Domain/Test.Domain.csproj --no-restore
```
- تست‌های SQL فقط دیتابیس موقت KetabKhone_Test_<GUID> خودشان را ایجاد/حذف می‌کنند. این opt-in را به اتصال دیتابیس واقعی تبدیل نکن.
- برای تغییر رفتار، invariant، خطا، مرز Aggregate و در صورت نیاز رقابت/rollback را تست کن. تست خالی قبلی UnitTest1 پوشش رفتار محسوب نمی‌شود.
- ابزار schema بدون اتصال به دیتابیس:
```powershell
dotnet run --project tools/DatabaseScripts/DatabaseScripts.csproj -- --check
dotnet run --project tools/DatabaseScripts/DatabaseScripts.csproj -- --output Shop/Shop.Infrastructure/Persistent.Ef/Migrations/Bookstore.sql
```
- اجرای Shop.Api نیازمند HTTPS، ConnectionStrings:DefaultConnection، سیاست ارسال و migration بررسی‌شده است؛ راهنمای `docs/API.md` را دنبال کن. startup خودکار migration اجرا نمی‌کند.

## گزارش نهایی
- تغییرات، علت، فایل‌های اصلی و تغییر قرارداد/داده را مختصر گزارش کن.
- فرمان‌های واقعاً اجراشده، نتیجه Build، تعداد تست‌های موفق/ناموفق/skip و محدودیت بررسی را بنویس؛ اجرای انجام‌نشده را موفق اعلام نکن.
- خطای محیط، compile، assertion و خطای قبلی پروژه را از هم جدا کن.
- migration تولیدشده با migration اجراشده روی دیتابیس واقعی یکی نیست؛ دقیق گزارش کن کجا اجرا شده است.
- در پایان diff/status را بررسی و تغییرات خودت را از تغییرات قبلی کاربر متمایز کن.
