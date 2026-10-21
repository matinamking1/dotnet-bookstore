# ساختار و اجرای use caseها

## بخش‌های Application

پوشه و namespace هر بخش مطابق مسئولیت بیزنس مدل تنظیم شده است:

| مسیر قبلی | مسیر فعلی |
|---|---|
| Products | Catalog/Books |
| Categories، Comments | Catalog/Categories، Catalog/Reviews |
| Sellers | Marketplace/Sellers |
| Sellers/AddInventory، EditInventory | Marketplace/Listings/Create، Edit |
| Orders | Sales/Orders |
| Users | Customers/Users |
| Users/ChargeWallet | Customers/Wallets/RequestDeposit |
| Roles | Identity/Roles |
| Cities، States | Geography/Cities، Geography/States |
| SiteEntities | Content/Banners، Content/Sliders |
| _Utilities | Shared/Files |

Commandها اکنون با مدل فعلی نام‌گذاری شده‌اند. نام‌های اصلی تغییرکرده:

| نام قبلی | نام فعلی |
|---|---|
| CreateProductCommand / EditProductCommand | CreateBookCommand / EditBookCommand |
| AddImageProductCommand / AddImageBookCommand | AddBookImageCommand |
| RemoveImageProductCommand | RemoveBookImageCommand |
| AddInventorySellerCommand / EditInventorySellerCommand | CreateListingCommand / EditListingCommand |
| AddItemOrderCommand / RemoveItemOrderCommand | AddOrderItemCommand / RemoveOrderItemCommand |
| IncreaseCountItemOrderCommand / DecreaseCountItemOrderCommand | IncreaseOrderItemQuantityCommand / DecreaseOrderItemQuantityCommand |
| AddAddressUserCommand / EditAddressUserCommand / RemoveAddressUserCommand | AddUserAddressCommand / EditUserAddressCommand / RemoveUserAddressCommand |
| ChargeWalletUserCommand | RequestWalletDepositCommand |
| ChangeStatusCommentCommand | ChangeCommentStatusCommand |
| AddChildCategoryCommand | CreateChildCategoryCommand |

Handler و Validator متناظر نیز همین نام پایه را دارند. پسوند تمام Validatorها `CommandValidator` است. پوشه‌های `IncreaseCountItem`، `DecreaseCountItem` و `AddChild` به `IncreaseItemQuantity`، `DecreaseItemQuantity` و `CreateChild` تغییر کرده‌اند و namespaceها مطابق مسیر هستند.

در قرارداد Commandها، `InventoryId` به `ListingId` و collection مشخصات کتاب از `BookSpecification` به `Specifications` تغییر کرده است؛ پارامتر سازنده آن `bookSpecifications` است. مصرف‌کنندگان بیرون مخزن باید نام نوع، using، named argument و نام فیلد ارسالی را مطابق قرارداد جدید به‌روز کنند. alias سازگاری با نام قدیمی اضافه نشده است. این تغییر نام، schema دیتابیس و مسیر فیزیکی تصاویر را تغییر نمی‌دهد.

Application تنها به Common.Application و Shop.Domain ارجاع دارد. Handler از Repository و Domain Service استفاده می‌کند و به EF، SQL، Query یا Presentation وابسته نیست. Queryهای خواندنی در Shop.Query باقی مانده‌اند.

## ساختار فایل هر عملیات

هر use case پوشه مستقل دارد و Command، Handler و Validator در سه فایل هم‌نام با نوع خود قرار دارند. نسخه‌های انتشار در Catalog/Editions/Create و Edit و علاقه‌مندی در Customers/Wishlists/AddItem و RemoveItem هستند. نام Handlerها AddWishlistItemCommandHandler و RemoveWishlistItemCommandHandler است.

عملیات سفارش در AddItem، RemoveItem، IncreaseItemQuantity، DecreaseItemQuantity، Checkout، Cancel، ExpireReservation، ConfirmPayment، Ship و Deliver قرار دارند. IOrderPaymentVerifier و VerifiedOrderPayment هرکدام فایل مستقل در ConfirmPayment/Services دارند. namespace مطابق مسیر فیزیکی است؛ مصرف‌کنندگان namespaceهای قبلی Payments، Shipping، Expire، AddWishlistItem و RemoveWishlistItem باید usingهای خود را اصلاح کنند.

Shop.Application فایل چندعملیاتی ندارد. در Common.Application فقط خانواده‌های generic و nongeneric هم‌نام IBaseCommand، IBaseCommandHandler و OperationResult در یک فایل هستند؛ این‌ها چند use case مستقل نیستند و namespace عمومی Common.Application برای سازگاری قراردادها حفظ می‌شود.

## Common.Application

قراردادهای Command در Commands، نتیجه‌ها در Results، صفحه‌بندی در Pagination و قالب‌بندی عدد در Formatting هستند؛ namespace عمومی Common.Application برای این قراردادها حفظ شده است.

CommandValidationBehavior اکنون ValidateAsync را به‌ترتیب اجرا می‌کند و cancellation را به Validator و ادامه pipeline می‌رساند. InvalidCommandException علاوه بر متن پیام، Errors فقط‌خواندنی شامل نام property، کد خطا و پیام دارد. ثبت pipeline و Validator در فراخوانی تکراری bootstrapper تکثیر نمی‌شود. اجرای مستقیم Handler، pipeline را اجرا نمی‌کند.

پیاده‌سازی LocalFileStorage و پردازش تصویر به Infrastructure منتقل شده‌اند. Infrastructure برای پیاده‌سازی IFileStorage به Common.Application ارجاع دارد؛ Application به Infrastructure ارجاع معکوس ندارد. ابزار بلااستفاده قدیمی ImageConvertor با API مبتنی بر Stream در Shop.Infrastructure.Imaging.ImageConverter جایگزین شده است. پردازش/اعتبارسنجی تصویر فعلاً به GDI+ ویندوز متکی است و چندسکویی بودن آن مفروض نیست.

helper بلااستفاده XssSecurity و پکیج‌های قدیمی AngleSharp و HtmlSanitizer.NetCore3.1 حذف شده‌اند؛ هیچ مصرف‌کننده‌ای در مخزن نداشتند. برای نمایش متن ساده، میزبان باید encoding مناسب انجام دهد؛ مسیر rich HTML و sanitizer جدیدی در این تغییر اضافه نشده است.

Common.Application و Shop.Application دیگر به ASP.NET Core، MVC، System.Drawing یا پیاده‌سازی crypto وابسته نیستند. IUploadedFile ورودی خنثی فایل است؛ میزبان باید IFormFile را با FormFileAdapter در Presentation به این قرارداد تبدیل کند. IFileContentValidator و IPasswordHasher در Common تعریف و در Infrastructure پیاده/ثبت می‌شوند. metadata validation مربوط به HTTP، قالب ایمیل و قالب‌بندی عدد در Presentation قرار دارند. MediatR و FluentValidation به‌عنوان ابزار Application حفظ شده‌اند.

نام منطقی StorageAreas از Application به IFileStorage می‌رود؛ نگاشت به wwwroot و مسیرهای فیزیکی قبلی در InfrastructureBootstrapper است. decoder تصویر همچنان ویندوزی است، اما این محدودیت به لایه Application تحمیل نمی‌شود و adapter قابل جایگزینی است. PaginationMetadata فقط تعداد رکورد می‌گیرد؛ اجرای IQueryable از Common حذف شده است.

APIهای تغییرکرده: ILocalFileService → IFileStorage، IFormFile در Commandها → IUploadedFile، FileUploadOperation → ImageUploadOperation، PasswordHasher ایستا → IPasswordHasher تزریق‌شده، PaginateBase → PaginationMetadata، Directories → StorageAreas و نام‌های پیام validation به PascalCase. مصرف‌کنندگان بیرون مخزن باید با این قراردادها هماهنگ شوند. متدهای قالب‌بندی و attributeهای HTTP نیز namespace متعلق به Presentation دارند. هیچ hash، مسیر فایل موجود یا داده دیتابیس در این تغییر تبدیل نشده است.

## مالکیت و عملیات حساس

- ویرایش نظر، تعلق نظر به کاربر و کتاب را بررسی می‌کند.
- EditSellerCommand مالک را بررسی می‌کند و تغییر وضعیت را نمی‌پذیرد؛ ChangeSellerStatusCommand عملیات مدیریتی جداست. میزبان آینده باید مجوز مدیریتی را پیش از dispatch بررسی کند.
- UserId و SellerId فرمان‌ها باید از هویت تأییدشده ساخته شوند؛ معتبر بودن عدد، مجوز نیست. در این مخزن هنوز میزبان Web/API و پیاده‌سازی مجوزدهی HTTP وجود ندارد.
- Checkout قیمت، شرایط عرضه، فروشنده و موجودی را دوباره بررسی می‌کند و سفارش و رزروها را با یک Save مشترک ذخیره می‌کند. افزایش تعداد سبد نیز موجودی آزاد و اعتبار عرضه را دوباره بررسی می‌کند.
- تأیید پرداخت، اتصال پاسخ درگاه به سفارش/مرجع/ارز و اعتبار تمام رزروها را پیش از تغییر وضعیت و مصرف موجودی بررسی می‌کند. تکرار پرداخت یا لغو، Save و کاهش موجودی اضافی ایجاد نمی‌کند.
- یکپارچگی Save و کنترل رقابت به Context مشترک Infrastructure وابسته است؛ mock در تست واحد جای تست SQL را نمی‌گیرد. بعد از شکست ذخیره، scope دارای اشیای tracked تغییرکرده باید کنار گذاشته شود؛ retry کور روی همان scope مجاز نیست.

## رمز عبور

ثبت کاربر جدید از قرارداد IPasswordHasher و پیاده‌سازی Pbkdf2PasswordHasher در Infrastructure با PBKDF2-SHA256، salt تصادفی و قالب دارای نسخه الگوریتم استفاده می‌کند. میزبان ورود باید از IPasswordHasher.Verify استفاده کند؛ مقایسه مستقیم با SHA256 دیگر برای کاربران جدید صحیح نیست. Verify hashهای موجود SHA256 را نیز می‌پذیرد. هیچ داده تاریخی بازنویسی نشده و ارتقای hash قدیمی می‌تواند پس از ورود موفق انجام شود. MD5 موجود صرفاً API قدیمی و Obsolete است.

## فایل و شکست جزئی

- در adapter محلی، نام منطقی محل ذخیره به مسیر نسبت به root نگاشت می‌شود؛ خروج از root، نام دارای مسیر، لینک فایل‌سیستم و بازنویسی فایل موجود رد می‌شوند. حذف پوشه بازگشتی نیست.
- سقف فعلی فایل ۱۰ MiB است؛ اندازه metadata و تعداد واقعی بایت‌های نوشته‌شده کنترل می‌شوند. لغو یا شکست نوشتن، فایل ناقص ایجادشده توسط همان عملیات را پاک می‌کند.
- تصویر با decoder بررسی می‌شود؛ پسوند تنها کافی نیست. SVG در این مسیر پذیرفته نمی‌شود و سقف ابعاد decoded برابر ۴۰ میلیون پیکسل است.
- ImageUploadOperation فایل تازه را در شکست persistence پاک می‌کند و فایل قدیمی را تنها بعد از موفقیت ذخیره حذف می‌کند. آواتار پیش‌فرض مشترک حذف نمی‌شود.
- اگر پاک‌سازی پس از ذخیره شکست بخورد، FileCleanupException با DataWasSaved=true برمی‌گردد؛ این نتیجه نیاز به پیگیری پاک‌سازی دارد، نه تکرار کور عملیات کسب‌وکار. شکست هم‌زمان persistence و جبران با AggregateException گزارش می‌شود تا خطای اولیه گم نشود.
- فایل‌سیستم و دیتابیس تراکنش مشترک ندارند. قطع فرایند یا نامشخص شدن نتیجه commit همچنان نیازمند reconciliation در میزبان واقعی است؛ outbox یا job پاک‌سازی در این تغییر پیاده نشده است.
- قراردادهای قدیمی Repository هنوز CancellationToken ندارند. Handler لغو اولیه را بررسی می‌کند و token به APIهای پشتیبان مانند verifier، upload و validation منتقل می‌شود؛ لغو قطعی همه I/Oهای قدیمی ادعا نمی‌شود.

## تست

تست‌های use case، pipeline، قراردادها و utility خالص در Test.Application هستند. تست فایل‌سیستم، decoder و hash در Test.Infrastructure و تست HTTP adapter و قالب ایمیل در Test.Presentation.Facade قرار دارند. تست‌های فنی فقط از داده و پوشه موقت خودشان استفاده می‌کنند. تست‌های SQL گردش خرید موجود در Test.Domain/Persistence حفظ شده‌اند.

```powershell
dotnet build KetabKhone.slnx --no-restore
dotnet test Test/Test.Application/Test.Application.csproj --no-restore
dotnet test Test/Test.Infrastructure/Test.Infrastructure.csproj --no-restore
dotnet test Test/Test.Presentation.Facade/Test.Presentation.Facade.csproj --no-restore
$env:KETABKHONE_TEST_LOCALDB = "1"
dotnet test Test/Test.Domain/Test.Domain.csproj --no-restore
```

در Test.Application، NSubstitute و Microsoft.Extensions.DependencyInjection با نسخه موجود در cache اضافه شده‌اند؛ پکیج تازه‌ای به پروژه‌های برنامه اضافه نشده است. هیچ migration یا عملیات داده روی دیتابیس واقعی در این تغییر اجرا نمی‌شود.


## تکمیل بازبینی Application

- لغو درخواست پس از خواندن Repository و پیش از Save بررسی می‌شود؛ در مسیرهای مالی/رزرو، قبل از mutation نیز بررسی وجود دارد. قرارداد قدیمی Repository همچنان token نمی‌گیرد؛ بررسی مرز نوشتن، جای لغو I/O داخل provider را نمی‌گیرد. پس از خطا یا لغو، scope دارای اشیای tracked تغییرکرده نباید دوباره ذخیره شود.
- اگر لغو پس از آپلود و پیش از callback ذخیره رخ دهد، callback اجرا نمی‌شود و پاک‌سازی فایل تازه با CancellationToken.None تلاش می‌شود.
- factory خطا نمی‌تواند Status.Success یا مقدار enum تعریف‌نشده برگرداند؛ enumهای موجود تغییر عددی نکرده‌اند.
- Validator مبلغ صفرهای انتهایی را نادیده می‌گیرد؛ 10000.000 برابر 10000 است و با Guard دامنه و decimal(18,2) سازگار است. 10000.001 یا عدد خارج از precision رد می‌شوند. محدودیت حداقل شارژ همچنان مستقل برقرار است.
- تست‌های معماری علاوه بر وجود Validator برای هر Command، ساخت تمام Handlerها و Validatorها را با DI و mock قراردادهای بیرونی بررسی می‌کنند؛ این تست جای بررسی Context واقعی و تراکنش SQL نیست.
