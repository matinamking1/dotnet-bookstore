# REST API فروشگاه

میزبان `Shop/EndPoints/Shop.Api` و ترکیب وابستگی‌ها در Shop.Config است. Controllerها interface اختصاصی Facade حوزه خود را مصرف می‌کنند؛ Facade ورودی HTTP را به Command/Query تبدیل می‌کند و هویت/مجوز را بررسی می‌کند. invariantهای دامنه، validation فرمان‌ها و QueryAccess حفظ شده‌اند.

## احراز هویت موبایل و کلاینت مستقل

- `POST /api/v1/auth/registrations`: email و password با طول ۱۲ تا ۳۰. ثبت‌نام هیچ نقش مدیریتی نمی‌دهد. ایمیل تکراری در قرارداد فعلی خطای عمومی 400 دارد؛ تأیید مالکیت ایمیل هنوز پیاده نشده است.
- `POST /api/v1/auth/tokens`: email/password؛ پاسخ accessToken، refreshToken، expiresIn=900 و tokenType=Bearer. اعتبار نامعتبر 401 است.
- همه درخواست‌های خصوصی: `Authorization: Bearer <accessToken>`؛ token در URL یا cookie قرار نگیرد.
- Access Token یک JWT امضاشده با RS256 و نوع at+jwt است؛ claims شامل sub (کاربر)، sid (نشست)، jti، iss، aud، iat، nbf و exp هستند. رمز، ایمیل و Permission در JWT قرار نمی‌گیرند. JWT رمزگذاری‌شده نیست و payload آن قابل خواندن است. refresh همچنان یک secret تصادفی ۲۵۶ بیتی است. DB فقط hash هر دو را نگه می‌دارد. access پانزده دقیقه و refresh حداکثر هفت روز از ایجاد نشست معتبر است.
- امضا و الگوریتم RS256، issuer، audience، نوع توکن و زمان با clock skew صفر بررسی می‌شوند؛ پس از آن نشست/مالک/نسخه کاربر از DB بررسی می‌شود. JWT معتبرِ متعلق به نشست باطل‌شده مجوز ورود نیست؛ مجوزهای نقش از داده جاری خوانده می‌شوند و بررسی آنلاین DB عمداً باقی است.
- `POST /api/v1/auth/tokens/refresh` با `{ "refreshToken": "..." }`: هر استفاده هر دو توکن را عوض می‌کند؛ توکن دسترسی قبلی هم باطل می‌شود. کلاینت refresh را فقط یکبار همزمان اجرا کند. بازاستفاده refresh مصرف‌شده، خانواده نشست را باطل می‌کند؛ درخواست رقیب باید ورود دوباره انجام دهد.
- `DELETE /api/v1/auth/sessions/current` خروج از نشست و `DELETE /api/v1/auth/sessions` خروج از همه دستگاه‌ها است.
- `PUT /api/v1/auth/password` با currentPassword/newPassword؛ پس از موفقیت همه نشست‌ها نامعتبرند. hash قدیمی هنگام ورود موفق به PBKDF2 ارتقا می‌یابد.
- نقش و مجوز در هر درخواست از DB خوانده می‌شود. User.Version با تغییر اطلاعات کاربر/نقش/رمز عوض می‌شود؛ در مدل فعلی این تغییرها ورود دوباره لازم دارند. تغییر Permission نقش نیز در درخواست بعدی اثر می‌کند.
- توکن‌ها و password فقط از TLS عبور کنند؛ در موبایل از storage امن سیستم‌عامل استفاده شود. در کلاینت مرورگر token را در URL/log یا storage قابل دسترسی اسکریپت ناامن قرار نده.

## مجوز و مالکیت

مجوزهای ManageCatalog، ManageOrders، ManageSellers، ManageUsers، ManageRoles و ManageContent مستقل هستند؛ یک مجوز، مجوز حوزه دیگر را نمی‌دهد. UserId/SellerId خود کاربر از نشست استخراج می‌شوند. routeهای me ورودی مالک را نادیده می‌گیرند/از DTO حذف کرده‌اند و JSON عضو ناشناخته را رد می‌کند. تغییر نقش فقط با ManageRoles ممکن است. اولین مدیر باید خارج از endpoint عمومی، با فرایند عملیاتی کنترل‌شده موجود در محیط منصوب شود؛ seed رمز ثابت یا endpoint ارتقای خودکار وجود ندارد.

ثبت شارژ کیف پول فقط درخواست معلق ایجاد می‌کند و 202 همراه TransactionId برمی‌گرداند؛ موجودی را افزایش نمی‌دهد. callback عمومیِ قابل اعتماد فرض نشده است. تأیید پرداخت سفارش فقط از مسیر مدیریتی و IOrderPaymentVerifier عبور می‌کند. adapter واقعی درگاه هنوز موجود نیست و میزبان فعلاً 503 می‌دهد؛ پیش از فعال‌سازی پرداخت باید سفارش، مبلغ، IRR، مرجع و مالکیت نزد درگاه واقعاً بررسی شوند. تأیید شارژ کیف پول نیز endpoint عمومی ندارد.

## فایل و خطا

فایل‌های ورودی multipart/form-data، validation محتوای تصویر و محدودیت storage موجود را طی می‌کنند. تصویر عرضه ابتدا در `/seller/me/listing-images` آپلود می‌شود؛ FileName خروجی در Create/Edit عرضه استفاده می‌شود و مالکیت آن با حساب و area در DB بررسی می‌شود. تصاویر عمومی در `/images/products/`، `/images/products/gallery/`، `/images/listings/`، `/images/users/`، `/images/banners/` و `/images/sliders/` قرار دارند. فقط پسوندهای تصویر allowlist می‌شوند؛ فایل ناشناخته، HTML و SVG سرو نمی‌شوند.

موفقیت خواندن 200، نبودن منبع 404، ایجاد 201، نوشتن بدون بدنه 204، خطای ورودی 400، نبود نشست 401، منع مجوز 403 و conflict ذخیره 409 است. پاسخ خطای مرکزی ProblemDetails با traceId است؛ stack trace/SQL/secret به کلاینت برنمی‌گردد. قراردادهای Command قدیمی که ID تولیدشده را برنمی‌گردانند فعلاً Location ندارند؛ از ID ساختگی استفاده نشده است.

## راه‌اندازی

- .NET 10 با runtime به‌روز امنیتی؛ decoder فعلی تصویر بر پایه System.Drawing فقط Windows را پشتیبانی می‌کند. آپلود روی Linux/Docker فعلی به جایگزینی adapter تصویر نیاز دارد؛ container در این تغییر آزمایش نشده است.
- .NET 10؛ `dotnet build KetabKhone.slnx --no-restore`.
- متغیرهای محیطی/secret store: `ConnectionStrings__DefaultConnection`، `Checkout__PerSellerShippingCost` (ریال)، `Checkout__ReservationMinutes` (پیش‌فرض ۱۵)، و `AllowedHosts` متناسب با hostname واقعی. تنظیمات JWT اجباری‌اند: `Jwt__Issuer`، `Jwt__Audience` و `Jwt__PrivateKeyPem` (کلید خصوصی RSA در قالب PEM از secret store، حداقل ۲۰۴۸ بیت؛ هیچ کلید پیش‌فرضی وجود ندارد). کلید هنگام startup اعتبارسنجی می‌شود. برای آزمایش محلی کلید مستقل بساز و در فایل tracked ذخیره نکن؛ private key را در موبایل توزیع نکن.
- TLS certificate و URL HTTPS را در میزبان تنظیم کن؛ نمونه اجرای محلی پس از تنظیم مقادیر: `dotnet run --project Shop/EndPoints/Shop.Api --urls https://localhost:7140`.
- برای وب‌کلاینت cross-origin، `Cors__AllowedOrigins__0=https://your-client.example`؛ برای موبایل CORS مجوز امنیتی محسوب نمی‌شود. wildcard/credentials فعال نیست.
- پشت proxy فقط IPهای واقعی و قابل اعتماد را در `ReverseProxy__KnownProxies__0` و ... تنظیم کن. بدون این تنظیم، Forwarded header پذیرفته نمی‌شود؛ proxy باید TLS و Host را درست منتقل کند.
- HTTPS اجباری، HSTS در محیط غیر Development، nosniff، no-store و CSP محدود اعمال می‌شوند. body حداکثر ۱۲ MiB، JSON عمق ۱۶، timeout سی ثانیه؛ rate limit سراسری ۱۲۰ درخواست در دقیقه/IP و authentication ده درخواست در ده دقیقه/IP و آپلود سی درخواست در ساعت/IP است.
- rate limiter درون حافظه هر process است؛ استقرار چند instance به محدودسازی مشترک در gateway نیاز دارد. brute-force توزیع‌شده، پایش امنیتی، حسابرسی عملیاتی و مدیریت secret بخشی از تنظیم production هستند.
- OpenAPI در Development در `/openapi/v1.json` فقط با ManageRoles در دسترس است.
- بازیابی رمز، تأیید ایمیل، MFA و اتصال واقعی درگاه/ارسال پیام هنوز provider و flow پیاده‌شده ندارند؛ endpoint موفقیت نمایشی برایشان ساخته نشده است. انتشار عمومی احراز هویت نیازمند تصمیم و تکمیل این جریان‌هاست.

## داده و آزمون

migration `20261023141038_AddAccessSessionsAndOwnedUploads` سه جدول security.AccessSessions، UsedRefreshTokens و OwnedUploads را اضافه می‌کند. migration اولیه بازنویسی نشده و startup دیتابیس را خودکار تغییر نمی‌دهد. پیش از استقرار، SQL تولیدشده و backup/مجوز عملیاتی لازم است. فایل Bookstore.sql اسکریپت idempotent کل تاریخ migration است.

```powershell
dotnet test KetabKhone.slnx --no-restore
$env:KETABKHONE_TEST_LOCALDB = "1"
dotnet test Test/Test.Infrastructure/Test.Infrastructure.csproj --no-restore
dotnet test Test/Test.Query/Test.Query.csproj --no-restore
dotnet run --project tools/DatabaseScripts/DatabaseScripts.csproj -- --check
```

تست API از TestServer و adapterهای تستی استفاده می‌کند؛ تست SQL فقط دیتابیس موقت KetabKhone_Test_<GUID> می‌سازد و حذف می‌کند. تست policyها برای تمام endpointهای محافظت‌شده با reflection اجرا می‌شود؛ همچنین جعل هویت ورودی، حدود دسترسی، نرخ ورود، HTTPS، چرخش/replay و رقابت refresh، خروج، تغییر رمز و مالکیت تصویر بررسی می‌شوند.

## فهرست routeها

مسیرها با constraintهای ASP.NET نشان داده شده‌اند؛ مثلاً `{authorId:long}` یک شناسه عددی است. جزئیات body هر عملیات در Requests همان حوزه در Shop.Presentation.Facade است.

| روش | مسیر | دسترسی |
| --- | --- | --- |
| POST | `/api/v1/authors` | ManageCatalog |
| PUT | `/api/v1/authors/{authorId:long}` | ManageCatalog |
| GET | `/api/v1/authors` | عمومی |
| GET | `/api/v1/authors/{authorId:long}` | عمومی |
| GET | `/api/v1/authors/{authorId:long}/books` | عمومی |
| POST | `/api/v1/books/{bookId:long}/images` | ManageCatalog |
| POST | `/api/v1/books` | ManageCatalog |
| PUT | `/api/v1/books/{bookId:long}` | ManageCatalog |
| DELETE | `/api/v1/books/{bookId:long}/images/{bookImageId:long}` | ManageCatalog |
| GET | `/api/v1/books` | ManageCatalog |
| GET | `/api/v1/books/{bookId:long}` | عمومی |
| GET | `/api/v1/book-offers` | عمومی |
| POST | `/api/v1/categories` | ManageCatalog |
| POST | `/api/v1/categories/{id:long}/children` | ManageCatalog |
| PUT | `/api/v1/categories/{id:long}` | ManageCatalog |
| GET | `/api/v1/categories` | عمومی |
| GET | `/api/v1/categories/{categoryId:long}` | عمومی |
| GET | `/api/v1/categories/{parentId:long}/children` | عمومی |
| POST | `/api/v1/books/{bookId:long}/editions` | ManageCatalog |
| PUT | `/api/v1/editions/{id:long}` | ManageCatalog |
| GET | `/api/v1/books/{bookId:long}/editions` | عمومی |
| GET | `/api/v1/editions/{editionId:long}` | عمومی |
| PATCH | `/api/v1/reviews/{id:long}/moderation` | ManageCatalog |
| POST | `/api/v1/books/{bookId:long}/reviews` | نشست معتبر و کنترل مالکیت |
| PUT | `/api/v1/reviews/{id:long}` | نشست معتبر و کنترل مالکیت |
| GET | `/api/v1/reviews` | عمومی |
| GET | `/api/v1/reviews/{commentId:long}` | عمومی |
| POST | `/api/v1/banners` | ManageContent |
| PUT | `/api/v1/banners/{bannerId:long}` | ManageContent |
| GET | `/api/v1/banners` | عمومی |
| GET | `/api/v1/banners/{id:long}` | عمومی |
| POST | `/api/v1/sliders` | ManageContent |
| PUT | `/api/v1/sliders/{sliderId:long}` | ManageContent |
| GET | `/api/v1/sliders` | عمومی |
| GET | `/api/v1/sliders/{id:long}` | عمومی |
| GET | `/api/v1/admin/users/{userId:long}` | ManageUsers |
| POST | `/api/v1/users/me/addresses` | نشست معتبر و کنترل مالکیت |
| POST | `/api/v1/admin/users` | ManageUsers |
| PUT | `/api/v1/users/me` | نشست معتبر و کنترل مالکیت |
| PUT | `/api/v1/users/me/addresses/{userGeneralInformationId:long}` | نشست معتبر و کنترل مالکیت |
| DELETE | `/api/v1/users/me/addresses/{generalInformationId:long}` | نشست معتبر و کنترل مالکیت |
| GET | `/api/v1/admin/users` | ManageUsers |
| GET | `/api/v1/users/me` | نشست معتبر و کنترل مالکیت |
| PUT | `/api/v1/admin/users/{userId:long}/roles` | ManageRoles |
| POST | `/api/v1/users/me/wallet/deposit-requests` | نشست معتبر و کنترل مالکیت |
| GET | `/api/v1/users/me/wallet` | نشست معتبر و کنترل مالکیت |
| POST | `/api/v1/users/me/wishlist/items` | نشست معتبر و کنترل مالکیت |
| DELETE | `/api/v1/users/me/wishlist/items/{itemId:long}` | نشست معتبر و کنترل مالکیت |
| GET | `/api/v1/users/me/wishlist` | نشست معتبر و کنترل مالکیت |
| GET | `/api/v1/users/me/wishlist/matches` | نشست معتبر و کنترل مالکیت |
| POST | `/api/v1/cities` | ManageCatalog |
| PUT | `/api/v1/cities/{cityId:long}` | ManageCatalog |
| GET | `/api/v1/cities` | عمومی |
| GET | `/api/v1/cities/{id:long}` | عمومی |
| POST | `/api/v1/states` | ManageCatalog |
| PUT | `/api/v1/states/{stateId:long}` | ManageCatalog |
| GET | `/api/v1/states` | عمومی |
| GET | `/api/v1/states/{id:long}` | عمومی |
| POST | `/api/v1/auth/registrations` | عمومی |
| POST | `/api/v1/auth/tokens` | عمومی |
| POST | `/api/v1/auth/tokens/refresh` | عمومی |
| DELETE | `/api/v1/auth/sessions/current` | نشست معتبر و کنترل مالکیت |
| DELETE | `/api/v1/auth/sessions` | نشست معتبر و کنترل مالکیت |
| PUT | `/api/v1/auth/password` | نشست معتبر و کنترل مالکیت |
| GET | `/api/v1/auth/session` | نشست معتبر و کنترل مالکیت |
| POST | `/api/v1/roles` | ManageRoles |
| PUT | `/api/v1/roles/{roleId:long}` | ManageRoles |
| GET | `/api/v1/roles` | ManageRoles |
| GET | `/api/v1/roles/{roleId:long}` | ManageRoles |
| POST | `/api/v1/seller/me/listings` | نشست معتبر و کنترل مالکیت |
| PUT | `/api/v1/seller/me/listings/{listingId:long}` | نشست معتبر و کنترل مالکیت |
| GET | `/api/v1/listings/{listingId:long}` | عمومی |
| GET | `/api/v1/books/{bookId:long}/offers` | عمومی |
| GET | `/api/v1/seller/me/listings` | نشست معتبر و کنترل مالکیت |
| POST | `/api/v1/seller/me/listing-images` | نشست معتبر و کنترل مالکیت |
| PATCH | `/api/v1/sellers/{sellerId:long}/status` | ManageSellers |
| POST | `/api/v1/sellers` | نشست معتبر و کنترل مالکیت |
| PUT | `/api/v1/sellers/me` | نشست معتبر و کنترل مالکیت |
| GET | `/api/v1/sellers` | عمومی |
| GET | `/api/v1/sellers/{sellerId:long}` | عمومی |
| GET | `/api/v1/sellers/me` | نشست معتبر و کنترل مالکیت |
| GET | `/api/v1/admin/orders` | ManageOrders |
| GET | `/api/v1/admin/users/{userId:long}/orders/{orderId:long}` | ManageOrders |
| POST | `/api/v1/users/me/cart/items` | نشست معتبر و کنترل مالکیت |
| POST | `/api/v1/orders/{orderId:long}/cancellations` | نشست معتبر و کنترل مالکیت |
| POST | `/api/v1/orders/{orderId:long}/checkout` | نشست معتبر و کنترل مالکیت |
| POST | `/api/v1/internal/orders/{orderId:long}/payment-confirmations` | ManageOrders |
| POST | `/api/v1/users/me/cart/items/{itemId:long}/decreases` | نشست معتبر و کنترل مالکیت |
| POST | `/api/v1/orders/{orderId:long}/shipments/{sellerId:long}/delivery` | نشست معتبر و کنترل مالکیت |
| POST | `/api/v1/internal/orders/{orderId:long}/reservation-expirations` | ManageOrders |
| POST | `/api/v1/users/me/cart/items/{itemId:long}/increases` | نشست معتبر و کنترل مالکیت |
| DELETE | `/api/v1/users/me/cart/items/{orderItemId:long}` | نشست معتبر و کنترل مالکیت |
| POST | `/api/v1/seller/me/orders/{orderId:long}/shipments` | نشست معتبر و کنترل مالکیت |
| GET | `/api/v1/users/me/orders` | نشست معتبر و کنترل مالکیت |
| GET | `/api/v1/orders/{orderId:long}` | نشست معتبر و کنترل مالکیت |

## نتیجه بررسی این تغییر

- `dotnet build KetabKhone.slnx --no-restore -m:1 -nodeReuse:false -v quiet`: موفق، صفر warning و error.
- `dotnet test KetabKhone.slnx --no-build --no-restore -m:1 -v quiet`: Application=4006، Domain=1600، Infrastructure=99، Presentation.Facade=124 و Query=130 موفق؛ شکست صفر. Infrastructure=42 و Query=23 در حالت عادی skip هستند.
- با `KETABKHONE_TEST_LOCALDB=1`، Infrastructure=258 و Query=258 موفق، صفر شکست/skip؛ migration فقط در دیتابیس‌های موقت خود تست‌ها اعمال شد.
- `DatabaseScripts --check`: مدل برابر snapshot؛ `--output .../Bookstore.sql`: SQL تولید شد و روی دیتابیس واقعی اجرا نشد.
- تست API پس از آخرین تغییر نرخ آپلود و Location ایجاد نویسنده دوباره اجرا شد: 124 موفق.
- EF Core/SqlServer با نسخه 10.0.13 میزبان هماهنگ شدند. وابستگی غیرمستقیم Pkcs با ارجاع صریح 10.0.13 به نسخه اصلاح‌شده ارتقا یافت؛ [هشدار رسمی Microsoft](https://github.com/dotnet/announcements/issues/468). پکیج‌های Mvc.Testing و NSubstitute برای TestServer و substituteهای تست اضافه شدند.

این بررسی جای بررسی deployment، آزمون نفوذ و اتصال واقعی providerهای بیرونی را نمی‌گیرد؛ پوشش endpointهای مجوز به معنی تست انتهابه‌انتهای تمام بیزنس‌ها با درگاه واقعی نیست.

- `dotnet list KetabKhone.slnx package --vulnerable --include-transitive --no-restore` بدون خروجی باقی ماند و متوقف شد؛ audit آنلاین کامل وابستگی‌ها تأیید نشده است. رفع هشدار Pkcs در restore/Build بررسی شد.

## تغییر Access Token به JWT

- پیاده‌سازی رمزنگاری در `Shop.Infrastructure/Security/Tokens` و port در Common.Application است؛ API همچنان Bearer header را دریافت می‌کند. کتابخانه Microsoft.IdentityModel.JsonWebTokens مستقیم با نسخه موجود 8.14.0 ارجاع داده شده است.
- JWT فقط پس از validation رمزنگاری به نشست متصل می‌شود؛ مقدار sub و sid و hash باید با همان نشست ذخیره‌شده تطبیق داشته باشند. refresh rotation، replay detection و خروج فوری حفظ شده‌اند.
- این تغییر schema یا migration تازه ندارد؛ AccessHash قبلاً SHA256 با طول ۶۴ بود و اکنون hash JWT است. Access Tokenهای opaque قبلی دیگر معتبر نیستند؛ با refresh معتبر یا ورود دوباره JWT بگیر.
- کلید تمام instanceهای همین issuer باید یکسان و ساعت سرورها همگام باشد. header دارای kid مشتق‌شده از کلید عمومی است؛ پذیرش همزمان چند کلید فعلاً پیاده نشده و تعویض کلید، JWTهای قبلی را باطل می‌کند. refreshهای معتبر همچنان می‌توانند JWT با کلید جدید دریافت کنند.
- این میزبان جریان ورود محلی موجود را حفظ می‌کند و یک سرور کامل OAuth/OIDC نیست؛ برای federation/SSO یا ورود موبایل مبتنی بر Authorization Code/PKCE باید provider استاندارد جدا اضافه شود. معیارهای validation مطابق [راهنمای رسمی JWT در ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0) بررسی شده‌اند.

### نتیجه تست تغییر JWT

- Restore آفلاین از cache با NuGetAudit=false انجام شد؛ پکیج جدیدی از شبکه دریافت نشد.
- Build کل Solution: موفق، صفر warning و error.
- تست‌های عادی کل Solution: Application=4006، Domain=1600، Infrastructure=118، Presentation.Facade=126، Query=130 موفق؛ صفر شکست. Infrastructure=42 و Query=23 تست opt-in در این اجرا skip شدند.
- اجرای جداگانه Infrastructure با KETABKHONE_TEST_LOCALDB=1: همه 277 تست موفق، صفر شکست/skip. شامل 19 تست JWT و تست‌های SQL نشست/refresh/ابطال است.
- دو تست HTTP با JWT واقعی اضافه شدند: JWT امضاشده مجاز پذیرفته و توکن دستکاری‌شده پیش از endpoint رد می‌شود. سایر تست‌های policy قبلی هم حفظ شده‌اند.
- طرح جداول تغییر نکرده؛ migration/SQL تازه تولید یا روی دیتابیس واقعی اجرا نشد. audit آنلاین آسیب‌پذیری‌ها در این تغییر اجرا نشده است.
