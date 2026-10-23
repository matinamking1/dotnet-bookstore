# راهنمای Shop.Infrastructure

## محدوده و اصل تصمیم‌گیری
- این راهنما برای تمام زیرشاخه‌های `Shop/Shop.Infrastructure` است و همراه `AGENTS.md` ریشه اجرا می‌شود؛ دستور صریح کاربر اولویت دارد.
- قبل از کار status و diff مرتبط را بخوان؛ تغییرات staged، unstaged و untracked قبلی کاربر را حفظ کن. reset، clean، حذف یا بازنویسی تغییرات نامرتبط مجاز نیست.
- مبنای طراحی، حفظ قوانین بیزنس و مرز Aggregateهای Domain است. محدودیت ORM، ساده‌تر شدن query یا سرعت، مجوز دور زدن invariant نیست.
- ابتدا مدل، قرارداد مصرف‌کننده و نگاشت موجود را بخوان؛ قابلیت تأییدنشده را موجود فرض نکن. تصمیم‌های داده در `docs/DATABASE.md` و مدل بیزنس در `docs/DOMAIN.md` ثبت شده‌اند.
- تغییر را به نیاز محدود کن؛ پکیج و ابزار تازه فقط برای نیاز واقعی اضافه شود. connection string، رمز، token، داده شخصی و اطلاعات درگاه در کد، تست یا گزارش قرار نگیرند.

## مرز معماری و وابستگی
- پروژه فعلی net10.0 است و به `Shop.Domain` و `Common.Application` ارجاع دارد؛ پکیج‌های فعلی EF Core/SQL Server، Dapper و System.Drawing.Common هستند.
- اینجا محل پیاده‌سازی قراردادهای Domain و portهای Common.Application، persistence، فایل، hash و اتصال به سرویس بیرونی است. قرارداد مشترک به لایه داخلی و پیاده‌سازی تکنولوژی به این لایه تعلق دارد.
- invariant و تغییر وضعیت بیزنس در Domain، هماهنگی use case و ترتیب Save در Application، و HTTP و هویت درخواست در Presentation می‌ماند.
- Infrastructure به `Shop.Application`، `Shop.Query` یا Presentation وابسته نشود؛ برای حل dependency cycle از service locator یا reflection استفاده نکن.
- `Shop.Query` فعلاً برای DTOخوانی مستقیم به ShopContext دسترسی دارد؛ این الگوی موجود را با مجاز بودن EF در Command Handlerها اشتباه نگیر.
- Repository و Domain Service نباید Handler، endpoint، OperationResult یا DTO نمایشی بسازند. Query خواندنی نباید ذخیره یا mutation مالی انجام دهد.
- DomainEvent فعلاً فقط قرارداد و collection دارد؛ dispatcher، outbox، cache، message broker و worker خودکار موجود فرض نشوند.

## پوشه‌بندی و نام‌گذاری
- `Persistent.Ef`: ShopContext، Configuration، Repository و `Migrations`.
- `Persistent.Dapper`: اتصال و پیاده‌سازی خواندن SQL در صورت نیاز واقعی.
- `Persistence/DatabaseTables`: مرجع مشترک نام و schema همه جدول‌ها برای EF و Dapper است؛ نگاشت‌ها از Name/Schema و SQL از QualifiedName استفاده کنند. نام جدول از ورودی کاربر ساخته نشود و مقادیر SQL پارامتری بمانند. تغییر ثابت، جای migration واقعی را نمی‌گیرد؛ migration و snapshot تاریخی به ثابت‌های قابل تغییر وابسته نشوند.
- سرویس‌های Domain مبتنی بر Repository فقط در Application پیاده و ثبت می‌شوند؛ پوشه DomainServices و پیاده‌سازی تکراری در Infrastructure ایجاد نکن. قرارداد Repository و adapterهای persistence در Infrastructure پیاده شوند؛ تست واحد سرویس‌ها در Test.Application است.
- `Files`: پیاده‌سازی `IFileStorage` و `IFileContentValidator`؛ `Imaging`: پردازش تصویر وابسته به decoder.
- `Security`: پیاده‌سازی `IPasswordHasher`؛ `Security/Legacy`: سازگاری الگوریتم‌های قدیمی، نه انتخاب پیش‌فرض برای داده تازه.
- `Persistent.Ef/Shared/BaseRepository` اشتراک دسترسی Aggregate Rootهاست؛ آن را محل قواعد اختصاصی موجودی، سفارش یا کیف پول نکن.
- ساختار فعلی EF: `Catalog/Books`، `Catalog/Editions`، `Catalog/Categories`، `Catalog/Reviews`، `Marketplace/Listings`، `Marketplace/Sellers`، `Sales/Orders`، `Customers/Users`، `Customers/Wallets`، `Customers/Wishlists`، `Identity/Roles`، `Geography/Cities`، `Geography/States` و `Content` است.
- برای بخش تازه، همین ساختار بخش بیزنس و Aggregate مطابق Domain را ادامه بده. از نام‌های تاریخی ProductAgg و SiteEntity استفاده نکن. نام‌های فعلی BookRepository و WalletAccountRepository با Root مربوط هماهنگ‌اند؛ Configuration و Repository هرکدام فایل مستقل داشته باشند.
- نام فایل با نوع اصلی هماهنگ باشد: `<Aggregate>Repository`، `<Aggregate>Configuration` و نام روشن adapter. تغییر مسیر فایل به معنی تغییر schema/table یا قرارداد عمومی نیست.
- یک تغییر نام یا جابه‌جایی را در تمام referenceها و DI کامل کن؛ بازآرایی سراسری نامرتبط انجام نده.

## EF Core و نگاشت مدل
- مالکیت‌ها را صریح با `WithOwner().HasForeignKey("OwnerId")` و نام واقعی FK نگاشت کن. در Entityهای فرزند، این نام باید به پراپرتی CLR موجود وصل شود و Shadow Property تازه نسازد؛ تست metadata و ذخیره/بازیابی، از جمله تخصیص شناسه Root تازه، لازم است. رشته‌ای بودن HasForeignKey به‌خودی‌خود Shadow نمی‌سازد. FKهای فنی owned Value Objectها می‌توانند فقط در mapping بمانند؛ برای حذف آن‌ها هویت مالک را وارد equality رکورد دامنه نکن. روابط عادی بین Rootها همچنان با FK صریح موجود نگاشت شوند.
- `ShopContext` نگاشت‌های `IEntityTypeConfiguration` را از assembly بارگذاری می‌کند و DomainEvents را نادیده می‌گیرد؛ نگاشت اختصاصی را در Configuration مربوط بنویس.
- tracking پیش‌فرض NoTracking است. برای مسیر نوشتن، Aggregate را با `GetTracking` یا query صریح `AsTracking` بگیر؛ خواندن ساده `GetAsync` به معنی آماده بودن برای ذخیره تغییر نیست.
- فرزندان لازم برای اجرای invariant باید بارگذاری شده باشند؛ owned mapping و navigationهای هر Aggregate را بررسی کن. lazy loading موجود فرض نشود.
- تغییر بیزنس را از متد Root انجام بده؛ public setter، reflection، تغییر مستقیم فرزند یا bulk update نباید Guardها، Version، snapshot و رویدادها را دور بزنند.
- `Update` روی graph جداشده می‌تواند ستون‌ها یا فرزندان ناخواسته را تغییر دهد؛ graph ورودی درخواست را مستقیم attach/update نکن و concurrency اصلی را حفظ کن.
- Entity trackingشده از Context دیگری را بین scopeها جابه‌جا نکن. DbContext thread-safe نیست؛ queryهای هم‌زمان با Task.WhenAll روی یک Context اجرا نکن.
- Book، BookEdition و Listing مستقل‌اند؛ FK مالکیت Aggregate ایجاد نمی‌کند. Wallet مستقل از User است. نگاشت owned فقط برای مرز مالکیت واقعی و سازگار با مدل استفاده شود.
- field access و collectionهای فقط‌خواندنی Domain را درست نگاشت کن؛ برای آسان شدن EF، encapsulation را ضعیف نکن.
- ارجاع‌های PurchasedBook به Book/BookEdition/Seller و OrderShipment به Seller دارای FK با Restrict هستند؛ وجود این FK مجوز بازسازی snapshot از کاتالوگ زنده نیست. رابطه User با Seller/WalletAccount/Wishlist یک‌به‌یک و Rootها مستقل‌اند.
- Dapper Fluent mappingهای EF را نمی‌خواند؛ queryهای آن باید schema، JOIN و alias صریح و پارامتر داشته باشند. FK/index واقعی از migration حاصل می‌شود؛ برای خواندن دپر navigation یا setter عمومی به Domain اضافه نکن.
- schema/table، کلید اصلی، تولید شناسه، FK، nullability، طول رشته، precision، index، constraint و delete behavior را صریح با مدل تطبیق بده.
- مبالغ فعلی decimal(18,2) و IRR هستند؛ float/double و تبدیل حدسی تومان/ریال وارد ذخیره‌سازی مالی نکن. سقف precision و اعشار باید با Domain و Validator سازگار باشد.
- enumهای ذخیره‌شده و semantics null، زمان UTC، collation و normalization را هنگام تغییر بررسی کن؛ جابه‌جایی عدد enum یا تغییر slug می‌تواند داده قبلی را ناسازگار کند.
- محدودیت‌های حیاتی مانند یکتایی و FK را در دیتابیس نیز اعمال کن؛ بررسی Any قبل از درج به تنهایی جلوی race را نمی‌گیرد. خطای constraint را فقط با تشخیص دقیق به خطای متناظر ترجمه کن.
- index فیلترشده برای مقادیر nullable یا سبد Pending و indexهای مرکب باید با predicate و SQL Server سازگار بمانند؛ یکتایی اضافی که چند عرضه معتبر یک فروشنده را منع کند نساز.
- حذف آبشاری را آگاهانه انتخاب کن؛ حذف کاتالوگ یا فروشنده نباید سابقه خرید، snapshot سفارش، پرداخت یا سوابق Wallet را از بین ببرد.

## تراکنش، رقابت و سازگاری مالی
- Repositoryهای scoped باید همان ShopContext scoped را دریافت کنند؛ Add و تغییر مدل، Save پنهانی انجام ندهند.
- checkout، رزرو/آزادسازی موجودی و تغییر سفارش با یک SaveChanges تراکنشی ثبت شوند؛ Context جدا یا Save میان‌راهی این تضمین را می‌شکند.
- transaction صریح فقط با نیاز مشخص اضافه شود؛ چند Save یا ترکیب Dapper/EF خودبه‌خود اتمیک نیست. برای اشتراک transaction، اتصال و DbTransaction مشترک باید عمداً هماهنگ شوند.
- Listing، Seller، Order، User، WalletAccount و Wishlist فعلاً Version به‌عنوان concurrency token دارند. رفتار جدید باید نسخه را طبق قرارداد Domain تغییر دهد؛ این token را rowversion خودکار فرض نکن.
- DbUpdateConcurrencyException موفقیت نیست. retry فقط پس از reload و بازاعتبارسنجی کل use case و اثرهای جانبی مجاز است؛ graph قدیمی را کورکورانه دوباره Save نکن.
- مرجع پرداخت، entry مالی و تغییر موجودی باید idempotent بمانند؛ callback تکراری نباید برداشت یا مصرف رزرو را دوباره اجرا کند.
- API بیرونی و فایل، عضو خودکار transaction دیتابیس نیستند. عملیات شبکه را طولانی داخل transaction نگه ندار؛ compensation یا outbox فقط با طراحی و تست صریح اضافه شود.
- اجرای ExecuteUpdate/ExecuteDelete یا SQL مستقیم برای عملیات مالی بدون حفظ همه invariantها، concurrency و هماهنگی ChangeTracker مجاز نیست.
- اجرای ناموفق، cancel و rollback را به موفقیت تبدیل نکن؛ Context با state نامطمئن را بدون تعیین تکلیف دوباره برای همان عملیات استفاده نکن.

## کارایی و SQL دستی
- فیلتر، projection، شمارش، ترتیب پایدار و pagination را تا حد ممکن در SQL انجام بده؛ پیش از فیلتر، کل جدول را ToList نکن.
- N+1، Includeهای بزرگ، حاصل‌ضرب collectionها و تعداد round-tripها را بررسی کن؛ split query و index را بر اساس نیاز سازگاری و شواهد انتخاب کن.
- query خواندنی DTO و بدون tracking باشد؛ entityهای داخلی را برای serialization عمومی بیرون نده.
- SQL و Dapper پارامتری باشند؛ نام جدول/ستون یا sort پویا فقط از allowlist معتبر ساخته شود. escape دستی جای پارامتر را نمی‌گیرد.
- اتصال ساخته‌شده با `DapperContext.CreateConnection` باید توسط مصرف‌کننده dispose شود؛ cancellation و timeout مناسب در APIهای پشتیبان منتقل شوند.
- DapperContext فقط اتصال می‌سازد؛ نام تاریخی Inventories حذف شده است. نام جدول مصرفی را با مدل فعلی تطبیق بده و جدول schema قدیمی را موجود فرض نکن.
- بهبود کارایی با تست query و در صورت نیاز plan اندازه‌گیری شود؛ mock و provider حافظه‌ای صحت SQL Server، قفل یا index را ثابت نمی‌کنند.

## Migration و ایمنی داده
- مدل، migration، Designer، ModelSnapshot و SQL مرتبط باید سازگار باشند. فایل تولیدشده را بدون فهم اثر آن دست‌کاری نکن و migration مستقرشده را بازنویسی نکن.
- تغییر schema جدید، migration جدید و بررسی داده قبلی می‌خواهد؛ rename را به drop/create مخرب تبدیل نکن.
- InitialBookstore برای دیتابیس خالی است و schema قدیمی بدون تاریخچه را رد می‌کند. آن را ابزار تبدیل خودکار Product/Inventory به Edition/Listing ندان.
- تبدیل داده قدیمی نیازمند نگاشت تأییدشده، تعیین واحد پول، snapshotهای تاریخی و تطبیق مانده‌هاست؛ داده نامعلوم را با مقدار جعلی معتبر جلوه نده.
- حذف ستون/جدول، required کردن داده، کاهش طول یا precision و ساخت index یکتا باید با بررسی داده و مسیر استقرار انجام شود؛ برای محیط دارای داده backup و آزمون روی کپی مجاز لازم است.
- ساخت migration یا SQL با اجرای آن یکی نیست. اجرای migration/SQL روی دیتابیس واقعی فقط با مجوز همان عملیات و محیط انجام شود؛ startup نباید خودسرانه migration یا seed مخرب اجرا کند.
- ابزار `tools/DatabaseScripts` خارج Solution فقط SQL تولید و snapshot را بررسی می‌کند و به دیتابیس متصل نمی‌شود؛ EF Design و ابزار سراسری نصب‌شده را مفروض ندان.

## فایل و تصویر
- قراردادهای ورودی و ذخیره در Common.Application باقی بمانند؛ IFormFile و مسیر HTTP به Infrastructure و Domain نشت نکنند.
- `LocalFileStorage` فعلاً storage areaهای allowlistشده را از DI می‌گیرد و مسیر را زیر root محدود می‌کند؛ متدهای قدیمی pathمحور را به ورودی آزاد کاربر وصل نکن.
- نام فایل قابل اعتماد نیست: traversal، مسیر absolute، separator، نام نامعتبر و symlink/reparse point بررسی شوند؛ نام تولیدشده و FileMode.CreateNew جلوی overwrite ناخواسته را بگیرند.
- محدودیت اندازه را هم بر اساس metadata و هم حین خواندن واقعی stream اعمال کن؛ طول اعلامی با طول واقعی تطبیق داده شود. به extension یا MIME تنها اعتماد نکن.
- فایل ناقص عملیات شکست‌خورده پاک شود؛ فایل قبلی یا فایل عملیات دیگر حذف نشود. پاک‌سازی را با cancellation همان درخواست از کار نینداز؛ قرارداد compensation در Application رعایت شود.
- لغو پس از EOF یا هنگام پایان نوشتن نیز باید بررسی و فایل ایجادشده پاک شود. خطای cleanup نباید خطای اصلی را پنهان کند؛ FileStorageCleanupException هر دو خطا را نگه می‌دارد.
- نام‌های مبهم با نقطه/فاصله انتهایی و نام‌های رزروشده Windows رد شوند. کنترل مسیر شامل والدهای root نیز هست؛ دسترسی نوشتن به درخت ذخیره‌سازی باید در میزبان محدود باشد، زیرا کنترل مسیر جای کنترل دسترسی سیستم‌عامل را نمی‌گیرد.
- تغییر نام مرجع فایل در دیتابیس باید با موفقیت ذخیره و سیاست حذف قبلی هماهنگ باشد؛ حذف بازگشتی directory یا حذف فایل خارج root مجاز نیست.
- stream، image، buffer و handleهای متعلق به عملیات آزاد شوند؛ مالکیت stream ورودی/خروجی API روشن باشد.
- `ImageContentValidator` و `ImageConverter` فعلاً System.Drawing و محدودیت Windows دارند؛ پشتیبانی Linux یا decode صرفاً managed را موجود فرض نکن.
- اعتبارسنجی تصویر شامل decode واقعی و محدودیت ابعاد/تعداد پیکسل باشد؛ فایل خراب، حجم نامعتبر و cancel تست شوند. decoder را بدون بررسی فرمت خروجی و امنیت جایگزین نکن.

## امنیت و adapterهای بیرونی
- `Pbkdf2PasswordHasher` پیاده‌سازی پیش‌فرض فعلی است: salt تصادفی، قالب دارای الگوریتم/iteration و مقایسه constant-time. hash تازه را با الگوریتم Legacy تولید نکن.
- پارامترهای قالب ذخیره‌شده اعتبارسنجی و محدود شوند تا ورودی خراب موجب هزینه نامحدود نشود؛ password، salt/hash و token را log نکن.
- تأیید SHA256 قدیمی برای سازگاری وجود دارد؛ rehash خودکار هنگام login هنوز پیاده نشده است. مهاجرت hash باید پس از verify موفق و با حفظ قابلیت ورود طراحی شود.
- adapter واقعی `IOrderPaymentVerifier` در ثبت‌های فعلی Infrastructure وجود ندارد؛ پیاده‌سازی تستی را به برنامه ثبت نکن.
- adapter پرداخت آینده باید پاسخ معتبر درگاه، سفارش، مبلغ، ارز IRR، مرجع و مالکیت پرداخت را بررسی کند؛ موفقیت client/callback به تنهایی کافی نیست.
- برای HTTP آینده، timeout، cancellation، اعتبارسنجی پاسخ و سیاست retry تعریف شود؛ عملیات مالی غیر idempotent را خودکار retry نکن و اسرار از پیکربندی امن محیط دریافت شوند.
- اگر logging اضافه شد، شناسه فنی امن و زمینه کافی ثبت شود؛ پیام provider، SQL با داده حساس و جزئیات داخلی مستقیم به کاربر نروند.

## DI، خطا، Clean Code و SOLID
- ثبت adapter و Repository تازه در `InfrastructureBootstrapper` بررسی شود؛ lifetime با state و thread safety سازگار باشد. Singleton نباید ShopContext یا dependency scoped را نگه دارد.
- TimeProvider.System و CheckoutPolicy فعلاً Singleton، ShopContext/Repositoryها scoped و DapperContext transient ثبت می‌شوند؛ scope مشترک تراکنش حفظ شود.
- overload چهارپارامتری Init، LocalFileStorageOptions با RootPath و نگاشت immutable StorageAreas می‌گیرد؛ میزبان از content root معتبر خود استفاده کند. overload قدیمی سه‌پارامتری برای سازگاری از current directory و مسیرهای قبلی استفاده می‌کند. هیچ مسیر arbitrary درخواست به root تبدیل نشود. میزبان Web/API فعلاً در Solution وجود ندارد.
- TimeProvider با TryAddSingleton ثبت می‌شود تا ساعت تزریق‌شده میزبان یا تست بازنویسی نشود؛ گزینه‌های فایل پیش از استفاده اعتبارسنجی و map ورودی کپی شوند.
- کلاس‌ها مسئولیت محدود داشته باشند؛ Repository محل orchestration یا سیاست بیزنس، و bootstrapper محل اجرای I/O و قواعد دامنه نباشد.
- قراردادها کوچک و متناسب با مصرف‌کننده باشند؛ abstraction و وراثت فقط برای نیاز واقعی. جانشینی Repository و adapter نباید semantics null، خطا، ذخیره و مالکیت resource را عوض کند.
- نام‌های روشن، PascalCase، I برای interface، camelCase، `_camelCase`، namespace بلوکی و تورفتگی چهار فاصله رعایت شوند؛ قالب‌بندی نامرتبط انجام نده.
- Nullable را حفظ کن؛ null واقعی و پیدا نشدن را با `!` پنهان نکن. I/O پشتیبان async باشد؛ Result، Wait، async void و Task.Run برای پوشاندن I/O همگام اضافه نکن.
- CancellationToken به APIهای پشتیبان برسد؛ IBaseRepository و متدهای async اختصاصی توکن می‌پذیرند؛ آن را تا عملیات EF منتقل کن. Domain Serviceهای فعلی هنوز بررسی sync دارند. تغییر قرارداد باید با همه مصرف‌کننده‌ها هماهنگ شود.
- خطای بیزنس با استثنای معنادار Domain بیان شود؛ برای failure فنی مستقل و قابل واکنش، استثنای سفارشی فنی در صورت نیاز تعریف کن. هر SqlException یا IOException را به خطای بیزنس یا خطای سفارشی عمومی بی‌معنا تبدیل نکن.
- catch فقط برای ترجمه دقیق، جبران یا افزودن زمینه مفید باشد؛ stack با `throw;` حفظ شود. OperationCanceledException بلعیده یا به موفقیت تبدیل نشود.

## تست، بررسی و گزارش
- تست‌های adapter فایل، تصویر، امنیت و DI تازه در `Test/Test.Infrastructure` و با xUnit و ابزارهای موجود نوشته شوند؛ پکیج تازه بدون نیاز اضافه نکن.
- تست‌های EF model و workflowهای SQL فعلاً در `Test/Test.Domain/Persistence` هستند؛ آن‌ها را موجود در Test.Infrastructure فرض نکن و انتقالشان را با تغییر مستقل هماهنگ کن.
- مجموعه تکمیلی Repository، Domain Service، constraint، رقابت و migration اکنون در `Test/Test.Infrastructure/Persistence` قرار دارد؛ تست واحد Domain Serviceها در `Test/Test.Application` است؛ ماتریس و فرمان پوشش در `docs/INFRASTRUCTURE_TESTS.md` است. تست‌های قدیمی Domain/Persistence نیز حفظ شده‌اند.
- navigation مجموعه‌ای با نام فیلد نامتعارف، مثل Specifications و RolePermissions، باید HasField و field access صریح داشته باشد؛ تست ذخیره بدون تست بازیابی، صحت mapping را ثابت نمی‌کند.
- برای mapping و migration از provider SQL Server استفاده کن؛ تست درون‌حافظه‌ای جایگزین بررسی FK، unique index، precision، transaction، concurrency و SQL واقعی نیست.
- برای رفتار داده جدید، persistence round-trip، loading فرزند، race، rollback، duplicate و idempotency را متناسب با خطر تست کن. برای فایل، traversal، overwrite، length mismatch، cancel و cleanup؛ برای hash، salt، verify و قالب خراب پوشش داده شوند.
- تست‌ها فقط از resource و پوشه موقت خودشان استفاده کنند؛ production و داده کاربر هدف تست نباشند. mock برای مرز بیرونی است و صحت خود EF، decoder یا فایل‌سیستم را ثابت نمی‌کند.
- از ریشه مخزن، متناسب با تغییر اجرا کن:
  ```powershell
  dotnet build KetabKhone.slnx --no-restore
  dotnet test Test/Test.Infrastructure/Test.Infrastructure.csproj --no-restore
  dotnet test Test/Test.Domain/Test.Domain.csproj --no-restore
  ```
- در صورت تغییر قرارداد Application یا adapter HTTP، تست‌های `Test.Application` و `Test.Presentation.Facade` نیز اجرا شوند. برای تغییر نگاشت، بررسی snapshot بدون اتصال:
  ```powershell
  dotnet run --project tools/DatabaseScripts/DatabaseScripts.csproj --no-restore -- --check
  ```
- تست‌های SQL LocalDB پیش‌فرض skip هستند؛ اجرای صریح فقط روی دیتابیس‌های موقت تولیدشده تست:
  ```powershell
  $env:KETABKHONE_TEST_LOCALDB = "1"
  dotnet test Test/Test.Domain/Test.Domain.csproj --no-restore
  ```
- نام دیتابیس تست `KetabKhone_Test_<GUID>` است؛ cleanup باید به همان نام محدود بماند. opt-in تست را به اتصال دیتابیس واقعی تبدیل نکن.
- برای restore و محدودیت شبکه از راهنمای ریشه پیروی کن. تست Windows-only را روی سیستم دیگر موفق اعلام نکن؛ skip و خطای محیط با assertion failure فرق دارند.
- در پایان diff/status را بررسی و تغییرات خود را از کار قبلی کاربر جدا کن؛ علت تغییر، فایل‌های اصلی، تغییر قرارداد/داده، فرمان‌های واقعاً اجراشده، هشدارهای Build و تعداد موفق/ناموفق/skip را گزارش بده.
- برای تغییر صرفاً مستنداتی، اجرا نشدن Build و تست را صریح بنویس. تولید migration، اجرای آن در دیتابیس موقت و اجرای آن در محیط واقعی جداگانه گزارش شوند.

## نشست Bearer و مالکیت آپلود
- portهای IAccessSessionService و IFileOwnershipStore در Common.Application و پیاده‌سازی فنی در Infrastructure است؛ اطلاعات هویت HTTP و Permission policy در میزبان می‌مانند.
- Security/Tokens پیاده‌سازی IAccessTokenService با JWT/RS256 و کلید RSA حداقل ۲۰۴۸ بیت است؛ کتابخانه JWT به Common/Application وارد نشود. Security/Sessions فقط hash JWT و refresh تصادفی را ذخیره کند؛ عمر، Version، انقضا، ابطال، چرخش اتمیک و تاریخ refresh مصرف‌شده حفظ شوند. refresh تکراری/رقابتی خانواده نشست را باطل می‌کند.
- رمز قدیمی فقط در ورود موفق به PBKDF2 ارتقا یابد؛ اعتبار نقش و User.Version در اعتبارسنجی نشست از DB بررسی شود. token خام یا رمز به log وارد نشود.
- جدول‌های security در DatabaseTables و migration جدید تعریف می‌شوند؛ تاریخچه deployed بازنویسی نشود. تست‌های انقضا، replay، رقابت، خروج، تغییر رمز، ارتقای hash و مالکیت تصویر در Test.Infrastructure/Security روی DB موقت اجرا شوند.
- مالکیت فایل به UserId و area محدود شود؛ نام فایل به تنهایی مجوز استفاده در عرضه نیست. پاک‌سازی فایل استفاده‌نشده/حساب‌های حذف‌شده بدون سیاست retention و کنترل ارجاع انجام نشود.
