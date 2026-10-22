# مدل کسب‌وکار فروشگاه کتاب

## قواعد تکمیلی اعتبارسنجی و قراردادها

- ویرایش هم‌زمان عنوان و مجوزهای نقش با `Role.Edit(title, permissions, service)` انجام شود؛ همه ورودی‌ها پیش از تغییر بررسی می‌شوند تا رد مجوز تکراری یا عنوان نامعتبر، نقش را نیمه‌ویرایش‌شده باقی نگذارد. مجوزهای ورودی کپی می‌شوند و مالک آن‌ها Root نقش است.

- مجموع تعداد اقلام سفارش حداکثر `int.MaxValue` است؛ افزودن یا تغییر تعداد بیش از این حد پیش از mutation رد می‌شود.
- SEO خالی مجاز است؛ مقدار null یا طول بیش از ظرفیت ذخیره‌سازی رد می‌شود. MetaTitle، MetaDescription و MetaKeyWords حداکثر ۵۰۰، Canonical کتاب ۲۰۰۰، Canonical دسته‌بندی ۵۰۰ و Schema حداکثر ۲۰۰۰۰ کاراکتر هستند؛ هیچ برش خودکاری انجام نمی‌شود.
- خطاهای کمبود موجودی، رزرو موجود/منقضی/ناموجود، کمبود اعتبار، تعارض مرجع کیف پول و خطاهای اصلی وضعیت/پرداخت سفارش، نوع اختصاصی در Exceptions همان بخش دارند. این نوع‌ها از InvalidDomainException و در نهایت BaseDomainException ارث می‌برند؛ مصرف‌کننده به‌جای متن پیام، نوع خطا را بررسی کند.
- ورودی owned یا collection تهی از نوع null و عضو null پیش از تغییر وضعیت رد می‌شود؛ collection خالی همچنان تابع قانون همان رفتار است.
- `Seller.EnsureCanSell` فقط بررسی می‌کند؛ `ParticipateInSale` علاوه بر بررسی، Version را برای کنترل رقابت تغییر می‌دهد. مسیر ایجاد عرضه و Checkout باید از دومی استفاده کنند.
- `Book.Images` و `Book.Specifications` نام‌های اصلی و مستقیماً mapped هستند؛ فیلدهای داخلی آن‌ها `_images` و `_specifications` است و alias قدیمی ندارند. نام‌های تاریخی Childes و ShipingType برای Category و ShippingMethod همچنان حفظ شده‌اند؛ aliasهای Children و ShippingType نگاشت جدا ندارند.

این پیاده‌سازی برای یک فروشگاه یکپارچه چندفروشنده‌ای با کتاب نو و دست‌دوم است. تقسیم پوشه‌ها مرز مسئولیت‌ها را روشن می‌کند؛ نیازمند استقرار جداگانه نیست.

## کاتالوگ و عرضه

| مفهوم | مسئولیت |
|---|---|
| Book | اثر کتاب: عنوان، ارتباط با نویسندگان، موضوع، معرفی، تصویر و SEO |
| Author | هویت مستقل نویسنده: نام، slug یکتا، بیوگرافی اختیاری و Version |
| BookEdition | انتشار مشخص یک اثر: مترجم، ناشر، زبان، سال درج‌شده انتشار، نوبت و مشخصات چاپ، شابک و قالب |
| Seller | هویت و وضعیت تأیید فروشنده |
| Listing | عرضه یک Edition توسط فروشنده، قیمت، تخفیف، وضعیت فیزیکی، عکس واقعی و موجودی |

- قیمت و موجودی به Book یا Edition تعلق ندارند؛ چند فروشنده یا حتی یک فروشنده می‌توانند چند Listing برای یک Edition داشته باشند.
- هر Listing شامل نسخه‌هایی با وضعیت و توضیح یکسان است؛ برای نسخه‌های متفاوت، Listing جدا بسازید.
- BookCondition به ترتیب New، LikeNew، VeryGood، Good و Acceptable است. دست‌دوم بودن نیازمند تصویر واقعی است.
- قیمت پایه مثبت است؛ تخفیف ۰ تا ۹۹ درصد و قیمت نهایی گرد‌شده نیز مثبت است. فروش رایگان در مسیر فعلی Listing مدل نشده است.
- شابک ۱۰ و ۱۳ رقمی با checksum بررسی و به شکل ۱۳ رقمی یکسان تبدیل می‌شود تا شکل‌های متفاوت یک شابک دو بار ثبت نشوند. برای کتاب قدیمی بدون شابک null مجاز است.
- Author مستقل است و نام یکسان مجاز دارد. Book.Authors شامل Entityهای ارتباطی BookAuthor با AuthorId است؛ رابطه چندبه‌چند از طریق catalog.BookAuthors با کلید (BookId, AuthorId) برقرار است. تغییر پروفایل نویسنده از مسیر Author انجام می‌شود؛ نام در کتاب کپی نمی‌شود. ایجاد Edition همچنان نیازمند انتخاب حداقل یک نویسنده است.
- سه شناسه دسته‌بندی موجود حفظ شده‌اند و باید مسیر معتبر دسته/زیرگروه/زیرگروه دوم باشند. Category والد قابل تغییر ندارد و فقط فرزند تازه ایجاد می‌کند.
- BookSpecification برای مشخصات تکمیلی است؛ شابک، ناشر و مترجم در آن پنهان نمی‌شوند.
- نام تاریخی Commandهای Products و Inventory در Application فعلاً برای کاهش تغییر مصرف‌کننده‌ها حفظ شده، ولی مدل Domain به Book و Listing تبدیل شده است. فیلد InventoryId این Commandها شناسه Listing است.

## سفارش، موجودی و پرداخت

1. Order با Pending یک سبد باز است. افزودن و تغییر آیتم فقط در این وضعیت مجاز است.
2. Application از کاتالوگ و Listing معتبر، PurchasedBook می‌سازد. قیمت، کتاب، Edition، ناشر، مترجم، فروشنده، وضعیت و تصویر در سفارش snapshot می‌شوند.
3. Checkout دوباره قیمت، سلامت، فعال بودن عرضه، تأیید فروشنده و موجودی را بررسی می‌کند. تغییر قیمت/شرایط باعث رد Checkout می‌شود تا کاربر آیتم را به‌روز کند.
4. هزینه ارسال به‌ازای هر فروشنده از CheckoutPolicy گرفته می‌شود؛ مشتری نرخ را تعیین نمی‌کند. برای هر فروشنده یک OrderShipment ساخته می‌شود.
5. سفارش به AwaitingPayment می‌رود و Listingهای آن تا زمان مشخص رزرو می‌شوند. مدت رزرو و نرخ ارسال باید در میزبان پیکربندی شوند.
6. یک SaveChanges، سفارش، رزروها و تغییر Version فروشنده را در یک تراکنش SQL ثبت می‌کند. Version عرضه جلوی رزرو هم‌زمان آخرین نسخه را می‌گیرد.
7. پس از بررسی واقعی درگاه توسط IOrderPaymentVerifier، مرجع، سفارش، مبلغ و ارز تطبیق داده می‌شوند. موجودی رزروشده مصرف و سفارش پرداخت‌شده می‌شود.
8. تکرار همان تأیید پرداخت موجودی را دوباره کم نمی‌کند. مرجع پرداخت در دیتابیس نیز یکتا است.
9. ارسال و تحویل هر فروشنده مستقل است. وقتی همه مرسوله‌ها تحویل شوند، سفارش Delivered است.
10. لغو سبد یا سفارش پرداخت‌نشده رزروها را آزاد می‌کند. رزرو منقضی در محاسبه موجودی آزاد است؛ ExpireOrderReservationCommand برای بستن سفارش‌های منقضی آماده است و باید توسط فرایند مورداعتماد میزبان فراخوانی شود.

مقادیر عددی قدیمی OrderStatus حفظ شده‌اند: Pending=0، Finally=1، Shipping=2 و Rejected=3. Finally در مدل فعلی یعنی پرداخت تأییدشده و Rejected وضعیت لغوشده است. AwaitingPayment=4 و Delivered=5 اضافه شده‌اند. PaymentStatus و ShipmentStatus معناهای جدا دارند.

خطای رقابت دیتابیس به معنی موفقیت خرید نیست. درخواست باید پس از بارگذاری مجدد بررسی شود؛ retry کورکورانه نباید باعث برداشت یا کاهش دوباره موجودی شود.

## مرزهای Aggregate

- OrderItem، OrderShipment و snapshot نشانی از مسیر Order تغییر می‌کنند. متد تغییر آیتم، قیمت و مرسوله عمومی نیست.
- Listing مستقل از Seller است و StockReservationهای همان عرضه را مدیریت می‌کند.
- User فقط پروفایل، نشانی‌های ذخیره‌شده و نقش‌ها را مدیریت می‌کند؛ به‌روزرسانی دفتر مالی، پروفایل را تغییر نمی‌دهد.
- WalletAccount و Wishlist به‌ازای کاربر Rootهای مستقل‌اند.
- مجموعه‌ها wrapper فقط‌خواندنی دارند و ورودی‌های owned کپی می‌شوند؛ تغییر لیست فراخواننده یا نگهداری مرجع یک فرزند در دو Root، وضعیت Aggregate را عوض نمی‌کند.
- Common.Domain شامل پایه‌ها و قراردادهای کوچک و بدون پکیج است. SeoData و Guardهای اختصاصی فروشگاه در Shop.Domain قرار دارند.
- DomainEvent فعلاً dispatch خودکار ندارد. رویداد توزیع‌شده، outbox و event sourcing پیاده نشده‌اند.

## پول، حساب و پروفایل

- تمام مبالغ جدید IRR، از نوع decimal و سازگار با decimal(18,2) هستند؛ عدد بیش از precision مجاز رد می‌شود.
- برای نمایش تومان، تبدیل و برچسب واحد در مرز نمایش لازم است. هنگام ورود داده قدیمی، واحد قیمت را ابتدا بررسی کنید؛ هیچ تبدیل فرضی خودکاری انجام نمی‌شود.
- حداقل شارژ قبلی هزار تومان حفظ شده و در قرارداد ریالی برابر 10000 است.
- درخواست شارژ فقط تراکنش تأییدنشده می‌سازد. IsFinally ارسالی مشتری نمی‌تواند مانده حساب را زیاد کند.
- تأیید سپرده با مرجع مشخص idempotent است. برداشت باید مرجع مستقل داشته باشد؛ مانده منفی و استفاده مجدد ناسازگار از مرجع رد می‌شوند.
- ثبت‌نام با ایمیل، پروفایل ناقص مجاز دارد؛ نام، نام خانوادگی و موبایل تا تکمیل پروفایل nullable هستند.
- کد ملی و نشانی در Domain بررسی می‌شوند. آدرس سفارش immutable و مستقل از آدرس ذخیره‌شده کاربر است.
- Application از IPasswordHasher استفاده می‌کند؛ پیاده‌سازی Pbkdf2PasswordHasher در Infrastructure hash نمک‌دار می‌سازد و hash قدیمی SHA256 را نیز بررسی می‌کند. Domain رمز خام را هش نمی‌کند. سازوکار احراز هویت و سیاست رمز باید در میزبان تکمیل شود.

## CQRS، جست‌وجو و علاقه‌مندی

- مسیر Command رفتار Domain را اجرا و از Repository ذخیره می‌کند؛ هیچ وابستگی EF در Application یا Domain نیست.
- Query مستقیماً از ShopContext به DTO می‌خواند و هیچ mutation ندارد.
- SearchBooksQuery فیلتر عنوان، نویسنده، ناشر، مترجم، شابک، وضعیت و سقف قیمت دارد و فقط عرضه فعال فروشنده تأییدشده با موجودی آزاد را نشان می‌دهد.
- Wishlist کتاب دلخواه یا Edition مشخص، سقف قیمت و بدترین وضعیت قابل‌قبول را نگه می‌دارد.
- GetWishlistMatchesQuery عرضه‌های موجود مطابق علاقه‌مندی را برمی‌گرداند. ارسال ایمیل/SMS یا زمان‌بندی اعلان به سرویس خارجی متصل نشده است.
- اطلاعات عمومی کاتالوگ با Query خوانده می‌شود؛ داده شخصی و فرمان‌های مالی/مدیریتی باید در میزبان احراز هویت و مجوزدهی شوند.

## اتصال در میزبان

برای راه‌اندازی، InfrastructureBootstrapper با connection string واقعی و CheckoutPolicy، و سپس ApplicationBootstrapper و QueryBootstrapper فراخوانی می‌شوند. Repositoryها و ShopContext باید در یک scope باشند.

IOrderPaymentVerifier باید توسط adapter واقعی درگاه پیاده و ثبت شود. verifier باید مالکیت merchant/order، امضای پاسخ، مرجع، مبلغ و ارز IRR را بررسی کند. نمونه TestGateway فقط داخل تست‌هاست. سیاست نرخ ارسال و مدت رزرو هیچ مقدار پنهان پیش‌فرضی ندارد.

در این مخزن میزبان ASP.NET Core، درگاه واقعی، job زمان‌بندی انقضا و سرویس اعلان وجود ندارد. لغو سفارش پرداخت‌شده عمداً رد می‌شود؛ مرجوعی فیزیکی، بازپرداخت، تسویه فروشنده و reconciliation پرداخت دیررس نیازمند use case و adapter اختصاصی‌اند. تأیید پرداخت پس از انقضای رزرو به‌عنوان خرید موفق پذیرفته نمی‌شود؛ در اتصال واقعی، چنین پرداختی باید وارد مسیر بررسی/بازپرداخت شود.

خرید کتاب از کاربر توسط خود فروشگاه (BuyBack)، وفاداری، پیشنهاد شخصی نیز بخشی از مدل فعلی پیاده‌شده نیستند.

## پروفایل نویسنده و قراردادها

- CreateAuthorCommand و EditAuthorCommand در Catalog/Authors هستند؛ انتشار endpoint مدیریتی باید مجوزدهی میزبان را رعایت کند.
- CreateBookCommand و EditBookCommand به‌جای فهرست نام Authors، AuthorIds از نوع IReadOnlyList<long> می‌گیرند؛ نویسندگان باید قبلاً ایجاد شده باشند. Application پیش از تغییر/آپلود، وجود همه شناسه‌ها را با IAuthorRepository بررسی می‌کند.
- BookDetailsDto.Authors اکنون فهرست BookAuthorDto(Id, Name, Slug) است؛ مصرف‌کننده می‌تواند لینک پروفایل بسازد. GetAuthorsQuery فهرست قابل جست‌وجو و صفحه‌بندی، GetAuthorByIdQuery بیوگرافی و تعداد کتاب‌ها، و GetAuthorBooksQuery کتاب‌های صفحه‌بندی‌شده را می‌خوانند. جست‌وجوی کتاب نام نویسنده را با رابطه شناسه‌ای از Author می‌خواند.
- مقاله و اتصال مقاله به نویسنده هنوز پیاده نشده‌اند؛ مدل مستقل Author نقطه ارجاع آینده است. هیچ Aggregate مقاله یا microservice تازه‌ای ساخته نشده است.

## Slug مشترک

Book، Category، Author و PurchasedBook از `Shop.Domain.Shared.ValueObject.Slug` استفاده می‌کنند. این sealed record مقدار فقط‌خواندنی Value دارد و برابری آن مقداری است. سازنده ورودی تازه را طبق سیاست قبلی ToSlug نرمال می‌کند؛ null/سفید، طول پس از Trim بیش از 200، نویسه کنترلی و خروجی خالی پس از نرمال‌سازی رد می‌شوند. خطاها SlugRequiredDomainException، SlugTooLongDomainException و InvalidSlugDomainException هستند. SlugIsDuplicateDomainException برای یکتایی در محدوده Book/Category/Author همچنان برقرار است.

Domain Serviceها اکنون Slug معتبر می‌گیرند. فرمان‌های Application رشته می‌گیرند و Validatorها با ValidSlug همان قواعد نوع را برای ورودی درخواست اجرا می‌کنند؛ Guard مستقل Domain همچنان لازم است. DTOها رشته را از Slug.Value برمی‌گردانند. `Slug.FromStoredValue` فقط برای rehydration است: حداقل‌های اعتبار را بررسی می‌کند ولی متن ذخیره‌شده را lowercase، Trim یا دوباره به slug تبدیل نمی‌کند تا snapshot سفارش تغییر نکند.

نگاشت EF از SlugConverter به string با طول Slug.MaximumLength استفاده می‌کند. نام ستون، indexهای یکتا و schema تغییر نکرده‌اند و بررسی snapshot با مدل جاری انجام می‌شود. برای queryهای جدید، مقایسه SQL روی خود Slug تبدیل‌شونده انجام شود؛ بازکردن Value در predicate را بدون تست ترجمه SQL اضافه نکن. تبدیل Value برای DTO در projection نهایی انجام می‌شود.

## ورودی Value Object در API دامنه

- سازنده‌ها و Editهای Book/Category/Author، AddChild دسته‌بندی و سازنده PurchasedBook اکنون Slug می‌گیرند؛ overload رشته‌ای ندارند. Application از رشته Command، Slug می‌سازد و مقدار موجود را مستقیم منتقل می‌کند. به‌ویژه snapshot خرید خود book.Slug را می‌گیرد تا مقدار معتبر/تاریخی دوباره نرمال نشود.
- User.AddAddress و User.EditAddress، AddressDetails می‌گیرند؛ Root، UserGeneralInformation را به‌عنوان Entity فرزند خودش ایجاد/ویرایش می‌کند. سازنده Entity عمومی نیست و اجزای معتبر آدرس دوباره اعتبارسنجی قالب نمی‌شوند.
- OrderAddress نیز AddressDetails می‌گیرد. هنگام Checkout، برای نگاشت owned یک کپی مستقل از snapshot گرفته می‌شود؛ کپی رکورد مقدار را حفظ می‌کند و دوباره از فیلدهای خام ساخته نمی‌شود.
- SeoData در Book/Category، Discount در ApplyDiscount، ShippingMethod در Checkout/CheckoutPolicy، OrderAddress در Checkout و PurchasedBook در AddItem از قبل ورودی نوع‌دار داشتند. اجزای اولیه سازنده خود Value Object همچنان می‌توانند string/number باشند؛ تبدیل همه primitiveهای مدل به نوع تازه بخشی از این قاعده نیست.
- ورودی Command/HTTP و خروجی DTO تغییر نوع نداده‌اند. null در ورودی نوع‌دار با Guard دامنه رد می‌شود؛ یکتایی، مالکیت، وضعیت و سازگاری چند مقدار همچنان مسئولیت Aggregate است. schema و نام ستون‌ها تغییر نکرده‌اند.

## شناسه صریح مالک در Entity فرزند

تمام Entityهای مجموعه‌های Aggregate، شناسه مالک را به‌صورت پراپرتی Domain دارند. پنج مورد تازه صریح شده‌اند: BookAuthor.BookId، StockReservation.ListingId، WalletEntry.WalletAccountId، WishlistItem.WishlistId و OrderShipment.OrderId. Root از Id خودش هنگام ساخت آن‌ها استفاده می‌کند؛ سایر موارد BookImage/BookSpecification، UserGeneralInformation/UserRole، RolePermission و OrderItem از قبل شناسه مالک صریح داشتند. مالک از API عمومی فرزند قابل تغییر نیست.

Root تازه هنوز Id=0 دارد و فرزند هم تا تخصیص هویت همان مقدار را دارد؛ این حالت با مدل long فعلی معتبر است. persistence adapter باید شناسه نهایی را در Root و فرزندان هماهنگ کند. EF این کار را از طریق رابطه مالکیت انجام می‌دهد، اما پراپرتی و مالکیت در مدل دامنه نیز صریح‌اند. مدل به attribute یا نوع EF وابسته نشده است.

Value Objectهایی مانند SeoData، OrderAddress، PurchasedBook، Discount و ShippingMethod هویت مالک ندارند؛ FKهای فنی owned mapping در Infrastructure باقی می‌مانند تا equality مقداری به محل ذخیره وابسته نشود.


## WishlistItem identity
- `WishlistItem` inherits `BaseEntity`: its `Id` is a database-generated `long`, and `CreatedAt` is recorded by the domain base constructor.
- `Wishlist.Add` returns the new child; its final Id is available after persistence. The application returns that Id only after the shared repository Save succeeds. Remove commands and read DTOs use long identifiers.
- `WalletEntry.TransactionId` remains a Guid business transaction identifier. Composite identities for BookAuthor and StockReservation remain unchanged.
- Migration `20261020120000_UseLongWishlistItemIdentity` changes only an empty WishlistItems table. Up and Down reject populated tables (51005/51006); existing data requires a reviewed identity mapping and creation-time policy. No live database migration is implied.
