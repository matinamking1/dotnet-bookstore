# پایگاه داده و اجرای بررسی‌ها

## فایل‌ها و دامنه تغییر

نگاشت‌های EF، migrationها، Designerها و ShopContextModelSnapshot در Shop/Shop.Infrastructure/Persistent.Ef قرار دارند. InitialBookstore.sql اسکریپت تاریخی migration اولیه است؛ Bookstore.sql اسکریپت idempotent فعلی شامل همه migrationهاست. provider فعلی SQL Server و نسخه EF Core همان 10.0.12 است.

این تغییر هیچ migrationی روی دیتابیس موجود کاربر اجرا نمی‌کند. تست یکپارچه فقط دیتابیس موقت خودش در LocalDB را می‌سازد و حذف می‌کند.

جدول‌های اصلی جدید:
- catalog.Books، BookAuthors، BookImages، BookSpecifications و BookEditions
- seller.Sellers، Listings و StockReservations
- order.Orders، OrderItems، OrderAddresses و OrderShipments
- user.Users، Addresses، UserRoles، WalletAccounts، WalletEntries، Wishlists و WishlistItems
- جدول‌های دسته‌بندی، نظر، نقش، شهر/استان و محتوای سایت

قیمت‌ها decimal(18,2)، شابک نرمال‌شده یکتا و nullable، مرجع پرداخت یکتا، و یک سبد باز به‌ازای هر کاربر با index فیلترشده هستند. Version برای Rootهای رقابتی concurrency token است. روابط فروشنده/کاتالوگ و سابقه سفارش حذف آبشاری ناخواسته ندارند.

## دیتابیس خالی

InitialBookstore فقط برای دیتابیس خالی مناسب است. وجود جدول‌های schema قدیمی مانند product.Products، seller.Inventories یا user.Users بدون سابقه migration، با پیام روشن رد می‌شود.

SQL قابل بررسی idempotent است و از __EFMigrationsHistory استفاده می‌کند. برای تولید مجدد یا بررسی هماهنگی snapshot، از ریشه مخزن:

```powershell
dotnet restore tools/DatabaseScripts/DatabaseScripts.csproj
dotnet run --project tools/DatabaseScripts/DatabaseScripts.csproj --no-restore -- --check
dotnet run --project tools/DatabaseScripts/DatabaseScripts.csproj --no-restore -- --output Shop/Shop.Infrastructure/Persistent.Ef/Migrations/Bookstore.sql
```

DatabaseScripts هیچ اتصال یا database update انجام نمی‌دهد. اجرای SQL روی یک دیتابیس منتخب، عملی جداگانه است که باید پس از بررسی و با مجوز همان محیط انجام شود.

برای migration بعدی باید ابزار design-time سازگار EF Core 10 در محیط توسعه آماده باشد. ابزار موقت تولید migration در این تغییر از cache محلی استفاده کرده است؛ EF Design به وابستگی‌های برنامه اضافه نشده و نصب سراسری ابزار مفروض نیست.

## تکمیل روابط و استفاده با Dapper

Migration جدید `20261016081348_CompleteDomainRelationships` بعد از InitialBookstore اجرا می‌شود؛ migration اولیه و SQL تاریخی آن بازنویسی نشده‌اند.

- چهار FK جدید، `OrderShipments.SellerId` را به فروشنده و ستون‌های `OrderItems.Book_BookId`، `Book_BookEditionId` و `Book_SellerId` را به کتاب، نسخه و فروشنده متصل می‌کنند. روی این چهار ارجاع index ایجاد می‌شود و حذف به‌صورت Restrict است.
- User نسبت به Seller، WalletAccount و Wishlist در مدل EF یک‌به‌یک است؛ User می‌تواند هیچ‌کدام را نداشته باشد، ولی هر مورد موجود یک User معتبر دارد و به‌ازای هر User حداکثر یکی وجود دارد. unique indexهای قبلی حفظ شده‌اند و Aggregateها مستقل مانده‌اند.
- حذف State دارای City و حذف User/Book دارای Comment به‌جای cascade، Restrict است؛ حذف Root مستقل نباید موجودیت‌های مستقل مرتبط را پنهانی حذف کند.
- مالکیت فرزندان سفارش، رزروها، entries کیف پول، علاقه‌مندی و مجموعه‌های owned تغییر نکرده است. FK snapshot فقط صحت شناسه را تضمین می‌کند؛ عنوان، قیمت، ناشر، نشانی و سایر مقادیر تاریخی از داده زنده بازسازی نمی‌شوند.
- قبل از تغییر schema، شناسه‌های تاریخی بررسی می‌شوند. snapshot نامعتبر با SQL error 51001 و فروشنده نامعتبر مرسوله با 51002 متوقف می‌شود؛ migration هیچ شناسه‌ای را حدس نمی‌زند و هیچ ردیفی را حذف یا اصلاح خودکار نمی‌کند. ابتدا داده ناسازگار روی کپی مجاز بررسی و نگاشت آن تأیید شود.
- FK صحت وجود و ارتباط کلید را تضمین می‌کند؛ تطابق همه داده‌های یک خرید، مالکیت و مجوز آن همچنان در use case و قواعد Domain بررسی می‌شوند.

Dapper نگاشت Fluent EF، owned navigation یا tracking را اجرا نمی‌کند. schema/FK/indexها پس از اجرای مجاز migration در خود SQL Server وجود دارند و برای هر دو ابزار معتبرند؛ query دپر باید JOIN و alias را صریح بنویسد و DTO خواندنی برگرداند. مثال تست واقعی در `Test/Test.Infrastructure/Persistence/RelationshipConfigurationTests.cs` است: Order به Item، Listing، Book، Edition، Seller و Shipment متصل می‌شود و عنوان snapshot مستقل از عنوان فعلی خوانده می‌شود. تبدیل نوشتن مالی به Dapper بخشی از این تغییر نیست؛ همان Context و Save تراکنشی Application حفظ شده‌اند.

جدول‌های اصلی برای JOIN: `[catalog].[Books]` و `[catalog].[BookEditions]`، `[seller].[Listings]` و `[seller].[Sellers]`، `[order].[Orders]`، `[order].[OrderItems]` و `[order].[OrderShipments]`. نام ستون‌های snapshot با پیشوند `Book_` حفظ شده‌اند؛ برای DTO alias صریح استفاده شود و SELECT * مبنای قرارداد نباشد.

## دیتابیس قدیمی دارای داده

از InitialBookstore برای تبدیل خودکار دیتابیس قدیمی استفاده نکنید. در نبود migration/snapshot قبلی و داده واقعی، تبدیل ایمن به Edition و Listing قابل حدس نیست.

مسیر تبدیل پیشنهادی:
1. نسخه پشتیبان و schema واقعی/تعداد رکوردها را از محیط مجاز ثبت و روی کپی داده آزمایش کنید.
2. محصولات قبلی را با حفظ شناسه یا جدول نگاشت، به Book متصل کنید؛ نویسندگان و دسته‌بندی‌ها را تطبیق دهید.
3. اطلاعات ناشر، مترجم، زبان، شابک و مشخصات انتشار را استخراج کنید. برای هر محصولی که چند انتشار را مخلوط کرده، Editionهای جدا بسازید؛ برای شابک ناموجود، مقدار جعلی تولید نکنید.
4. برای هر موجودی قبلی، EditionId، فروشنده، وضعیت فیزیکی و عکس واقعی را تعیین کنید. عرضه نامعلوم را فعال نکنید.
5. واحد مبلغ قدیمی را مشخص کنید. در صورت تأیید تومان بودن، تبدیل به ریال باید در migration داده صریح باشد. تبدیل float به decimal نیازمند سیاست گردکردن و مقایسه مجموع‌هاست.
6. سفارش‌های قبلی را با snapshot قیمت و مشخصات تاریخی پر کنید. اگر سابقه تاریخی در داده نیست، مقدار فعلی کاتالوگ را بدون برچسب به‌عنوان تاریخ واقعی جا نزنید.
7. سوابق Wallet را به حساب و entry تبدیل و مانده تأییدشده را با دفتر قبلی تطبیق دهید؛ وضعیت و مرجع تراکنش‌های مبهم باید تعیین تکلیف شوند.
8. پس از پاک‌سازی موارد تکراری/نامعتبر، FKها، unique indexها و constraintها را فعال و کنترل‌های مالی/تعداد رکورد را اجرا کنید.
9. migration انتقال داده باید جدا و بر اساس همین نگاشت واقعی نوشته شود؛ حذف جدول‌های قبلی پیش از بررسی و تأیید انتقال مجاز نیست.

## Build و تست

```powershell
dotnet build KetabKhone.slnx --no-restore
dotnet test Test/Test.Domain/Test.Domain.csproj --no-restore
```

تست‌های رفتار Domain و ساخت مدل SQL Server بدون اتصال اجرا می‌شوند. تست‌های LocalDB به‌صورت پیش‌فرض skip هستند؛ برای اجرای صریح روی SQL Server LocalDB نصب‌شده:

```powershell
$env:KETABKHONE_TEST_LOCALDB = "1"
dotnet test Test/Test.Domain/Test.Domain.csproj --no-restore --logger "trx;LogFileName=workflow.trx"
```

این تست‌ها connection string محیط واقعی دریافت نمی‌کنند. نام دیتابیس هر تست KetabKhone_Test_<GUID> است و cleanup تنها همان نام تولیدشده را قبول می‌کند.

پوشش تست‌های یکپارچه شامل اجرای migration و تطابق snapshot، اجرای Queryهای جست‌وجو/علاقه‌مندی/دسته‌بندی/نظر/سفارش، رقابت دو Context برای آخرین نسخه، rollback سفارش و رزرو، تکرار پرداخت، پرداخت تأییدنشده، مالکیت Checkout، لغو و محافظت از schema موجود است.

حداقل SDK سازگار net10.0 لازم است. اگر dependencies در cache موجودند و دریافت شبکه مجاز نیست:
```powershell
dotnet restore KetabKhone.slnx --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
```

تست خالی UnitTest1 کاربر حفظ شده است و به‌تنهایی پوشش کسب‌وکار محسوب نمی‌شود. پکیج جدیدی به پروژه‌های برنامه و تست اضافه نشده است.

## Aggregate مستقل نویسنده

Migration `20261017105104_IntroduceAuthorAggregate` جدول catalog.Authors با Name (200)، Slug (200، unique)، Biography اختیاری (20000) و Version به‌عنوان concurrency token ایجاد می‌کند. نام نویسنده unique نیست. جدول catalog.BookAuthors دیگر Name ندارد و دارای کلید مرکب (BookId, AuthorId) و index روی AuthorId است؛ FK کتاب cascade فقط روی ارتباط و FK نویسنده Restrict است. حذف ارتباط یا کتاب، پروفایل نویسنده را حذف نمی‌کند.

migrationهای قبلی حفظ شده‌اند. migration جدید برای جدول ارتباطی قدیمیِ خالی آماده است؛ وجود credit نام قدیمی با error 51003 متوقف می‌شود تا نگاشت هویت تأیید شود. نویسندگان هم‌نام خودکار یکی نمی‌شوند. Down در حضور Author با error 51004 متوقف می‌شود تا پروفایل/بیوگرافی از دست نرود؛ rollback داده‌دار نیازمند برنامه انتقال صریح است. Bookstore.sql اسکریپت کامل به‌روز است؛ هیچ‌کدام روی دیتابیس واقعی کاربر اجرا نشده‌اند.

## نگاشت Slug به Value Object

نوع CLR ویژگی‌های Slug در Book، Category، Author و PurchasedBook به Value Object تغییر کرده، اما SlugConverter آن را به همان string و ستون‌های nvarchar(200) قبلی نگاشت می‌کند. schema و SQL فعلی تغییر نمی‌کنند؛ migration داده یا بازنویسی migrationهای قبلی لازم نیست. FromStoredValue متن ذخیره‌شده، از جمله Book_Slug تاریخی سفارش، را بدون نرمال‌سازی دوباره بازیابی می‌کند. تست‌های SlugPersistenceTests رفت‌وبرگشت، مقایسه یکتایی در SQL و حفظ آدرس تاریخی را پوشش می‌دهند.

## FK مالک در مدل دامنه

نگاشت همه owned navigationها اکنون WithOwner().HasForeignKey با نام رشته‌ای صریح دارد. در 11 مجموعه Entity، FK مالک به پراپرتی واقعی CLR وصل است و shadow نیست؛ از جمله پنج پراپرتی تازه BookId در BookAuthor، ListingId در StockReservation، WalletAccountId در WalletEntry، WishlistId در WishlistItem و OrderId در OrderShipment. نام ستون و کلیدها همان نام‌های قبلی است؛ بررسی snapshot، نیاز به migration را مشخص می‌کند.

کلیدهای مالکیت owned Value Objectهای تک‌مقداری همچنان جزئیات فنی mapping هستند. ExplicitOwnershipTests نبود FK سایه‌ای برای Entityها، تخصیص شناسه تولیدشده هنگام insert و بازیابی صحیح FKها را بررسی می‌کند؛ ExplicitOwnerTests مقداردهی مالک توسط خود Root را بدون Context/ORM بررسی می‌کند.


## WishlistItem identity
- `WishlistItem` inherits `BaseEntity`: its `Id` is a database-generated `long`, and `CreatedAt` is recorded by the domain base constructor.
- `Wishlist.Add` returns the new child; its final Id is available after persistence. The application returns that Id only after the shared repository Save succeeds. Remove commands and read DTOs use long identifiers.
- `WalletEntry.TransactionId` remains a Guid business transaction identifier. Composite identities for BookAuthor and StockReservation remain unchanged.
- Migration `20261020120000_UseLongWishlistItemIdentity` changes only an empty WishlistItems table. Up and Down reject populated tables (51005/51006); existing data requires a reviewed identity mapping and creation-time policy. No live database migration is implied.
