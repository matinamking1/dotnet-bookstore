# قواعد Test.Application

## محدوده و حفاظت از تغییرات
- این راهنما همراه `../AGENTS.md` و `../../Shop/Shop.Application/AGENTS.md` اجرا شود. تغییرات و حذف‌های قبلی کاربر را حفظ کن؛ تست حذف‌شده را خودکار برنگردان.
- تست use case در این پروژه، invariant دامنه در Test.Domain و persistence واقعی در Test.Infrastructure باشد. پکیج تازه برای الگوی تست اضافه نکن؛ xUnit، FluentAssertions، NSubstitute و FluentValidation.TestHelper موجود استفاده شوند.

## پوشه و نام فایل
- مسیر تست مطابق Application باشد: `<Area>/<AggregatePlural>/<UseCase>/`؛ نمونه `Catalog/Authors/Create`.
- Handler، Validator و pipeline فایل‌های مستقل `<Command>HandlerTests.cs`، `<Command>ValidatorTests.cs` و `<Command>PipelineTests.cs` داشته باشند.
- namespace مطابق مسیر با ریشه Test.Application باشد. هر کلاس تست عمومی در فایل هم‌نام قرار بگیرد؛ کلاس بزرگ چند use case نساز.
- نام متد از الگوی `Handle_WhenCommandIsValid_ReturnsAuthorId` و به‌طور کلی `<Action>_When<Condition>_<ExpectedResult>` پیروی کند؛ برای Validator از Validate و برای MediatR از Send استفاده کن.

## ساختار و ابزار تست
- هر تست دقیقاً بخش‌های `//Arrange`، `//Acct` و `//Assert` داشته باشد. املای Acct انتخاب کاربر است؛ آن را Act نکن.
- در Arrange قراردادهای Repository و Domain Service با NSubstitute و خود Command، Handler، Validator و مدل Domain واقعی ساخته شوند. در Acct رفتار اجرا و در Assert خروجی و اثرها با FluentAssertions بررسی شوند.
- برای حالت‌های هم‌خانواده از Theory و InlineData/MemberData و برای سناریوی مستقل از Fact استفاده کن. داده نامعتبر باید صریح باشد؛ null-forgiving فقط برای تزریق عمدی null به قرارداد nonnullable در تست رد ورودی مجاز است.
- setup تکراری کوچک را محلی نگه دار؛ BaseTest یا abstraction عمومی بدون اشتراک واقعی نساز. داده‌های سناریو می‌توانند بین تست Validator، Domain guard و pipeline همان Command مشترک باشند.

## پوشش Validator
- مسیر معتبر و نامعتبر هر property، null، خالی، whitespace، طول حداقل/حداکثر و یک مقدار خارج مرز بررسی شوند. optional بودن با خالی‌بودن یکی نیست؛ Biography نویسنده null معتبر ولی متن خالی نامعتبر است.
- محدودیت و normalization را با Domain واقعی مقایسه کن: طول Name و Biography نویسنده پس از Trim سنجیده می‌شود؛ Slug معتبر ممکن است ورودی نیازمند normalization داشته باشد. برای آن regex محدودتر از Value Object اختراع نکن.
- نتیجه validation و PropertyName خطا را بررسی کن؛ فقط IsValid=false یا متن کلی خطا کافی نیست. خطاهای چند property و تغییر نکردن Command هنگام validation نیز بررسی شوند.
- Validator مسئول یکتایی قطعی دیتابیس نیست؛ Slug تکراری مسیر Domain Service/Handler و در صورت نیاز constraint را دارد.

## پوشش Handler و pipeline
- نمونه مبنا CreateAuthorCommandHandlerTests.Handle_WhenCommandIsValid_ReturnsAuthorId است: نتیجه، داده ذخیره‌شده، تعداد فراخوانی و انتقال همان CancellationToken بررسی شوند.
- ID تولیدشده هنگام Save شبیه‌سازی شود، نه از ابتدا؛ Task<long> بودن Repository.Save حفظ شود. reflection صرفاً برای شبیه‌سازی identity دیتابیس در تست مجاز است؛ Handler یا Domain را با آن تغییر نده.
- رد Domain، پیش‌شرط نامعتبر، شکست Add/Save، لغو اولیه و لغو میان عملیات، عدم Save در مسیر رد و عدم تبدیل خطا به موفقیت متناسب با use case پوشش داده شوند.
- فراخوانی مستقیم Handler، FluentValidation را اجرا نمی‌کند. تست Validator و Handler جای تست pipeline نیستند؛ با ApplicationBootstrapper واقعی و IMediator بررسی کن ورودی معتبر ذخیره می‌شود و ورودی نامعتبر InvalidCommandException می‌دهد و Repository/Domain Service فراخوانی نمی‌شوند.
- substitute تضمین transaction، rollback دیتابیس یا concurrency واقعی نیست. هیچ تستی به درگاه، شبکه یا production وصل نشود.

## اجرا و گزارش
- از ریشه: `dotnet test Test/Test.Application/Test.Application.csproj --no-restore`؛ در صورت محدودیت محیط، علت و فرمان واقعی گزارش شود و پکیج اینترنتی خودکار دریافت نشود.
- تعداد موفق، ناموفق و skip، تغییر Validator و محدودیت پوشش گزارش شوند. تست‌های حذف‌شده قبلی کاربر در تعداد تست‌های موجود محاسبه یا بازیابی نشوند.
