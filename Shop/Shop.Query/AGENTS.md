# راهنمای Shop.Query

## محدوده و مبنای کار
- این راهنما تمام زیرشاخه‌های `Shop/Shop.Query` را پوشش می‌دهد و همراه راهنمای ریشه اجرا می‌شود؛ دستور صریح کاربر اولویت دارد.
- قبل از تغییر status و diff مرتبط را بخوان؛ کار قبلی staged، unstaged و untracked کاربر را حفظ کن. reset، clean، حذف یا بازنویسی تغییر نامرتبط انجام نده.
- قواعد بیزنس Domain مبنای معنای داده خواندنی هستند. خواندن نباید وضعیت نامعتبر را معتبر جلوه دهد یا invariant را دور بزند.
- تغییر به محدوده درخواست محدود باشد؛ پکیج و ابزار تازه فقط با نیاز واقعی اضافه شوند. اسرار، connection string واقعی و داده شخصی در کد، تست، log یا گزارش قرار نگیرند.
- ساختار فعلی را قبل از تصمیم بخوان؛ قاعده مطلوب آینده را با قابلیت پیاده‌شده اشتباه نگیر. جزئیات داده در `docs/DATABASE.md` و مدل بیزنس در `docs/DOMAIN.md` است.

## معماری و CQRS
- پروژه فعلی net10.0 است و به `Common.Query` و `Shop.Infrastructure` ارجاع دارد؛ Handlerها با EF/ShopContext یا Dapper می‌خوانند. دسترسی مستقیم Query به Context در این مخزن عمدی است.
- قراردادهای `IQuery<TResponse>`، `IQueryHandler<TRequest,TResponse>`، DTO و فیلتر پایه در Common.Query هستند. MediatR در `QueryBootstrapper` با اسکن assembly ثبت می‌شود.
- Query فقط داده بخواند و DTO برگرداند؛ SaveChanges، Repository.Save، تغییر Entity، رزرو موجودی، تأیید پرداخت، برداشت Wallet، انتشار event، ارسال پیام و ایجاد/حذف فایل در مسیر Query ممنوع است.
- درخواست دارای اثر بیزنس، Command در Application است؛ آن را با نام Query یا SELECT پوشش نده. HTTP GET نیز نباید اثر بیزنس پنهان داشته باشد.
- Query به Handlerهای Command، `Shop.Application` یا Presentation وابسته نشود. Domain و Common.Query نباید به Shop.Query یا provider دیتابیس وابسته شوند.
- EF و Dapper جزئیات خواندن این سمت‌اند؛ قرارداد عمومی Query، DTO، Domain و Common.Query به DbContext، DbSet، اتصال، transaction یا نوع provider وابسته نشوند.
- برای DTOخوانی، Repository عمومی Domain تحمیل نکن؛ Repository برای مرز نوشتن Aggregate است. IQueryable و اتصال باز از Handler به مصرف‌کننده برنگردند.
- CQRS دو دیتابیس، event sourcing، cache یا broker را الزامی نمی‌کند. read replica، outbox، refresh خودکار و pipeline اعتبارسنجی Query فعلاً موجود فرض نشوند.
- نتیجه خواندن مجوز یا تضمین خرید نیست؛ Application در زمان نوشتن قیمت، موجودی، مالکیت و وضعیت فروشنده را دوباره بررسی می‌کند.

## پوشه‌بندی، فایل و نام
- ساختار فعلی با حوزه‌های Domain هماهنگ است: Catalog/Authors|Books|Categories|Editions|Reviews، Content/Banners|Sliders، Customers/Users|Wallets|Wishlists، Geography/Cities|States، Identity/Roles، Marketplace/Listings|Sellers و Sales/Orders. راهنمای مسیرها و تغییر نام‌ها در docs/QUERY.md است.
- نام تاریخی ProductOrderItem، InventoryId، ShipingType و مسیرهای قدیمی را بدون بررسی مصرف‌کننده، serialization و تست تغییر نده. تغییر نام DTO می‌تواند قرارداد بیرونی را بشکند.
- برای بخش جدید یا بازآرایی مجاز، ساختار بخش بیزنس Domain را ادامه بده: `Catalog/Books`، `Catalog/Categories`، `Catalog/Reviews`، `Marketplace/Listings`، `Marketplace/Sellers`، `Sales/Orders` و `Customers/Users|Wallets|Wishlists` به تناسب نیاز؛ namespace نیز با همین مسیر هماهنگ باشد.
- الگوی تأییدشده برای بخش‌های جدید و بازآرایی‌های درخواستی، ساختار فعلی `Catalog/Authors` است: `Index` برای فهرست، `Show` برای جزئیات و `<RelatedResource>/Index` برای فهرست مرتبط؛ مانند `Authors/Books/Index`. عملیات مستقل مثل Search نیز پوشه همان عملیات را داشته باشد. نام پوشه عملیات نباید باعث تغییر نام روشن Query مانند GetAuthorByIdQuery شود.
- هر Query و Handler در فایل مستقل هم‌نام نوع، داخل پوشه عملیات باشند؛ Handler پسوند QueryHandler داشته باشد و namespace با مسیر هماهنگ باشد. DTO اختصاصی در `DTOs` همان عملیات قرار گیرد؛ نمونه‌ها `Index/DTOs/AuthorSummaryDto.cs` و `Show/DTOs/AuthorDetailsDto.cs` هستند. از ایجاد DTO تکراری برای قرارداد مشترک واقعی مثل BookSummaryDto پرهیز کن.
- Query و DTO ساده ترجیحاً record با constructor باشند؛ برای DTO خروجی صرفاً برای خاموش کردن Nullable مقدار خالی جعلی یا setter غیرضروری اضافه نکن. جزئیات پیدا‌نشدنی در Query و Handler به‌صورت nullable و فهرست صفحه‌بندی‌شده با PagedResult<TDto> مدل شوند؛ ارث‌بری از BaseDto اجباری نیست.
- Handler فقط یک خواندن مشخص را هماهنگ کند: اعتبارسنجی ورودی، بررسی لغو، ساخت query/projection و دریافت DTO. وابستگی‌ها با constructor و فیلد خصوصی readonly تزریق شوند؛ namespace بلوکی، چهار فاصله و نام‌گذاری روشن حفظ شوند.
- EF و Dapper هر دو مطابق الگوی Authors در Shop.Query مجازند؛ انتخاب یکی برای تمام عملیات اجباری نیست. در EF فقط ستون‌های لازم با projection قابل ترجمه خوانده شوند؛ mapper معمولی دارای I/O داخل Select قرار نگیرد. Mapper فقط برای تبدیل خالص یا expression قابل ترجمه و اشتراک واقعی ایجاد شود.
- در Dapper، SQL با raw string خوانا، نام جدول با DatabaseTables.<Table>.QualifiedName، مقادیر ورودی پارامتری و اجرا با CommandDefinition دارای همان CancellationToken باشد. اتصال آزاد شود و برای نتیجه صفر یا یک از QuerySingleOrDefaultAsync استفاده شود؛ SQL و Dapper به Common.Query یا DTO وارد نشوند.
- صفحه‌بندی با ReadPaging یا ابزار موجود، ترتیب پایدار و کلید رفع تساوی داشته باشد؛ شمارش قبل از paging روی همان فیلتر انجام شود. قابلیت قدیمی را بدون درخواست فقط برای یکسان‌سازی ساختار جابه‌جا نکن؛ در جابه‌جایی مجاز، usingها، تست‌ها و تمام مصرف‌کننده‌ها هم اصلاح شوند.
- الگوی نام: `SearchBooksQuery`، `SearchBooksQueryHandler` و `BookOfferDto`؛ نتیجه عمومی صفحه‌بندی PagedResult<TDto> است و نوع اختصاصی فقط در صورت داشتن داده اضافه مستقل تعریف شود. نام مبهم مثل Helper، Manager یا متغیر کپی‌شده از feature دیگر استفاده نکن.
- ساختار فعلی Authors و Books مرجع پیاده‌سازی Query در کل پروژه است: Index، Show، فهرست وابسته مانند Authors/Books/Index و جست‌وجوی وابسته به فهرست مانند Books/Index/Search؛ Query و Handler فایل جدا و DTO در DTOs عملیات داشته باشند. برای همسان‌سازی، namespace مصرف‌کننده‌ها و تست‌ها هم اصلاح شوند و بخش نامرتبط بدون درخواست جابه‌جا نشود.
- قبل از ادعای بهبود performance، تعداد فرمان SQL یا رفتار قابل اندازه‌گیری تست شود. در ReadPaging پس از count، اگر offset خارج نتایج است، Items خالی با همان count برگردد و SQL صفحه اجرا نشود؛ همه مسیرها همان helper را استفاده کنند و لغو درخواست حفظ شود.
- برای شمارش ارتباط‌ها فقط جدول و ستون‌های لازم خوانده شوند؛ GROUP BY روی متن بلند یا DISTINCT بدون نیاز اضافه نشود. نتیجه جست‌وجوی چندنویسنده‌ای نباید عرضه را تکرار کند؛ از EXISTS/Any متناسب با SQL استفاده کن. افزایش index یا تغییر isolation بدون نیاز و شواهد انجام نشود.
- Dapper چند SELECT را با QueryMultipleAsync و خواندن مجموعه‌ها به ترتیب نگاشت کند؛ رابطه‌ها و DTO تو‌در‌تو خودکار پر نمی‌شوند. مجموع نتیجه‌ها بدون حاصل‌ضرب collectionها خوانده شود، نام‌های رزروشده escape شوند و منابع آزاد شوند. یک batch چند SELECT به‌تنهایی تضمین snapshot تراکنشی نیست؛ در نیاز سازگاری هم‌زمان سیاست مشخص و تست جدا لازم است.
- DTO مشترک واقعی بین Index و Show در Shared/DTOs همان حوزه، helper خواندن در Shared و mapper مشترک در Shared/Mappers بماند. DTO اختصاصی در DTOs همان عملیات باشد؛ DTO فروشگاه به Common.Query منتقل نشود. Shared محل انباشت نامرتبط نیست.
- برای عملیات تازه، پوشه خالی نساز؛ هر فایل یک نوع اصلی مستقل داشته باشد. نام‌های مصوب Query از الگوی GetCategoriesQuery، GetCategoryByIdQuery، GetChildCategoriesQuery، GetCommentsQuery، GetCommentByIdQuery و GetOrdersQuery پیروی می‌کنند.

## قرارداد DTO، null و خطا
- Entity یا graph دامنه خروجی عمومی نباشد؛ فقط ستون‌های لازم را به DTO تصویر کن. نوعی با setter عمومی در DTO مجوز mutation Domain ایجاد نمی‌کند.
- DTO تازه برای snapshot و Value Object، قرارداد خواندنی مستقل و مقادیر کپی‌شده داشته باشد. DTOهای قدیمی که مستقیماً Value Object دامنه دارند نیازمند بررسی سازگاری‌اند؛ آن‌ها را الگوی مطلوب جدید ندان.
- نتیجه لیست خالی، مجموعه خالی و شمارش صفر باشد؛ با null یا ردیف null در Data جایگزین نشود. نبود جزئیات با nullable صریح یا قرارداد مشخص پیدا‌نشدن بیان شود.
- نبود داده با خطای دیتابیس، نبود مجوز یا ورودی نامعتبر یکی نیست. خطای SQL را به لیست خالی یا پاسخ موفق تبدیل نکن و mapper خالی را پیاده‌سازی کامل حساب نکن.
- Nullable فعال بماند؛ `!`، مقدار جعلی یا default نامعتبر برای پنهان کردن نقص قرارداد استفاده نکن. قرارداد nullable را در Query، Handler و Mapper هماهنگ کن.
- HTTP status، Controller و HttpContext در Query قرار نگیرند؛ Presentation نتیجه را به پاسخ HTTP تبدیل می‌کند.
- خطای مستقل و قابل تشخیص در صورت نیاز استثنای سفارشی متناسب داشته باشد؛ برای هر نتیجه خالی یا هر SqlException کلاس بی‌معنا نساز. نوع خطا مبنای واکنش باشد، نه متن ترجمه‌شده پیام.
- فقط برای ترجمه دقیق یا آزادسازی منابع catch کن؛ stack حفظ شود و OperationCanceledException بلعیده نشود. جزئیات SQL، رمز، نشانی و اطلاعات پرداخت به خطای عمومی نشت نکنند.

## امنیت، مالکیت و ورودی
- شناسه User/Seller در Query شخصی باید از هویت تأییدشده میزبان بیاید؛ صرف دریافت UserId از client یا query string مجوز دیدن داده نیست.
- فیلتر مالکیت در خود query SQL اعمال شود، نه پس از بارگذاری همه داده‌ها. Query مدیریتی با فیلتر اختیاری UserId به endpoint عمومی بدون مجوز تبدیل نشود.
- تفکیک داده عمومی و مدیریتی صریح باشد: نظر Pending/ردشده، فروشنده تأییدنشده، حساب مالی، نشانی، تلفن و جزئیات سفارش فقط طبق مجوز مربوط خوانده شوند.
- شناسه مثبت، enum معتبر، طول متن، ISBN، مبلغ فیلتر و محدوده تاریخ قبل از اجرای query بررسی شوند. خطای فیلتر را با تفسیر حدسی یا حذف بی‌صدای شرط پنهان نکن.
- اعتبارسنجی ورودی Query با invariant Domain تفاوت دارد. اگر اعتبارسنجی مشترک یا pipeline اضافه شد، ثبت DI و اجرای واقعی آن تست شود؛ وجود FluentValidation در Application به معنی اجرای آن روی Queryها نیست.
- اندازه صفحه و طول ورودی جست‌وجو محدود باشند؛ sort و نام ستون/جدول پویا از allowlist بیایند. پارامتر کردن مقدار، نام ستون پویا را ایمن نمی‌کند.
- داده مالی و اطلاعات احراز هویت مانند password/hash و token وارد DTO یا log خواندن نشوند؛ برای DTOهای خصوصی حداقل داده لازم انتخاب شود.

## معنای بیزنس خواندن
- Book اثر کتاب، BookEdition انتشار و Listing عرضه فروشنده است. نتیجه فعلی SearchBooks در سطح عرضه است؛ چند Listing یک کتاب ممکن است معتبر باشد. TotalCount را بدون تغییر قرارداد به تعداد Book یکتا تبدیل نکن.
- نمایش عرضه قابل خرید با فعال بودن Listing، وضعیت Accepted فروشنده و موجودی قابل استفاده هماهنگ باشد. موجودی قابل استفاده با رزروهای منقضی‌نشده محاسبه می‌شود؛ رزرو دقیقاً در مرز ExpiresAt طبق قاعده Domain تست شود.
- TimeProvider تزریق شود و زمان UTC مؤثر یک بار در ابتدای عملیات گرفته شود؛ count و صفحه بر اساس دو زمان متفاوت محاسبه نشوند.
- قیمت پس از تخفیف باید با decimal، واحد IRR و گردکردن دو رقم Domain سازگار باشد. تفاوت Math.Round در CLR و ROUND در SQL Server را با اجرای واقعی و مرز نیم‌واحد تست کن؛ float/double جایگزین نشوند.
- ISBN با قاعده موجود نرمال شود؛ ISBN ناموجود، ورودی نامعتبر و نسخه دیگر یک کتاب با هم فرق دارند. جست‌وجوی نویسنده نباید با JOIN باعث تکرار عرضه یا count اشتباه شود.
- تطبیق Wishlist باید UserId، BookId، Edition اختیاری، سقف قیمت و وضعیت قابل قبول کتاب را رعایت کند؛ شرط‌ها برای کاربر دیگر یا عرضه نامعتبر دور زده نشوند.
- سفارش از snapshot تاریخی خوانده شود؛ عنوان، قیمت، وضعیت کتاب، ناشر و نشانی خرید از کاتالوگ یا پروفایل فعلی بازسازی نشوند. اطلاعات زنده کمکی در DTO نام روشن و معنای جدا داشته باشد.
- Query مانده Wallet را تغییر ندهد و شارژ تأییدنشده را اعتبار خرج‌کردنی حساب نکند. Query منقضی شدن رزرو را می‌خواند؛ پاک‌سازی آن Command مجاز جداگانه می‌خواهد.

## EF، SQL و Dapper
- خواندن بدون tracking باشد؛ ShopContext فعلاً پیش‌فرض NoTracking دارد. AsTracking، attach یا تغییر state به بهانه mapping در Query اضافه نکن.
- projection به DTO تا جای ممکن در SQL انجام شود. Mapper مورد استفاده پس از materialize نباید Context یا I/O داشته باشد؛ متد سفارشی داخل Select نیز بدون اثبات ترجمه SQL ایمن فرض نشود.
- N+1، Include غیرضروری، graph بزرگ owned و client evaluation بررسی شوند. قبل از Where/Count/Skip/Take داده را ToList یا AsEnumerable نکن.
- query لازم برای هر پاسخ، تعداد round-trip و حجم ستون‌ها روشن باشد؛ SELECT *، چند query برای هر ردیف یا بارگذاری کامل جدول راه‌حل پیش‌فرض نیست.
- CancellationToken به CountAsync، ToListAsync، FirstOrDefaultAsync و API پشتیبان برسد. I/O async باشد؛ Result، Wait، async void و Task.Run برای پوشاندن I/O همگام اضافه نشوند.
- DbContext thread-safe نیست؛ count و items را با Task.WhenAll روی همان Context اجرا نکن. scope مستقل هم بدون نیاز سازگاری و هزینه مشخص ایجاد نکن.
- Dapper در صورت نیاز از اتصال Infrastructure استفاده کند؛ caller اتصال و reader متعلق به خود را dispose کند. زمان‌انتظار، token و transaction لازم با CommandDefinition منتقل شوند.
- Dapper Fluent mappingهای EF، owned navigation و tracking را اجرا نمی‌کند؛ JOIN، schema و alias DTO باید صریح و با migration فعلی هماهنگ باشند. ستون‌های تاریخی سفارش پیشوند `Book_` دارند.
- SQL دستی پارامتری باشد؛ interpolation مقدار ورودی، string concatenation و escape دستی جای parameter نیستند. schema قدیمی Inventories را موجود فرض نکن.
- SQL خواندن شامل INSERT/UPDATE/DELETE، MERGE، اجرای procedure دارای اثر، migration، seed یا انتشار پیام نباشد. استفاده از Dapper مجوز دور زدن قواعد نوشتن نیست.
- اگر EF و Dapper برای یک پاسخ با هم استفاده شدند، سازگاری و تعداد اتصال روشن شود؛ اتصال ساخته‌شده از DapperContext خودبه‌خود transaction Context را به اشتراک نمی‌گذارد.
- migration، index، constraint و تغییر schema در Infrastructure تعریف شوند. برای بهبود query ابتدا SQL واقعی و در صورت نیاز plan بررسی شود؛ index تازه با الگوی فیلتر/ترتیب و هزینه نوشتن توجیه شود.
- NOLOCK و dirty read راه‌حل پیش‌فرض سرعت نیستند. بین count و items ممکن است داده تغییر کند؛ اگر سازگاری دقیق لازم است، سیاست snapshot/transaction خواندن با Infrastructure طراحی و تست شود.

## فیلتر، شمارش و صفحه‌بندی
- Page/PageId حداقل یک و Take مثبت و محدود باشد؛ جست‌وجو و Wishlist فعلی حداکثر ۱۰۰ دارند. سقف feature جدید باید صریح و متناسب با پاسخ باشد، نه نامحدود.
- ضرب skip با checked یا روش امن محاسبه شود؛ overflow، صفحه بسیار بزرگ و take صفر/منفی نباید به SQL نامعتبر یا خواندن نامحدود برسند.
- شمارش روی همان داده فیلترشده و مالکیت اعمال‌شده، پیش از صفحه‌بندی انجام شود؛ duplicate ناشی از JOIN باید با معنای DTO حل شود، نه Distinct تصادفی پس از paging.
- ترتیب قبل از Skip/Take قطعی باشد و tie-breaker یکتا داشته باشد؛ مثل Price سپس ListingId. ترتیب پیش‌فرض دیتابیس تضمین نیست.
- قرارداد شمارش فعلی دو شکل دارد: TotalCount/Items در جست‌وجو و Wishlist، و PagedFilterResult در بخش‌های قدیمی. تغییر و یکسان‌سازی آن‌ها نیازمند بررسی مصرف‌کننده و تست است.
- SetPagination در Common.Query فقط metadata را از تعداد از قبل محاسبه‌شده می‌سازد؛ CountAsync و اجرای query در Shop.Query بمانند. offset با PageRequest.CalculateOffset محاسبه می‌شود.
- صفحه اول/آخر، نتیجه صفر، صفحه خارج محدوده، count کل و نبود تکرار بین صفحه‌ها تست شوند؛ سیاست clamp یا رد کردن صفحه نامعتبر باید صریح باشد.
- بازه تاریخ و منطقه زمانی روشن باشند؛ برای روز پایانی از بازه نیمه‌باز مناسب استفاده کن و تا حد ممکن از تابع روی ستون indexشده مثل CreatedAt.Date در predicate پرهیز کن.

## Clean Code و SOLID
- Handler یک use case خواندن روشن را هماهنگ کند؛ Mapper تبدیل خالص، DTO قرارداد خروجی و Filter قرارداد ورودی باشد. سرویس عمومی چندمسئولیتی نساز.
- تکرار فقط وقتی استخراج شود که معنای فیلتر و مجوز واقعاً مشترک است؛ abstraction عمومی که خوانایی SQL یا مرز امنیت را مخفی می‌کند اضافه نکن.
- interface، generic و inheritance برای نیاز واقعی باشند. قرارداد کوچک، dependency روشن و رفتار قابل جانشینی مهم‌تر از تعداد کلاس‌هاست؛ Encapsulation جای همه اصول SOLID نیست.
- PascalCase، I برای interface، camelCase و `_camelCase`، namespace بلوکی و چهار فاصله رعایت شوند؛ سبک فایل مجاور و تغییر محدود حفظ شوند.
- نام عمومی و enum ذخیره‌شده بدون بررسی قرارداد تغییر نکنند؛ هشدار Nullable با مدل صحیح رفع شود، نه suppression عمومی. هشدارهای موجود به معنی رعایت کامل قواعد فعلی نیستند.

## تست اجباری هر بخش
- هر Query/Handler تازه یا تغییرکرده، هر Mapper، Filter، محاسبه قیمت/موجودی و قرارداد صفحه‌بندی باید تست رفتار مرتبط در `Test/Test.Query` داشته باشد. feature بدون تست تکمیل‌شده محسوب نمی‌شود.
- Test.Query دارای تست‌های Common، امنیت/dispatch، نگاشت و SQL است و به Shop.Query و برای fixtureهای یکپارچه به Application ارجاع دارد؛ اجرای بدون تست پوشش محسوب نمی‌شود.
- چند تست یکپارچه Query فعلاً در `Test.Domain/Persistence/SqlServerWorkflowTests.cs` هستند؛ آن‌ها را حفظ کن و پوشش کامل تمام Queryها یا تست موجود در Test.Query فرض نکن.
- پوشه تست با feature هماهنگ باشد؛ مانند `Catalog/Books/SearchBooksQueryTests` و `Customers/Wishlists/GetWishlistMatchesQueryTests`. تست قراردادهای Common.Query در `Test.Query/Common` قرار گیرد.
- تست واحد برای mapping خالص، null، فیلتر و محاسبات مناسب است. برای SQL، ترجمه EF، JOIN، collation، rounding، aggregate و pagination از SQL Server واقعی موقت استفاده کن؛ mock DbSet، LINQ-to-Objects و EF InMemory این موارد را اثبات نمی‌کنند.
- حداقل هر Handler: مسیر موفق، پیدا نشدن/لیست خالی، ورودی نامعتبر، مرزهای فیلتر، cancellation و خطای dependency به تناسب رفتار؛ Mapper: تمام فیلدهای مؤثر، null اختیاری و snapshot؛ DI: resolve و dispatch واقعی از MediatR بررسی شود.
- هر مسیر شخصی: عدم نشت داده کاربر دیگر و اعمال مالکیت قبل از count/paging؛ هر مسیر عمومی: رد داده مخفی/تأییدنشده طبق سیاست دسترسی تست شود. نبود میزبان auth مجوز فرض امنیت endpoint نیست.
- لیست‌ها با چند ردیف، کلید مرتب‌سازی برابر، چند صفحه و ترکیب چند فیلتر تست شوند؛ صرف تست یک ردیف، ترتیب پایدار و count صحیح را ثابت نمی‌کند.
- جست‌وجو و Wishlist: چند Edition/Listing، نویسندگان متعدد، ISBN نرمال‌شده، فروشنده ردشده، عرضه غیرفعال، موجودی صفر، رزرو فعال/منقضی و مرز گردکردن/سقف قیمت بررسی شوند.
- سفارش: پروفایل ناقص، نشانی/ارسال اختیاری، مجموع مبلغ و تعداد و ثابت ماندن snapshot پس از تغییر کاتالوگ تست شوند.
- Dapper: alias و نوع DTO، null، JOIN و پارامتر ورودی شبیه SQL injection با اجرای واقعی بررسی شوند؛ تست فقط متن SQL کافی نیست.
- نبود write در Query با بررسی state و در تست حساس با interceptor/مشاهده فرمان‌های دیتابیس یا مقایسه داده قبل/بعد اثبات شود؛ برای تست نامرتبط زیرساخت پیچیده نساز.
- تست فقط resource موقت خودش را بسازد؛ هیچ اتصال به production یا حذف داده کاربر مجاز نیست. تست LocalDB opt-in باشد، نام `KetabKhone_Test_<GUID>` داشته باشد و cleanup فقط همان نام را قبول کند؛ الگوی Infrastructure قابل استفاده با حفظ استقلال پروژه‌های تست است.
- از پروژه تست دیگر به‌عنوان کتابخانه fixture ارجاع نده؛ fixture مشترک فقط با نیاز واقعی در ساختار تست مستقل طراحی شود. package mock تازه بدون نیاز نصب نکن.
- تست Windows-only/SQL اختیاری باید صریح skip شود؛ skip، بدون تست، خطای محیط و assertion failure جدا گزارش شوند. درصد پوشش یا تعداد case تضمین نبود باگ نیست.

## اجرا و گزارش
از ریشه مخزن، متناسب با تغییر کد اجرا کن:
```powershell
dotnet build KetabKhone.slnx --no-restore
dotnet test Test/Test.Query/Test.Query.csproj --no-restore
```
- برای تغییر مشترک Common.Query، تمام مصرف‌کننده‌ها Build و تست شوند. تغییر SQL/schema نیازمند تست‌های مرتبط Infrastructure و رگرسیون workflow موجود است:
  ```powershell
  dotnet test Test/Test.Infrastructure/Test.Infrastructure.csproj --no-restore
  $env:KETABKHONE_TEST_LOCALDB = "1"
  dotnet test Test/Test.Query/Test.Query.csproj --no-restore
  dotnet test Test/Test.Domain/Test.Domain.csproj --no-restore
  ```
- اجرای بدون متغیر opt-in، تست‌های SQL را اجراشده ثابت نمی‌کند. برای restore و محدودیت شبکه راهنمای ریشه رعایت شود؛ migration واقعی عملیات جدا با مجوز همان محیط است.
- در پایان diff/status و تغییرات قبلی کاربر بررسی شوند. علت تغییر، فایل‌های اصلی، تغییر قرارداد DTO/فیلتر/داده، فرمان‌های واقعی، هشدار Build و تعداد موفق/ناموفق/skip گزارش شوند.
- اجرای انجام‌نشده موفق اعلام نشود؛ برای تغییر صرفاً راهنما، اجرا نشدن Build و تست صریح نوشته شود. اگر بخشی تست ندارد، آن را پوشش‌داده‌شده معرفی نکن.
