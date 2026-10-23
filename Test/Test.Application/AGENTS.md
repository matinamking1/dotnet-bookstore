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

## تست‌های Books و فایل
- الگوی Catalog/Books شامل Create، Edit، AddImage و RemoveImage است؛ هر عملیات فایل‌های HandlerTests، ValidatorTests و PipelineTests مستقل دارد. helperهای کوچک مشترک این حوزه در Catalog/Books/Support بمانند؛ BaseTest عمومی یا وابستگی به فایل واقعی نساز.
- برای متن و مشخصات کتاب، طول پس از Trim، کلید تکراری با مقایسه بدون حساسیت به حروف و فاصله ابتدا/انتها، شناسه نویسندگان و متفاوت بودن سطوح دسته‌بندی بررسی شوند. وجود واقعی نویسنده/مسیر دسته‌بندی در Handler/Domain Service بررسی می‌شود.
- در تست فایل، IUploadedFile، IFileStorage و IFileContentValidator را جایگزین کن؛ صحت decoder و محدودیت بایت واقعی متعلق به Infrastructure است. صرف اعتبار نام فایل یا mock معتبر، اثبات صحت محتوای واقعی تصویر نیست.
- انتقال همان توکن به اعتبارسنجی، آپلود و Repository؛ حذف جبرانی فایل جدید با CancellationToken.None در شکست ذخیره؛ و حذف فایل قبلی فقط پس از Save موفق بررسی شوند.
- FileCleanupException بعد از Save موفق، DataWasSaved=true دارد؛ تست آن را شکست ذخیره یا rollback تلقی نکند. Save ناموفق نیز تضمین نمی‌کند مدل tracked در حافظه به وضعیت قبل برگردد.
- در ویرایش بدون تصویر جدید، نبود هرگونه عملیات فایل و حفظ تصویر قبلی؛ در افزودن تصویر، ترتیب تکراری؛ و در حذف، تعلق تصویر به همان کتاب بررسی شوند.

## تست‌های Categories
- مسیر Catalog/Categories شامل Create، Edit و CreateChild با فایل‌های HandlerTests، ValidatorTests و PipelineTests جداست؛ آماده‌سازی مشترک کوچک فقط در Support همان حوزه باشد.
- SeoData.CreateEmpty برای دسته‌بندی معتبر نیست؛ Canonical باید غیرخالی و حداکثر ۵۰۰ نویسه پس از Trim باشد. این محدودیت مخصوص Category را به مصرف‌کننده‌های دیگر SeoData تعمیم نده و اعتبار URL یا قاعده تأییدنشده اضافه نکن.
- ساخت دسته ریشه، ویرایش دسته موجود و افزودن فرزند از طریق والد را جدا بررسی کن. CreateChild باید ParentId فرزند را تنظیم و والد را ذخیره کند؛ AddAsync مستقل برای فرزند انتظار نداشته باش.
- اسلاگ تکراری در سرویس، اسلاگ یکسان والد/فرزند و فرزندان هم‌سطح، حفظ اسلاگ خود دسته هنگام ویرایش، حفظ والد و فرزندان موجود و عدم mutation/Save در شکست بررسی شوند. تغییر والد یا سیاست جدید عمق درخت را از تست‌های ایجاد فرزند نتیجه نگیر.

## تست‌های Editions
- مسیر Catalog/Editions شامل Create و Edit با HandlerTests، ValidatorTests و PipelineTests جداست؛ Support همان حوزه فقط آماده‌سازی مشترک و substituteها را نگه دارد.
- اعتبار ISBN از تابع فعلی BookEdition.NormalizeIsbn پیروی کند؛ null معتبر ولی رشته خالی نامعتبر است. ISBN-10، رقم کنترل X، فاصله/خط تیره، ISBN-13 با پیشوند 978/979، رقم کنترل و تبدیل به ISBN-13 canonical پوشش داده شوند؛ قواعد checksum را در Application دوباره پیاده نکن.
- predicate یکتایی با داده واقعی شبیه‌سازی شود: ISBN-10 و ISBN-13 معادل باید تکراری تشخیص داده شوند و Edit شناسه همان نسخه را از جست‌وجو کنار بگذارد. true ثابت در substitute به‌تنهایی صحت predicate را ثابت نمی‌کند.
- ناشر و زبان الزامی‌اند؛ مترجم null مجاز ولی متن خالی نامعتبر است. طول متن پس از Trim، سال ۱ تا ۹۹۹۹، تعداد صفحات و نوبت چاپ مثبت و enum معتبر بررسی شوند.
- Create به کتاب موجود دارای نویسنده نیاز دارد؛ Edit نباید BookId نسخه را تغییر دهد. ID ایجادشده پس از Save شبیه‌سازی شود؛ null شدن ISBN در Edit نباید جست‌وجوی یکتایی انجام دهد.
- لغو پس از خواندن کتاب/نسخه یا بررسی ISBN، عدم Add/Save و عدم mutation در مسیر رد بررسی شوند. شکست Save را rollback مدل حافظه فرض نکن؛ قید یکتا و رقابت واقعی همچنان مسئولیت تست Infrastructure هستند.

## تست‌های Reviews
- مسیر Catalog/Reviews شامل Create، Edit و ChangeStatus با HandlerTests، ValidatorTests و PipelineTests جداست؛ آماده‌سازی مشترک کوچک در Support همان حوزه باشد.
- محدودیت فعلی Application برای متن نظر ۵ تا ۴۰۰۰ نویسه پس از Trim است؛ مرز ۴/۵ و ۴۰۰۰/۴۰۰۱، null، whitespace و جلوگیری از دور زدن حداقل با فاصله را تست کن. Domain فعلی متن غیرخالی تا ۴۰۰۰ نویسه می‌پذیرد؛ اجرای مستقیم Handler معادل اجرای Validator نیست و تست آن را چنین فرض نکند.
- ایجاد نظر باید UserId، BookId و متن را ثبت و وضعیت Pending ایجاد کند. ویرایش فقط برای UserId و BookId متناظر مجاز است؛ عدم تطابق مانند NotFound گزارش شود و متن/وضعیت/UpdatedAt و ذخیره تغییر نکنند.
- ویرایش موفق از هر وضعیت فعلی، نظر را Pending می‌کند؛ ChangeStatus مقدار enum معتبر را ثبت می‌کند. حفظ متن و مالکیت هنگام تغییر وضعیت، حفظ وضعیت و زمان در خطای ورودی و تغییر UpdatedAt در موفقیت بررسی شوند؛ ساعت فعلی را ثابت فرض نکن.
- Handler تغییر وضعیت قرارداد مدیریتی است؛ تست MediatR اثبات مجوزدهی HTTP نیست. UserId معتبر از هویت تأییدشده و مجوز مدیریت باید در میزبان تأمین شوند؛ از این تست‌ها وجود احراز هویت، بررسی وجود کاربر/کتاب یا شرط خرید قبلی را نتیجه نگیر.

## تست‌های Banners
- مسیر Content/Banners شامل Create و Edit با HandlerTests، ValidatorTests و PipelineTests جداست؛ آماده‌سازی مشترک کوچک در Support همان حوزه باشد.
- Link در مدل فعلی متن الزامی با حداکثر ۵۰۰ نویسه پس از Trim است و BannerPosition باید enum معتبر باشد. سیاست URL یا دامنه مقصد تأییدنشده اختراع نکن و قبولی این تست‌ها را تضمین امنیت نمایش لینک معرفی نکن.
- تصویر در Create اجباری و در Edit اختیاری است. بدون تصویر جایگزین، تصویر قبلی حفظ و هیچ port فایل/decoder فراخوانی نشود؛ بررسی محتوای واقعی و بایت‌ها همچنان در Infrastructure است.
- ذخیره با StorageAreas.Banners، انتقال توکن درخواست، عدم حذف فایل قبلی پیش از Save، حذف جبرانی فایل جدید در شکست Domain/Add/Save و CancellationToken.None برای جبران بررسی شوند. خطای پاک‌سازی بعد از Save با DataWasSaved=true از شکست persistence جداست.
- ثبت فعلی CreateBanner از Repository.Add همگام و Save async استفاده می‌کند؛ صرفاً برای مشابه‌سازی تست عملیات دیگر، فراخوانی AddAsync را فرض نکن. لغو پس از خواندن بنر باید پیش از mutation و عملیات فایل بررسی شود.

## تست‌های Sliders
- مسیر Content/Sliders شامل Create و Edit با HandlerTests، ValidatorTests و PipelineTests جداست؛ Support همان حوزه صرفاً داده ورودی و substituteهای مشترک را آماده کند.
- Title و Link الزامی‌اند؛ طول نهایی پس از Trim حداکثر ۱۲۰ و ۵۰۰ نویسه است. null، whitespace، حداقل متن غیرخالی، مقدار دقیق مرز و یک نویسه بیشتر بررسی شوند. سیاست URL یا فیلد موقعیت بنر را به Slider تعمیم نده.
- تصویر Create اجباری و تصویر Edit اختیاری است. در Edit بدون تصویر جدید، نام تصویر قبلی حفظ شود و file/content-validator فراخوانی نشوند؛ Title و Link نیز در مسیر رد نباید تغییر کنند.
- StorageAreas.Sliders، انتقال CancellationToken، Save پیش از حذف فایل قبلی، جبران فایل جدید در شکست Domain/Add/Save یا لغو و حفظ هر دو خطا هنگام شکست جبران پوشش داده شوند. FileCleanupException پس از Save، DataWasSaved=true دارد و به معنی rollback نیست.
- مانند Banners، ثبت فعلی CreateSlider از Add همگام و Save async استفاده می‌کند. Decoder و فایل واقعی در تست Infrastructure بررسی می‌شوند؛ Pipeline باید رد اولیه و رد بررسی مجدد تصویر در Handler را پیش از ذخیره نشان دهد.

## تست‌های Users
- مسیر Customers/Users شامل Create، Register، Edit، AddAddress، EditAddress و RemoveAddress با HandlerTests، ValidatorTests و PipelineTests مستقل است؛ داده‌ها و substituteهای مشترک فقط در Support همین حوزه باشند.
- Register پروفایل ناقص معتبر ایجاد می‌کند؛ Create پروفایل کامل دارد. هر دو باید فقط خروجی IPasswordHasher را در Domain ذخیره کنند؛ رمز ورودی ۸ تا ۳۰ نویسه است و نباید Trim یا بی‌صدا تغییر کند. تست mock صحت الگوریتم hash یا احراز هویت HTTP را ثابت نمی‌کند.
- نام/نام خانوادگی پروفایل حداکثر ۸۰ نویسه پس از Trim، ایمیل مطابق NormalizeEmail دامین (Trim، lowercase، حداکثر ۲۵۶ و بررسی مشترک ایمیل) و تلفن مطابق DomainGuard.Phone باشد. یکتایی ایمیل/تلفن و حفظ مقادیر خود کاربر هنگام ویرایش بررسی شوند.
- برای گیرنده آدرس، حداقل فعلی Application دو و حداکثر ۵۰ نویسه پس از Trim است؛ Domain صرفاً متن غیرخالی می‌خواهد. آدرس حداکثر ۵۰۰ نویسه، کدپستی دقیقاً ۱۰ رقم ASCII و کد ملی با checksum واقعی بررسی شوند؛ کدپستی/کد ملی را برخلاف Domain خودکار Trim نکن.
- آدرس فقط از طریق Root کاربر تغییر کند. شناسه آدرس خارج از مجموعه همان کاربر باید رد شود؛ سایر آدرس‌ها و انتخاب فعالشان حفظ شوند. UserId فرمان باید از هویت معتبر میزبان بیاید؛ مثبت بودن عدد یا تست MediatR جای مجوزدهی نیست.
- ویرایش بدون آواتار، تصویر و رمز قبلی را حفظ کند و file/content-validator/hasher را فراخوانی نکند. در جایگزینی آواتار، avatar.png مشترک حذف نشود؛ mutation پروفایل فقط پس از اعتبارسنجی و آپلود موفق، در callback persistence انجام شود.
- Version و انتقال همان CancellationToken به Repository، عدم mutation پس از لغو خواندن، جبران فایل تازه در شکست، حذف قدیمی پس از Save و تفاوت FileCleanupException با rollback بررسی شوند. تست واحد را اثبات تراکنش SQL یا وجود واقعی شهر/کاربر در دیتابیس معرفی نکن.

## تست‌های Wallets
- مسیر Customers/Wallets/RequestDeposit سه فایل مستقل HandlerTests، ValidatorTests و PipelineTests دارد؛ Support همین حوزه صرفاً ورودی و portهای جایگزین را آماده کند.
- RequestWalletDeposit فقط تراکنش Deposit تأییدنشده می‌سازد؛ IsFinally=true، Withdrawal و enum نامعتبر رد شوند. مانده، مرجع پرداخت و زمان تأیید تغییر نکنند؛ تأیید پرداخت قابلیت جداگانه است و نباید از این فرمان قابل جعل باشد.
- مبلغ به ریال، حداقل 10000 و حداکثر 9999999999999999.99 با حداکثر دو رقم اعشار مؤثر است؛ صفرهای انتهایی اعشار معتبرند. توضیحات الزامی و حداکثر ۵۰۰ نویسه پس از Trim است.
- نبود کاربر، ساخت حساب تازه با AddAsync و Save، حساب موجود فقط با Save، حفظ سوابق و مانده، افزایش Version و شناسه تراکنش در Message نتیجه فعلی بررسی شوند. تکرار درخواست دو تراکنش pending مستقل می‌سازد؛ idempotency تأیید پرداخت را به درخواست شارژ تعمیم نده.
- همان CancellationToken به تمام Repositoryها منتقل شود؛ لغو پس از خواندن کاربر/حساب پیش از ادامه و mutation بررسی شود. شکست Add/Save موفقیت نیست؛ تست substitute تضمین rollback، قید یکتای حساب یا concurrency دیتابیس نیست. UserId معتبر باید در میزبان از هویت تأییدشده استخراج شود.

## تست‌های Wishlists
- مسیر Customers/Wishlists شامل AddItem و RemoveItem با فایل‌های مستقل HandlerTests، ValidatorTests و PipelineTests است؛ Support فقط ورودی‌ها و portهای مشترک همین حوزه را آماده کند.
- علاقه‌مندی به Book است و BookEditionId، MaximumPrice و WorstAcceptableCondition اختیاری‌اند. null به معنی نبود محدودیت است؛ شناسه نسخه مثبت، سقف قیمت مثبت با precision 18,2 و enum معتبر بررسی شوند. صفرهای انتهایی اعشار معتبرند؛ قاعده حداقل شارژ Wallet به قیمت علاقه‌مندی ارتباطی ندارد.
- افزودن به کاربر و کتاب موجود نیاز دارد؛ نسخه انتخابی باید متعلق به همان کتاب باشد. تکرار ترکیب BookId و BookEditionId حتی با ترجیحات متفاوت رد شود؛ علاقه‌مندی کلی کتاب و نسخه مشخص می‌توانند جداگانه وجود داشته باشند.
- تغییر فقط از طریق Root Wishlist و فهرست بارگذاری‌شده با UserId انجام شود. حذف آیتم خارج از همان فهرست، ورودی نامعتبر و حذف تکراری باید بدون Save و mutation رد شوند. افزودن فهرست تازه AddAsync و Save و فهرست موجود فقط Save می‌خواهد؛ شناسه آیتم جدید پس از Save شبیه‌سازی و در Data نتیجه بررسی شود.
- حفظ سایر آیتم‌ها، افزایش Version فقط در موفقیت، انتقال CancellationToken، لغو پس از هر خواندن و شکست Repository پوشش داده شوند. mock اثبات تراکنش، قید یکتا یا concurrency SQL نیست؛ UserId باید در میزبان از هویت معتبر استخراج شود و تست MediatR جای مجوزدهی HTTP نیست.

## تست‌های Cities
- مسیر Geography/Cities شامل Create و Edit با HandlerTests، ValidatorTests و PipelineTests مستقل است؛ Support فقط ورودی و Repository/Domain Service مشترک را آماده کند.
- نام شهر الزامی و حداکثر ۱۰۰ نویسه پس از Trim است؛ شناسه استان و در Edit شناسه شهر مثبت باشند. طول مرزی، null، whitespace، حفظ Command و خطاهای چند property بررسی شوند.
- وجود استان و تکراری نبودن نام در همان استان توسط CityIsValidForState بررسی می‌شود؛ Create شناسه مستثناشده 0 و Edit شناسه خود شهر را می‌فرستد. جابه‌جایی استان از رفتار Edit فعلی مجاز است ولی باید دوباره همین سرویس را بررسی کند؛ یکتایی سراسری نام شهر اختراع نکن.
- Create از Add همگام و Save async استفاده می‌کند؛ Edit از GetTracking و Save، بدون Add. مدل واقعی، نام نرمال‌شده، حفظ وضعیت در رد Domain و لغو پس از خواندن، NotFound، شکست Add/Save و انتقال همان CancellationToken بررسی شوند. Domain Service فعلی همگام است و توکن نمی‌گیرد.
- substitute وجود واقعی استان یا constraint SQL را ثابت نمی‌کند؛ تست MediatR اثبات مجوز مدیریتی HTTP نیست. City فعلی Version ندارد؛ برای مشابه‌سازی مدل‌های دیگر، assertion نسخه یا قرارداد خروجی شناسه اضافه نکن.

## تست‌های States
- مسیر Geography/States شامل Create و Edit با HandlerTests، ValidatorTests و PipelineTests مستقل است؛ Support فقط داده و Repository مشترک همین حوزه را آماده کند.
- نام استان الزامی و حداکثر ۱۰۰ نویسه پس از Trim است؛ در Edit شناسه استان مثبت باشد. null، whitespace، مرز طول، نام فارسی، شناسه‌های مرزی، حفظ ورودی و خطاهای چند property بررسی شوند.
- Create از Add همگام و Save async و Edit از GetTracking و Save بدون Add استفاده می‌کند. نام نرمال‌شده، حفظ شناسه، NotFound، حفظ وضعیت در رد Domain/لغو خواندن، خطای Add/Read/Save و انتقال همان CancellationToken بررسی شوند.
- State فعلی Domain Service یکتایی و Version ندارد؛ یکتایی نام یا تغییر نسخه را تأییدشده فرض نکن. قرارداد نتیجه فعلی OperationResult بدون شناسه است. مدل واقعی و pipeline واقعی MediatR تست شوند؛ substitute اثبات persistence و مجوز مدیریتی HTTP نیست.

## تست‌های Roles
- مسیر Identity/Roles شامل Create و Edit با HandlerTests، ValidatorTests و PipelineTests مستقل است؛ Support همان حوزه از مدل واقعی و Repository/Domain Service جایگزین استفاده کند.
- عنوان الزامی و حداکثر ۶۰ نویسه پس از Trim است. Permission در Application باید غیرnull، غیرخالی، بدون تکرار و شامل enumهای معتبر باشد؛ خطای عضو نامعتبر با مسیر Permission[index] بررسی شود. Domain فهرست خالی را مجاز می‌داند؛ این تفاوت را در تست مستقیم Handler با pipeline یکسان فرض نکن.
- Create از AddAsync و Save و Edit از GetTracking و Save بدون Add استفاده کند؛ توکن، NotFound، رد عنوان تکراری، رد ورودی، لغو و شکست Repository پوشش داده شوند. حفظ عنوان فعلی پس از Trim نباید سرویس یکتایی را فراخوانی کند.
- ویرایش مجوزها جایگزینی کل مجموعه است؛ از overload واحد Role.Edit(title, permissions, service) استفاده شود تا خطای مجوز یا عنوان باعث تغییر ناقص نقش نشود. حفظ وضعیت در شکست، کپی ورودی، RoleId فرزندان و حفظ شناسه نقش بررسی شوند. تست اصلاح این رفتار در Test.Domain نیز الزامی است.
- Role فعلی Version و نتیجه شناسه‌دار ندارد. مدیریت نقش عملیات دارای مجوز است؛ تست MediatR اثبات مجوزدهی HTTP و mock اثبات constraint یا تراکنش SQL نیست. قرارداد عمومی Permission را صرفاً برای جمع‌بودن نام بدون بررسی مصرف‌کننده تغییر نده.

## تست‌های Listings
- مسیر Marketplace/Listings شامل Create و Edit با HandlerTests، ValidatorTests و PipelineTests مستقل است؛ Support همین حوزه مدل واقعی و portهای Repository و TimeProvider کنترل‌شده را آماده کند.
- قیمت مثبت ریالی با precision 18,2، موجودی صفر معتبر و موجودی منفی نامعتبر، تخفیف null یا ۰ تا ۹۹ و مثبت‌ماندن قیمت نهایی پس از Round/AwayFromZero بررسی شوند؛ مرز 0.49 و 0.50 با تخفیف ۹۹ درصد مهم است. صفرهای انتهایی اعشار معتبرند.
- توضیح وضعیت الزامی با حداکثر ۲۰۰۰ نویسه پس از Trim است؛ نام تصویر null فقط برای New مجاز، اما رشته خالی در همه وضعیت‌ها نامعتبر است و طول نهایی حداکثر ۱۲۰ است. نام تصویر در قرارداد فعلی فایل آپلودشده نیست؛ تست mock یا نام غیرخالی صحت بایت/مالکیت تصویر واقعی را ثابت نمی‌کند و file port فرض نشود.
- Create به فروشنده Accepted و نسخه موجود نیاز دارد، عرضه را فعال و Seller.ParticipateInSale را اجرا می‌کند؛ Version هر دو و یک Save از Repository عرضه بررسی شوند. ذخیره واقعی هر دو Root باید در scope مشترک باشد؛ mock اثبات تراکنش و رقابت SQL نیست.
- Edit فقط از عرضه متعلق به SellerId فرمان و از GetTracking استفاده کند؛ مالکیت نامعتبر NotFound است. SellerId و BookEditionId حفظ شوند؛ Edit وضعیت فعال را تغییر نمی‌دهد. رزرو با ExpiresAt بزرگ‌تر از زمان کنترل‌شده ویرایش را مسدود می‌کند؛ زمان مساوی یا گذشته مسدود نیست. شکست و لغو پیش از mutation نباید وضعیت یا Version را تغییر دهد.
- رد ورودی در MediatR پیش از Repository، انتقال توکن، شکست خواندن/Add/Save و لغو میان عملیات بررسی شوند. SellerId باید در میزبان از هویت معتبر استخراج شود؛ این تست‌ها اثبات مجوز HTTP نیستند و شکست ذخیره را rollback حافظه معرفی نکن.

## تست‌های Sellers
- مسیر Marketplace/Sellers شامل Create، Edit و ChangeStatus با HandlerTests، ValidatorTests و PipelineTests مستقل است؛ Support همان حوزه فقط ورودی و Repository/Domain Service مشترک را آماده کند.
- نام فروشگاه الزامی و حداکثر ۲۰۰ نویسه پس از Trim است؛ کد ملی مطابق checker مشترک با checksum واقعی بررسی شود و برخلاف نام Trim نشود. null، whitespace، رقم‌های غیر ASCII، طول و checksum نامعتبر، حد مرزی و شناسه مثبت بررسی شوند.
- Create از Add همگام و Save async استفاده می‌کند؛ SellerStatus اولیه Now و Version اولیه صفر است. CheckSellerInfo وجود کاربر و عدم تکرار کاربر/کد ملی را از طریق قرارداد Domain بررسی می‌کند؛ mock این قرارداد اثبات SQL واقعی نیست و Repository کاربر جدیدی در تست فرض نشود.
- Edit از GetTracking و مالکیت UserId استفاده کند؛ عدم مالکیت NotFound و درخواست وضعیت متفاوت Error است. پروفایل نباید وضعیت یا UserId را تغییر دهد. کد ملی تازه بررسی یکتایی می‌خواهد و کد ملی فعلی نباید دوباره در سرویس بررسی شود.
- ChangeStatus عملیات مدیریتی مستقل است و فقط enum معتبر می‌گیرد؛ حفظ پروفایل، افزایش Version و UpdatedAt و رفتار فعلی درخواست وضعیت یکسان (Save و افزایش نسخه) تست شوند. مجوز HTTP از این تست‌ها نتیجه نشود؛ UserId در میزبان از هویت معتبر بیاید.
- انتقال توکن، لغو پس از خواندن پیش از mutation، رد دامنه بدون Save، حفظ وضعیت در شکست اعتبارسنجی، خطای سرویس/Add/Read/Save و اجرای واقعی MediatR پوشش داده شوند. شکست Save تضمین rollback حافظه نیست و تست واحد تضمین رقابت SQL نمی‌دهد.

## تست‌های Orders
- مسیر Sales/Orders شامل AddItem، RemoveItem، IncreaseItemQuantity، DecreaseItemQuantity، Checkout، Cancel، ExpireReservation، ConfirmPayment، Ship و Deliver است؛ هر عملیات HandlerTests، ValidatorTests و PipelineTests مستقل و آماده‌سازی مشترک در Support دارد.
- مدل Order/Listing/Seller و Value Objectها واقعی باشند؛ Repository، IOrderPaymentVerifier و TimeProvider جایگزین شوند. زمان رزرو ثابت باشد؛ تست واحد به درگاه یا SQL وصل نشود و اثبات transaction/concurrency واقعی معرفی نشود.
- سبد فقط Pending قابل تغییر است؛ snapshot از کاتالوگ معتبر با قیمت SalePrice ساخته شود. افزایش تعداد باید قیمت، نسخه، وضعیت و توضیح عرضه و موجودی آزاد را دوباره بررسی کند. کاهش تعداد به صفر حذف آیتم محسوب نمی‌شود و رد می‌شود؛ حذف مسیر مستقل دارد.
- Checkout تمام عرضه‌ها را پیش از mutation بررسی کند؛ رد عرضه دوم نباید عرضه اول را رزرو کند. نرخ ارسال هر فروشنده و مدت رزرو فقط از CheckoutPolicy و زمان از TimeProvider باشند؛ چند فروشنده، یک Save سفارش، Version فروشنده و رزرو Listing بررسی شوند.
- آدرس Checkout با AddressDetails هماهنگ است: طول پس از Trim، نام/نام خانوادگی با حداقل فعلی Application دو و حداکثر ۵۰، آدرس حداکثر ۵۰۰، کدپستی ۱۰ رقم ASCII، تلفن مطابق DomainGuard.Phone و کد ملی مطابق checksum مشترک. کدپستی/کد ملی Trim نشوند؛ حداقل یک نویسه Domain با حداقل دو نویسه Application تفاوت دارد.
- ConfirmPayment فقط نتیجه verifier را بپذیرد؛ OrderId، مرجع دقیق پاسخ درگاه، ارز IRR، مبلغ سفارش، وجود/تعداد/انقضای همه رزروها بررسی شوند. تکرار همان پرداخت دوباره راستی‌آزمایی ولی بدون کاهش موجودی یا Save مجدد موفق شود؛ مقایسه مرجع ذخیره‌شده normalization دامنه را رعایت کند. نتیجه mock اثبات مالکیت واقعی پرداخت نزد درگاه نیست.
- Cancel فقط Pending/AwaitingPayment؛ لغو پرداخت‌شده نیازمند refund جداست. لغو تکراری بی‌اثر و انقضا فقط پس از رسیدن زمان AwaitingPayment عمل کند؛ مرز مساوی انقضا و آزادشدن تمام رزروها تست شوند.
- Ship هویت مالک فروشنده و Deliver هویت صاحب سفارش را کنترل می‌کند؛ مرسوله باید متعلق به فروشنده همان سفارش باشد. تحویل بخشی سفارش را تا تحویل همه مرسوله‌ها Shipping نگه دارد؛ وضعیت و کد رهگیری نامعتبر بدون mutation/Save رد شوند.
- شناسه‌های فرمان در میزبان از هویت معتبر بیایند؛ ConfirmPayment و ExpireReservation مجوز مناسب لازم دارند. Pipeline اثبات مجوز HTTP نیست. خطای Repository، لغو پس از خواندن پیش از mutation، توکن یکسان، حفظ وضعیت در رد و تفاوت Save ناموفق با rollback حافظه بررسی شوند.

## تست‌های Shared
- اعتبارسنجی مشترک Shop.Application در Shared/Validation و هماهنگی portهای فایل Common.Application در Shared/Files تست شود؛ نام namespace با مسیر هماهنگ باشد.
- برای Slug ورودی معتبر و نامعتبر، مرز طول، normalization مجاز، حفظ ورودی و مسیر property و انتشار خطاهای غیر دامنه بررسی شوند. ثابت و interface بدون رفتار تست مستقل لازم ندارد.
- آپلود با portهای جایگزین تست شود: ترتیب validation/upload/persist/cleanup، انتقال توکن، لغو حین validation بدون upload و لغو پس از upload همراه جبران بررسی شوند.
- شکست همگام و async ذخیره، حفظ خطای اصلی و خطای جبران و DataWasSaved در شکست پاک‌سازی پس از ذخیره موفق بررسی شوند. پاک‌سازی از توکن مستقل استفاده کند؛ decoder و storage واقعی در Infrastructure تست شوند.

## اجرا و گزارش
- از ریشه: `dotnet test Test/Test.Application/Test.Application.csproj --no-restore`؛ در صورت محدودیت محیط، علت و فرمان واقعی گزارش شود و پکیج اینترنتی خودکار دریافت نشود.
- تعداد موفق، ناموفق و skip، تغییر Validator و محدودیت پوشش گزارش شوند. تست‌های حذف‌شده قبلی کاربر در تعداد تست‌های موجود محاسبه یا بازیابی نشوند.
