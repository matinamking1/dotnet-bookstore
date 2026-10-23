# قواعد Common.Application

## محدوده و هدف
- این راهنما برای این پروژه و زیرپوشه‌های آن است؛ همراه `../../AGENTS.md` خوانده شود. دستور صریح کاربر اولویت دارد.
- پیش از تغییر، status، diff، مصرف‌کننده‌ها و تست‌ها را بررسی کن. تغییرات staged، unstaged و untracked موجود را حفظ کن؛ reset، clean یا بازنویسی نامرتبط انجام نده.
- Common.Application یک کتابخانه مشترک کاربردی کوچک است: قرارداد Command/Handler، نتیجه use case، validation، metadata و portهای عمومی لازم برای Application. محل جمع کردن هر کلاس مشترک یا پیاده‌سازی فنی نیست.
- یک مفهوم صرفاً به دلیل استفاده در دو کلاس وارد Common نشود؛ باید در سطح کاربرد عمومی، مستقل از بخش‌های فروشگاه و دارای مسئولیت روشن باشد. Book، Listing، Order، IRR و سیاست شارژ فروشگاه در لایه‌های اختصاصی خود بمانند.

## مرز معماری و تکنولوژی
- ProjectReference فعلی فقط Common.Domain است. ارجاع به Shop.Domain، Shop.Application، Infrastructure، Query یا Presentation اضافه نکن.
- قراردادهای Application در همین لایه و پیاده‌سازی فنی در Infrastructure باشند. IPasswordHasher، IFileStorage و IFileContentValidator نمونه port هستند؛ PBKDF2، local disk و decoder تصویر adapterهای بیرونی‌اند.
- HTTP، IFormFile، HttpContext، MVC، ModelState، IClientModelValidator، HTML/JavaScript و قالب‌بندی نمایش به Presentation تعلق دارند؛ آن‌ها را به Common برنگردان.
- EF Core، DbContext، DbSet، SQL، migration، اتصال، فایل‌سیستم واقعی، System.Drawing، درگاه، SMTP، الگوریتم hash و SDK ارائه‌دهنده در Common پیاده نشوند. این لایه محیط اجرا، Windows یا CurrentDirectory را فرض نکند.
- استفاده از BCL مانند Stream، Task، CancellationToken و محاسبه روی رشته/عدد به‌خودی‌خود نقض معماری نیست. Stream در IUploadedFile قرارداد جریان است؛ خواندن/نوشتن دیسک و انتخاب decoder وظیفه adapter است.
- «تمام پکیج‌ها در Infrastructure» قاعده این پروژه نیست. MediatR و FluentValidation ابزارهای آگاهانه Application هستند؛ DI abstractions برای ثبت همین رفتارها مجاز است. این مجوز شامل وابستگی provider، HTTP یا UI نمی‌شود.
- پکیج‌های مستقیم فعلی فقط MediatR و FluentValidation هستند. پکیج تازه باید نیاز واقعی و جهت وابستگی درست داشته باشد؛ برای راحتی یک adapter، وابستگی آن را به Common اضافه نکن.

## پوشه‌بندی و نام‌گذاری
ساختار فعلی را حفظ کن:
```text
Commands/       قراردادهای IBaseCommand و IBaseCommandHandler
Results/        OperationResult و OperationResultStatus
Validation/     pipeline، extensionها، پیام‌ها و خطاهای validation
Files/          قرارداد ورودی/ذخیره/تشخیص فایل و هماهنگی مستقل از provider
Security/       قرارداد IPasswordHasher
Pagination/     PaginationMetadata مبتنی بر تعداد رکورد
CommonBootstrapper.cs
```
- فایل و namespace موضوعات جدید با مسئولیتشان هماهنگ باشند؛ پوشه‌هایی مثل Helpers، Utils، Services یا CustomValidation برای کلاس‌های نامرتبط نساز. از نام‌هایی مثل SecurityUtil، FileUtil و اسم اشتباه PaginatBase استفاده نکن.
- نام فایل با نوع اصلی همسان باشد؛ نوع generic و nongeneric یک خانواده می‌توانند کنار هم بمانند. هر نوع عمومی مستقل در فایل جدا باشد. تنها خانواده‌های generic/nongeneric فعلی IBaseCommand، IBaseCommandHandler و OperationResult می‌توانند در فایل هم‌نام باقی بمانند؛ کلاس، interface یا DTO نامرتبط به آن‌ها اضافه نکن.
- نام روش عمومی PascalCase، interface با I، پارامتر camelCase و فیلد خصوصی _camelCase باشد. نام رفتار باید اثر واقعی را بیان کند؛ metadata نام فایل تضمین صحت محتوای آن نیست.
- namespace عمومی قراردادهای قدیمی Commands/Results فعلاً Common.Application است؛ صرفاً برای ظاهر پوشه‌ها آن‌ها را بدون بررسی مصرف‌کننده عوض نکن. namespace مفاهیم جدید موضوعی باشد، مانند Common.Application.Files.
- تغییر نام/حذف API باید همراه اصلاح همه مصرف‌کننده‌های مخزن، تست و مستندات سازگاری باشد. پوشه فیزیکی ریشه Commin است؛ تغییر نام کل آن خارج از اصلاح یک کلاس است.

## CQRS، validation و نتیجه
- قراردادهای IBaseCommand جای قواعد Domain را نمی‌گیرند. Handler اختصاصی use case در Shop.Application باشد و Query نوشتن یا اثر مالی ایجاد نکند.
- CommandValidationBehavior از ValidateAsync و CancellationToken استفاده می‌کند. Validatorها به‌ترتیب اجرا شوند؛ ممکن است سرویس scoped مشترک داشته باشند و اجرای موازی آن‌ها امن نباشد.
- شکست validation باید قبل از اجرای ادامه Handler گزارش شود. InvalidCommandException دارای Errors فقط‌خواندنی با PropertyName، ErrorCode و Message است؛ متن پیام را برای تشخیص نوع خطا parse نکن.
- لغو درخواست قبل از validation و قبل از ادامه بررسی و token به API پشتیبان منتقل شود. Result، Wait، GetAwaiter().GetResult، async void و Task.Run برای پوشاندن I/O مسدود ممنوع‌اند.
- ثبت pipeline در CommonBootstrapper با فراخوانی تکراری تکثیر نشود. Service locator یا ساخت مستقیم adapter در رفتار مشترک اضافه نکن.
- OperationResult قرارداد نتیجه کاربردی است، نه پاسخ HTTP. تبدیل به status HTTP و ProblemDetails در Presentation انجام شود؛ مقادیر enum قدیمی را بدون بررسی مصرف‌کننده تغییر نده.
- موفقیت، یافت‌نشدن و خطا صریح باشند. مصرف‌کننده باید Status را بررسی کند؛ default داده نوع مقداری مثل int به معنی داده موفق نیست. نتیجه ساخته‌شده بدون تعیین وضعیت، پیش‌فرض Error دارد؛ factory خطا نباید Success یا enum تعریف‌نشده تولید کند.
- خطای Domain را به استثنای validation یا خطای ذخیره تبدیل نکن. خطاهای فنی یا لغو را نبلع و شکست را موفق گزارش نکن.

## قراردادهای فایل و امنیت
- IUploadedFile فقط FileName، Length و OpenReadStream دارد و مستقل از HTTP است. هر بار OpenReadStream جریان قابل خواندن از ابتدای محتوا بدهد؛ مصرف‌کننده مالک آزادسازی همان جریان است. عمر ورودی باید تا پایان use case معتبر بماند.
- IFileStorage محل ذخیره را به‌صورت نام منطقی storageArea دریافت می‌کند؛ مسیر wwwroot، bucket یا connection در Application قرارداد نشود. نگاشت نام منطقی به مسیر و جلوگیری از traversal/link در Infrastructure انجام می‌شود.
- IFileContentValidator محتوای واقعی را بررسی می‌کند. ImageFileNamePolicy فقط allowlist نام/پسوند است و جای decoder، محدودیت اندازه و کنترل تعداد واقعی بایت‌ها را نمی‌گیرد.
- ImageUploadOperation فقط هماهنگ‌کننده portهاست: بررسی محتوا، ذخیره فایل تازه، اجرای callback persistence و حذف فایل قدیمی پس از موفقیت. خودش فایل، Image، SDK یا مسیر واقعی باز نکند.
- لغو پس از آپلود و پیش از callback باید مانع persistence شود. در شکست persistence، جبران فایل تازه با token مستقل از لغو درخواست تلاش شود؛ اگر جبران هم شکست خورد خطای اصلی حفظ شود. FileCleanupException بعد از ذخیره موفق، DataWasSaved=true دارد؛ مصرف‌کننده نباید کل use case را کورکورانه تکرار کند.
- قراردادهای ذخیره و decoder باید CancellationToken را رعایت کنند. ذخیره‌سازی و دیتابیس تراکنش مشترک نیستند؛ موفقیت قطعی reconciliation یا rollback خارجی را بدون پیاده‌سازی ادعا نکن.
- فقط IPasswordHasher در Common باشد. انتخاب الگوریتم، salt، تعداد iteration و سازگاری hash قدیمی در Infrastructure است؛ hashهای موجود را برای تغییر معماری بازنویسی نکن. Domain رمز خام دریافت نکند.
- رمز، hash، token، مسیر حساس، کد ملی و جزئیات فنی را در پیام عمومی یا گزارش قرار نده.

## محاسبات و کیفیت کد
- PaginationMetadata فقط با entityCount، take و currentPage محاسبه می‌شود؛ IQueryable، Count دیتابیس و EF وارد آن نشود. Query باید تعداد را پیش از فراخوانی محاسبه کند.
- خطای ورودی، مرز عددی، صفر رکورد و overflow بررسی شوند؛ شکست محاسبه نباید metadata را نیمه‌تغییریافته کند. قالب نمایش پول/تاریخ و HTML متعلق به Presentation است.
- Nullable و سبک namespace بلوکی/تورفتگی چهار فاصله حفظ شود. از null-forgiving و خاموش کردن Nullable برای پنهان کردن خطا پرهیز کن.
- SRP و DIP مبنا باشند؛ اشتراک واقعی را جدا کن، اما generic abstraction یا interface برای هر کلاس نساز. interfaceها کوچک و معنادار باشند و توسعه یک adapter قراردادهای دیگر را نشکند.

## تست و پایان کار
- قواعد خالص، pipeline، هماهنگی portها و تست معماری در Test/Test.Application باشند؛ provider واقعی، فایل و رمزنگاری در Test.Infrastructure و adapter HTTP/قالب نمایش در Test.Presentation.Facade تست شوند.
- تست واحد این لایه نباید برای hash، تصویر یا storage به Infrastructure، Windows، فایل یا شبکه متکی باشد. برای portها از NSubstitute پروژه تست استفاده کن؛ مدل رفتار تحت تست واقعی بماند.
- برای تغییر قرارداد، هم مصرف‌کننده و هم پیاده‌سازی را بررسی کن. validation async، عبور token، عدم اجرای Handler در خطا، شکست جبران، مسیر موفق و idempotency ثبت DI تست شوند.
- تست معماری باید بازگشت وابستگی ASP.NET Core، EF، System.Drawing، crypto implementation یا IQueryable به Common و Shop.Application را تشخیص دهد. تست namespace به‌تنهایی جای بررسی کد/PackageReference را نمی‌گیرد.
- از ریشه اجرا کن:
```powershell
dotnet build KetabKhone.slnx --no-restore
dotnet test Test/Test.Application/Test.Application.csproj --no-restore
dotnet test Test/Test.Infrastructure/Test.Infrastructure.csproj --no-restore
dotnet test Test/Test.Presentation.Facade/Test.Presentation.Facade.csproj --no-restore
```
- در تغییر هماهنگی خرید/DI، تست رگرسیون Domain و LocalDB موقت مطابق راهنمای ریشه نیز اجرا شود. تست به دیتابیس واقعی وصل نشود؛ محدودیت محیط یا restore لازم دقیق گزارش شود.
- پایان کار diff/status، APIهای تغییرکرده، اثر داده، دستورهای واقعاً اجراشده و تعداد موفق/ناموفق/skip را گزارش کن. تغییرات قبلی کاربر حفظ شوند و اجرای انجام‌نشده موفق اعلام نشود.

- قرارداد IAccessTokenService و AccessTokenIdentity مستقل از تکنولوژی هستند؛ JWT، RSA، کلید امضا و تنظیمات issuer/audience فقط در Infrastructure و composition root بمانند.
