# قواعد کار در Shop.Application

## محدوده و مبنای تصمیم
- این راهنما مخصوص این پوشه و زیرپوشه‌های آن است و همراه `../../../AGENTS.md` خوانده می‌شود. دستور صریح کاربر مقدم است.
- پیش از تغییر، status و diff، use case، مدل Domain و تست‌های مرتبط را بررسی کن. تغییرات موجود کاربر را حفظ کن و از reset، clean، بازنویسی یا قالب‌بندی نامرتبط پرهیز کن.
- قواعد کسب‌وکار در `../../../docs/DOMAIN.md` و ملاحظات داده در `../../../docs/DATABASE.md` مستند شده‌اند. هنگام تغییر Domain، راهنمای `../Shop.Domain/AGENTS.md` نیز در محدوده همان لایه رعایت شود.
- مبنای تصمیم، صحت بیزنس مدل و مرز Aggregate است. برای ساده کردن Handler، Guard دامنه، کنترل مالکیت، اعتبارسنجی مالی یا تضمین تراکنش را حذف نکن. قابلیت تأییدنشده را موجود فرض نکن.

## مسئولیت و جهت وابستگی
- Application هماهنگ‌کننده use case است: دریافت ورودی معتبر، بررسی دسترسی و پیش‌شرط‌های کاربردی، بارگذاری Rootها، فراخوانی رفتار Domain، ذخیره و ساخت نتیجه.
- ProjectReferenceهای فعلی به Common.Application و Shop.Domain هستند. وابستگی مستقیم به Shop.Infrastructure، Shop.Query، Presentation، EF Core، ShopContext، DbSet و SQL اضافه نکن.
- Repositoryها و Domain Serviceهای فعلی قراردادهای Domain هستند. سرویس خارجی لازم برای use case باید پشت قرارداد مناسب Application مانند IOrderPaymentVerifier باشد؛ adapter فنی در لایه بیرونی بماند.
- invariant، محاسبات اصلی پول و موجودی و انتقال وضعیت متعلق به Domain هستند؛ Handler نباید با setter، reflection، mutation فرزند یا دست‌کاری collection آن‌ها را دور بزند.
- Entity یا IQueryable را خروجی use case نکن. نتیجه باید OperationResult، داده خروجی کوچک یا شناسه‌ای باشد که مطابق قرارداد فعلی نیاز است؛ جزئیات persistence را منتشر نکن.

## پیاده‌سازی سرویس‌های Domain
- پیاده‌سازی سرویس‌های Domain در `<Area>/<AggregatePlural>/Services`، به‌صورت internal sealed و با قرارداد Repositoryهای Domain باشد؛ EF، ShopContext و SQL وارد آن نشوند. قرارداد و invariant در Domain می‌مانند.
- ApplicationBootstrapper هر هفت سرویس Author، Book، Category، User، City، Role و Seller را scoped ثبت می‌کند و ثبت مجدد نباید descriptor تکراری بسازد. پیاده‌سازی و ثبت این سرویس‌ها فقط در Application است؛ Infrastructure سرویس تکراری ثبت نکند. ترتیب راه‌اندازی این دو لایه انتخاب سرویس را تغییر نمی‌دهد؛ هر دو bootstrapper در composition root فراخوانی شوند و ثبت صریح مصرف‌کننده و mockهای تست حفظ شوند.
- InitDomainServices فقط هفت سرویس Domain را ثبت می‌کند و توسط Init فراخوانی می‌شود؛ fixtureهای persistence می‌توانند بدون ثبت Handlerها و وابستگی درگاه پرداخت از آن استفاده کنند.
- تست سرویس‌ها در مسیر متناظر Services در Test.Application باشد؛ predicate واقعی، مسیر موفق و رد، کنارگذاشتن شناسه جاری در صورت وجود در قرارداد، خطای Repository و عدم نوشتن بررسی شوند. تست mock جای تضمین یکتایی یا سازگاری SQL نیست.

## پوشه‌بندی و نام‌گذاری
- ساختار فعلی بر اساس بخش‌های کسب‌وکار Domain است: Catalog/Books، Catalog/Editions، Catalog/Categories، Catalog/Reviews، Marketplace/Sellers، Marketplace/Listings، Sales/Orders، Customers/Users، Customers/Wallets، Customers/Wishlists، Identity/Roles، Geography/Cities، Geography/States، Content/Banners، Content/Sliders و Shared/Files. این بخش‌ها microservice مستقل نیستند.
- use case جدید را کنار قابلیت مرتبط قرار بده؛ برای قابلیت تازه از مسیر مسئولیت کسب‌وکار مطابق Domain مانند `Catalog/<Feature>/<UseCase>` استفاده کن. پوشه موازی برای قابلیت موجود یا دسته عمومی بی‌معنا مانند Managers نساز.
- الگوی معمول هر عملیات: `<Action><Feature>Command`، `<Action><Feature>CommandHandler` و `<Action><Feature>CommandValidator` در پوشه همان عملیات است. هر Command، Handler، Validator، interface و DTO مستقل در فایل جدا با نام همان نوع قرار بگیرد؛ فایل کلی مانند BookEditionCommands.cs یا WishlistCommands.cs نساز. helper خصوصیِ صرفاً داخلی می‌تواند داخل کلاس مالک بماند.
- نام‌ها از واژگان مدل فعلی بیایند: Book برای اثر، BookEdition برای نسخه انتشار و Listing برای عرضه فروشنده؛ Product و Inventory را برای این مفاهیم به کار نبر. شناسه عرضه ListingId است.
- نام Command فعل و موضوع روشن داشته باشد: CreateBookCommand، AddBookImageCommand، CreateListingCommand، AddOrderItemCommand و AddUserAddressCommand. برای فرزند، نام مالک پیش از نام فرزند بیاید؛ مانند BookImage و OrderItem.
- نام رفتار واقعی را بیان کند: RequestWalletDepositCommand فقط درخواست واریز ثبت می‌کند و به معنی تأیید یا افزایش قطعی موجودی نیست. از نام کلی مثل Process، Manage و نام گمراه‌کننده برای رفتار مالی پرهیز کن.
- پسوند اعتبارسنج همیشه CommandValidator است؛ CommandInputValidator و CommandValidation نساز. نام فایل نوع مستقل با نام همان نوع برابر باشد؛ تغییر نام شامل constructor، Handler، Validator، namespace، مصرف‌کننده و تست است.
- پوشه‌ها به شکل <BusinessArea>/<AggregatePlural>/<UseCase> باشند؛ فعل‌های کوتاه روشن مانند Create، Edit، AddImage، RemoveImage، AddItem، RemoveItem، IncreaseItemQuantity، RequestDeposit، Ship، Deliver، ConfirmPayment و ExpireReservation. namespace دقیقاً با مسیر هماهنگ باشد.
- نام Handler دقیقاً نام Command به‌اضافه Handler باشد؛ مثلاً AddWishlistItemCommandHandler، نه AddWishlistCommandHandler. هر Handler فقط یک Command را پیاده کند؛ وابستگی‌های بلااستفاده باقی‌مانده از تفکیک را حذف کن.
- قرارداد سرویس و داده پاسخ آن در فایل‌های مستقل و کنار use case مصرف‌کننده قرار بگیرند؛ نمونه فعلی Sales/Orders/ConfirmPayment/Services است. فقط اشتراک واقعی بین use caseها، انتقال به سطح Aggregate یا Shared را توجیه می‌کند.
- ریشه Shop.Application فقط bootstrapper و فایل پروژه/راهنما را نگه دارد؛ پوشه Commands یا Handlers سراسری موازی ساختار حوزه نساز.
- collection با نام جمع و متغیر/فیلد با موضوع واقعی مدل نام‌گذاری شود؛ مانند book، _bookRepository و authorIds. تغییر نام قرارداد عمومی یا فیلد سریال‌شده نیازمند بررسی تمام مصرف‌کننده‌هاست؛ در گزارش، تغییرات ناسازگار قرارداد را اعلام کن.
- `Shared/Files/StorageAreas` نام‌های منطقی محل ذخیره دارد؛ مسیر واقعی فقط در Infrastructure نگاشت می‌شود و این پوشه محل قواعد کسب‌وکار یا هماهنگی use caseها نیست.

الگوی پوشه هر use case:
```text
<Area>/<AggregatePlural>/<UseCase>/
    <Action><Model>Command.cs
    <Action><Model>CommandHandler.cs
    <Action><Model>CommandValidator.cs
    Services/                         فقط در صورت نیاز به port محلی
        I<Service>.cs
        <ServiceResult>.cs
```
- Catalog/Editions شامل Create و Edit و Customers/Wishlists شامل AddItem و RemoveItem است. Sales/Orders شامل AddItem، RemoveItem، IncreaseItemQuantity، DecreaseItemQuantity، Checkout، Cancel، ExpireReservation، ConfirmPayment، Ship و Deliver است.
- Common.Application بر اساس مسئولیت فنی مستقل از provider پوشه‌بندی می‌شود؛ ساختار use case فروشگاه را به آن تحمیل نکن. خانواده‌های generic/nongeneric فعلی IBaseCommand، IBaseCommandHandler و OperationResult استثنای مستندِ هم‌فایلی هستند؛ نوع عمومی نامرتبط به آن فایل‌ها اضافه نکن.

## CQRS و Handler
- وقتی API دامنه Value Object می‌گیرد، Handler ورودی خام Command/DTO را پیش از mutation به نوع دامنه تبدیل کند؛ مانند new Slug(request.Slug) و new AddressDetails(...). Value Object موجود را مستقیم منتقل کن و برای فراخوانی Domain آن را به string باز و دوباره نساز. قرارداد HTTP/Command لازم نیست نوع دامنه را مستقیماً expose کند؛ اعتبارسنجی ورودی و Guard دامنه مرزهای مستقل‌اند.
- Commandها از IBaseCommand یا IBaseCommand<TData> و Handlerها از IBaseCommandHandler متناظر استفاده کنند؛ قرارداد نتیجه OperationResult فعلی را حفظ کن.
- Query و جست‌وجوی DTO در Shop.Query بمانند. بارگذاری داده برای اجرای یک Command مجاز است، اما Query نتیجه معتبرِ مسیر نوشتن یا مجوز خرید محسوب نمی‌شود.
- هر Handler مسئول یک هدف کاربردی روشن باشد. از فراخوانی زنجیره Commandها برای پنهان کردن Saveهای متعدد، دور زدن validation یا ساخت تراکنش مبهم خودداری کن.
- ترتیب کار تا جای ممکن: بررسی ورودی و مجوز، بارگذاری، کنترل همه پیش‌شرط‌ها، اجرای رفتار Domain، یک ذخیره منطقی و سپس نتیجه موفق.
- یافت نشدن و عدم مالکیت را مطابق سیاست use case و بدون افشای وجود داده شخص دیگر گزارش کن. برای ایجاد Root تازه، Add و Save لازم را فراموش نکن.
- Command ورودی را منبع حقیقت برای قیمت، موجودی، مانده، snapshot خرید، وضعیت تأیید یا مالکیت ندان؛ داده معتبر را از Rootها و سرویس مورداعتماد بخوان.

## اعتبارسنجی و pipeline
- ورودی‌های جدید با FluentValidation از نظر شناسه، طول، قالب، محدوده، null و collection بررسی شوند؛ طول، precision و واحد باید با Domain و mapping سازگار باشند؛ صفرهای انتهایی decimal نباید به‌عنوان اعشار غیرقابل ذخیره رد شوند. validation جای Guard دامنه نیست.
- ApplicationBootstrapper با MediatR، Handlerها و با scan قرارداد IValidator<>، Validatorها را ثبت می‌کند. CommonBootstrapper رفتار CommandValidationBehavior را ثبت می‌کند؛ ثبت و اجرای واقعی را تست کن.
- pipeline فعلی ValidateAsync را به‌ترتیب و با CancellationToken اجرا می‌کند؛ Validatorهای دارای سرویس scoped مشترک را موازی نکن و I/O را در rule همگام مسدود نکن. validation صرفاً با فراخوانی مستقیم Handler اجرا نمی‌شود.
- نبود Validator برای بعضی Commandهای فعلی به معنی کامل بودن validation نیست؛ ورودی هر رفتار افزوده یا اصلاح‌شده را بررسی و validation لازم را اضافه کن.
- یکتایی یا موجودی با Validator تضمین قطعی نمی‌شود؛ کنترل Domain، constraint دیتابیس و رسیدگی به تعارض ذخیره نیز لازم‌اند.

## هویت، دسترسی و اطلاعات حساس
- UserId و SellerId ورودی باید در میزبان از هویت تأییدشده ساخته شوند؛ معتبر بودن عدد شناسه، احراز هویت نیست. Handler مالکیت Root و رابطه فروشنده با کاربر را نیز کنترل کند.
- عملیات مدیریتی، تغییر نقش/وضعیت، تأیید پرداخت و انقضای رزرو نیازمند caller مورداعتماد و مجوز متناسب‌اند. وجود Command مجوز ساخت endpoint عمومی نیست. تغییر وضعیت فروشنده فقط با ChangeSellerStatusCommand مدیریتی است؛ EditSellerCommand برای مالک، پروفایل را تغییر می‌دهد و مجوز تأیید فروشنده نیست.
- HttpContext، Controller، ClaimsPrincipal و وضعیت درخواست HTTP را وارد رفتارهای تازه Application نکن؛ داده یا abstraction لازم را صریح تزریق کن. سیاست دسترسی نباید فقط به مخفی بودن UI تکیه کند.
- رمز خام، hash رمز، کد ملی، توکن، اطلاعات درگاه و connection string را در لاگ یا نتیجه عمومی منتشر نکن. Domain باید hash دریافت کند؛ Application فقط IPasswordHasher را فراخوانی می‌کند؛ پیاده‌سازی Pbkdf2PasswordHasher در Infrastructure رمز جدید و بررسی hash قدیمی را پشتیبانی می‌کند. میزبان آینده باید از همین قرارداد Verify استفاده کند. این ابزار به معنی تکمیل احراز هویت نیست.
- ورودی را مستقیم روی Entity نگاشت نکن؛ فقط فیلدهای مجاز عملیات را به رفتار مشخص Domain منتقل کن تا overposting رخ ندهد.

## سفارش، پول و پرداخت
- Book، BookEdition و Listing مستقل‌اند. snapshot سفارش از داده معتبر ساخته شود و تاریخچه خرید از کاتالوگ زنده بازسازی نشود.
- Checkout باید قیمت، Edition، شرایط عرضه، موجودی آزاد و فروشنده تأییدشده را دوباره بررسی کند. نرخ ارسال و مدت رزرو فقط از CheckoutPolicy و زمان از TimeProvider بیاید.
- در مسیر فروش، Seller.ParticipateInSale برای مشارکت در کنترل concurrency استفاده می‌شود؛ EnsureCanSell تنها بررسی است و جای تغییر Version را نمی‌گیرد.
- Order و تمام رزروهای Listing در یک scope و یک Context مشترک، با یک Save تراکنشی ذخیره شوند. Application نباید DbContext یا تراکنش EF بسازد یا میان عملیات Save جداگانه بزند.
- ConfirmOrderPayment فقط از IOrderPaymentVerifier استفاده کند؛ adapter باید تعلق پرداخت به merchant و سفارش، مرجع، مبلغ و ارز IRR را راستی‌آزمایی کند. flag یا callback تأییدنشده مشتری منبع تأیید نیست.
- تأیید تکراری همان پرداخت نباید دوباره موجودی را کم کند. تکرار ناسازگار با مرجع/مبلغ دیگر باید رد شود. پرداخت منقضی یا لغو سفارش پرداخت‌شده را با تغییر ساده Status حل نکن؛ reconciliation و refund فرایند جدا می‌خواهند.
- WalletAccount مستقل است؛ درخواست شارژ اعتبار ایجاد نمی‌کند و IsFinally مشتری نباید موجودی را تغییر دهد. برداشت، تأیید و retry باید قواعد مرجع یکتا و idempotency دامنه را حفظ کنند.
- مبالغ جدید decimal و IRR با حداکثر دو رقم اعشار هستند؛ حداقل شارژ فعلی 10000 ریال است. تومان را ضمنی وارد قرارداد ریالی نکن و واحد داده تاریخی را حدس نزن.

## ذخیره، هم‌زمانی و اثرهای خارجی
- برای تغییر Root از متد tracking قرارداد Repository استفاده کن؛ جزئیات AsTracking و EF در Infrastructure بماند. Repositoryهای یک use case باید همان scope ذخیره را داشته باشند.
- نتیجه موفق فقط بعد از تکمیل ذخیره لازم برگردد. لغو درخواست را پیش از Save و پس از خواندن‌های لازم پیش از mutation حساس بررسی کن؛ این بررسی جای انتقال توکن به Repository و EF را نمی‌گیرد. خطای Save، uniqueness یا concurrency را موفقیت یا خطای یافت‌نشدن جا نزن؛ ترجمه خطای فنی در مرز مناسب و بدون وابستگی EF در Application انجام شود.
- retry کور روی Handler مالی یا رزرو ممنوع است. retry باید با بارگذاری و اعتبارسنجی دوباره، تشخیص تکرار و سیاست صریح همراه باشد؛ وضعیت tracked شکست‌خورده نباید بعداً تصادفاً Save شود.
- تراکنش دیتابیس، فایل‌سیستم یا درگاه را rollback نمی‌کند. برای فایل یا سرویس خارجی، ترتیب عملیات، شکست جزئی و جبران را طراحی و تست کن؛ فایل قدیمی را پیش از اطمینان از ثبت جایگزین حذف نکن و فایل تازه رهاشده را نادیده نگیر.
- دسترسی فایل از IFileStorage باشد؛ path و نام ارسالی مشتری را مستقیم برای حذف یا ذخیره استفاده نکن. نوع، حجم، مسیر مجاز و نام تولیدشده بررسی شوند؛ صرف پسوند فایل تضمین محتوا نیست.
- Commandهای فایل از IUploadedFile مستقل از HTTP استفاده می‌کنند؛ IFormFile و FormFileAdapter فقط در Presentation باشند. تشخیص تصویر از IFileContentValidator و hash از IPasswordHasher فراخوانی شوند و پیاده‌سازی فنی در Infrastructure بماند.
- DomainEvent collection به معنی انتشار نیست. dispatch خودکار، outbox، صف، job انقضا و اعلان فعلاً مفروض نباشند؛ بدون نیاز اثبات‌شده زیرساخت توزیع‌شده اضافه نکن.

## خطا و قرارداد نتیجه
- برای نتایج کاربردی شناخته‌شده از Success، NotFound و Error موجود با معنای درست استفاده کن؛ HTTP status و ProblemDetails مسئولیت Presentation هستند.
- Guard دامنه باید نوع خطای دامنه خود را حفظ کند. هنگام ترجمه خطا، نوع اختصاصی یا کد پایدار را تشخیص بده؛ متن فارسی exception را parse نکن. خطای اعتبارسنجی pipeline فعلاً InvalidCommandException است.
- catch عمومی، بلعیدن exception، بازگرداندن پیام داخلی فنی به مشتری یا تبدیل همه شکست‌ها به یک نتیجه موفق ممنوع است. خطای لغو درخواست را خطای بیزنس معرفی نکن.
- خطاهای کاربردی متمایز تازه، در صورت نیاز نوع یا کد مشخص در بخش مربوط داشته باشند؛ برای هر پیام ساده کلاس مستقل نساز و استثنای use case را به Common.Domain منتقل نکن.

## C#، Clean Code و SOLID
- Nullable و ImplicitUsings فعال‌اند؛ namespace بلوکی، تورفتگی چهار فاصله و سبک فایل مجاور حفظ شود. PascalCase برای نوع/عضو عمومی، I برای interface، camelCase برای پارامتر و _camelCase برای فیلد خصوصی باشد.
- Handler با constructor injection و وابستگی‌های محدود و مشخص ساخته شود؛ service locator، ساخت دستی سرویس فنی، static mutable state و گرفتن IServiceProvider در Handler اضافه نکن.
- SRP: هماهنگی use case از invariant و I/O فنی جدا باشد. DIP/ISP: به قرارداد کوچک موردنیاز وابسته باش. OCP/LSP: توسعه رفتار، معنا و پیش‌شرط قراردادهای فعلی را نشکند. interface یا inheritance بدون نیاز نساز.
- I/O را async انجام بده؛ Result، Wait، async void و Task.Run برای پوشاندن I/O همگام ممنوع‌اند. CancellationToken را به API پشتیبان منتقل کن؛ تمام متدهای async Repository توکن می‌پذیرند؛ Handler باید همان توکن درخواست را صریح منتقل کند.
- روی Repositoryهای دارای Context مشترک، عملیات دیتابیس را با Task.WhenAll هم‌زمان نکن. زمان قابل تست را تزریق کن؛ در رفتار تازه به ساعت سراسری یا وضعیت محیط متکی نباش.
- null، داده پیدا‌نشده و خطا را صریح مدل کن؛ با null-forgiving یا خاموش کردن Nullable مشکل را پنهان نکن. abstraction، Generic Handler یا BaseService فقط برای اشتراک واقعی و بدون مخفی کردن جریان بیزنس ایجاد شود.

## تست و شرط پایان کار
- پروژه `../../Test/Test.Application/Test.Application.csproj` اکنون وجود دارد؛ تست رفتارهای تازه/اصلاح‌شده Application در همان پروژه و مطابق feature/use case نوشته شود. تست invariant دامنه در Test.Domain، تست واقعی SQL در Test.Infrastructure و تست HTTP در پروژه Presentation مناسب باقی بماند؛ تست‌های قدیمی را بی‌دلیل جابه‌جا نکن.
- از xUnit و ابزارهای واقعاً ثبت‌شده در csproj تست استفاده کن. برای interfaceهای Repository، verifier و سرویس خارجی از NSubstitute موجود در پروژه مربوط، در صورت تأیید وابستگی، استفاده کن؛ نصب‌شدن آن در Test.Domain به معنی نصب در Test.Application نیست. خود Handler و مدل Domain واقعی باشند.
- موفقیت، ورودی نامعتبر، یافت‌نشدن، عدم مالکیت، پیش‌شرط نامعتبر، شکست ذخیره و انتقال CancellationToken را متناسب با عملیات تست کن. در مسیر رد، عدم Save و عدم اثر مالی/خارجی را نیز بررسی کن.
- در پرداخت/رزرو، درخواست تکراری، مبلغ/ارز/مرجع ناسازگار، انقضا، فروشنده تعلیق‌شده، تغییر قیمت و کمبود موجودی تست شوند. mock تضمین تراکنش و concurrency SQL نیست؛ آزمون واقعی مربوط در Infrastructure لازم است.
- تست مستقل Handler جای تست pipeline را نمی‌گیرد؛ ثبت Validator، رد ورودی از مسیر MediatR و عدم اجرای Handler پس از validation ناموفق را نیز برای تغییر pipeline/DI بررسی کن.
- زمان و پاسخ سرویس خارجی کنترل‌شده باشند؛ تست واحد به شبکه، درگاه، فایل واقعی کاربر یا دیتابیس واقعی وصل نشود.
- از ریشه مخزن، متناسب با تغییر اجرا کن:
```powershell
dotnet build KetabKhone.slnx --no-restore
dotnet test Test/Test.Application/Test.Application.csproj --no-restore
dotnet test Test/Test.Domain/Test.Domain.csproj --no-restore
```
- اجرای تست‌های Infrastructure، نیاز محیط و opt-in دیتابیس موقت مطابق راهنمای ریشه و تنظیمات واقعی همان پروژه باشد. پکیج مفقود، restore لازم و محدودیت محیط را دقیق گزارش کن؛ بدون مجوزِ دریافت، restore اینترنتی انجام نده.
- در پایان، diff/status را بررسی و تغییرات خود را از تغییرات قبلی جدا کن. قانون/قرارداد تغییرکرده، فایل‌های اصلی، اثر داده، دستورهای واقعاً اجراشده، نتیجه Build و تعداد تست موفق/ناموفق/skip گزارش شوند. اجرای انجام‌نشده را موفق اعلام نکن.
