# پوشش تست Infrastructure

تست‌های این لایه در `Test/Test.Infrastructure` قرار دارند. تست‌های قدیمی مدل و workflowهای فروشگاه در `Test/Test.Domain/Persistence` نیز حفظ شده‌اند و مکمل این مجموعه‌اند. mock جایگزین SQL Server، فایل‌سیستم یا decoder واقعی نشده است.

## ماتریس پوشش

| بخش | رفتارهای بررسی‌شده |
| --- | --- |
| همه ۱۵ Repository | AddAsync، Save، Get/GetAsync، GetTracking، Exists/ExistsAsync، نبود داده، هویت و زمان ایجاد، NoTracking، ذخیره تغییر trackingشده و بازیابی فرزندان |
| BaseRepository | Add صریح، AddRange، Update مدل جداشده و عدم ذخیره پیش از Save |
| Repositoryهای تخصصی | مالک صحیح Wallet/Wishlist، نبود مالک، بارگذاری entry/item، انتخاب سبد Pending و حذف سفارش بسته از نتیجه |
| سرویس‌های Domain | پیاده‌سازی‌های تکراری Infrastructure و تست اختصاصی آن‌ها حذف شدند؛ تست‌های واحد هفت سرویس در Test.Application هستند. تست‌های persistence باقی‌مانده با ApplicationBootstrapper و Repositoryهای واقعی اجرا می‌شوند. |
| نگاشت‌ها | رفت‌وبرگشت داده، فیلد داخلی مجموعه‌های فقط‌خواندنی، حذف و جایگزینی owned child، precision مبالغ و حفظ snapshot مستقل سفارش |
| تمام FKهای فیزیکی مدل فعلی | تلاش واقعی برای ایجاد orphan در SQL، با تولید case از metadata؛ افزودن FK جدید بدون داده تست مناسب شکست تست را آشکار می‌کند |
| کلیدها و indexهای یکتا | slugها، ISBN، شهر/استان، ایمیل/تلفن، حساب‌ها، مراجع مالی، علاقه‌مندی، نقش، فروشنده، سبد باز، مرجع سفارش و یکتایی فرزندان؛ حالت nullable فیلترها نیز بررسی می‌شود |
| محدودیت‌های داده | تمام check constraintهای فعلی، required، طول، سقف decimal و حذف‌های محدودشده برای سابقه‌های مرتبط |
| رقابت و اتمیک بودن | stale write هر شش Root دارای Version، عدم ثبت فرزند عملیات بازنده، rollback هم‌زمان چند Root و idempotency مالی پس از reload |
| Migration | ساخت مدل، تطابق snapshot، Down/Up روی دیتابیس موقت، بازاجرای SQL idempotent و محافظت از schema بدون تاریخچه |
| Dapper | ساخت اتصال مستقل بسته، خواندن پارامتری از دیتابیس موقت و رد connection string خالی |
| فایل | allowlist، root تزریق‌شده، نام تولیدشده، طول واقعی، مرز حجم، خطای بازکردن/خواندن، لغو در EOF، cleanup موفق و ناموفق، overwrite، حذف تکراری و محافظت از فایل قفل‌شده |
| مسیر فایل | traversal، نام مبهم/رزروشده، junction داخل storage و بالای root، جلوگیری از نوشتن/حذف target، تغییرناپذیری map پیکربندی |
| تصویر | decode واقعی تمام فرمت‌های مجاز، محتوای خراب، طول نادرست، محدودیت پیکسل، resize/compress، کیفیت مرزی، JPEG خروجی و مالکیت stream |
| رمز عبور | salt تصادفی، گذرواژه Unicode، استقلال از culture، reference مستقل PBKDF2 در دو مرز iteration، ورودی خراب، محدودیت payload و سازگاری SHA256/MD5 تاریخی |
| DI | resolve همه Repositoryها و Domain Serviceها، scope مشترک Context، singletonها، حفظ ساعت میزبان، تنظیم واقعی storage و شکست زودهنگام تنظیم نامعتبر |

## ایزوله‌سازی

- هر fixture SQL فقط دیتابیس تولیدشده `KetabKhone_Test_<GUID>` خود را می‌سازد و حذف می‌کند. fixture در حالت بدون opt-in به SQL متصل نمی‌شود.
- تست‌های مشترک از transaction مستقل و rollback پس از هر case استفاده می‌کنند؛ رقابت و migration از دیتابیس جدا برای هر تست استفاده می‌کنند.
- فایل‌ها فقط در پوشه موقت دارای GUID ساخته می‌شوند. مسیر پیش از cleanup کنترل می‌شود؛ junction پیش از حذف بازگشتی، بدون پیمایش target حذف می‌شود.
- تست Windows-only با attribute مناسب روی سیستم دیگر skip می‌شود. اجرای migration در این مجموعه به معنی اجرای آن روی دیتابیس واقعی نیست.

## اجرا

از ریشه مخزن، بررسی معمولی بدون SQL:

```powershell
dotnet test Test/Test.Infrastructure/Test.Infrastructure.csproj --no-restore
```

اجرای کامل روی Windows دارای SQL Server LocalDB:

```powershell
$env:KETABKHONE_TEST_LOCALDB = "1"
dotnet test Test/Test.Infrastructure/Test.Infrastructure.csproj --no-restore
dotnet test Test/Test.Domain/Test.Domain.csproj --no-restore
```

گزارش پوشش با collector موجود پروژه؛ به نصب پکیج تازه نیاز ندارد:

```powershell
$env:KETABKHONE_TEST_LOCALDB = "1"
dotnet test Test/Test.Infrastructure/Test.Infrastructure.csproj --no-restore --collect "XPlat Code Coverage" --results-directory Test/Test.Infrastructure/TestResults/coverage -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Include="[Shop.Infrastructure]*" DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.ExcludeByFile="**/*Designer.cs,**/*ModelSnapshot.cs"
```

گزارش Cobertura زیر `TestResults/coverage/<run-id>` تولید می‌شود و در Git ثبت نمی‌شود. Designer و ModelSnapshot تولیدشده از اندازه‌گیری کنار گذاشته شده‌اند؛ خود migration و مسیر Up/Down آن در اندازه‌گیری هستند.

تست‌های رفت‌وبرگشت دو اشکال نگاشت را آشکار کردند: Specifications کتاب و RolePermissions نقش باید به فیلدهای داخلی `_specifications` و `_rolePermission` متصل باشند. اصلاح با Fluent mapping انجام شده و schema یا migration قبلی را تغییر نداده است.

## نتیجه اجرای تکمیل پوشش پیش از migration روابط

- Infrastructure: تعداد ۲۱۵ موفق، صفر ناموفق و صفر skip؛ SQL LocalDB فعال بود.
- رگرسیون Domain: تعداد ۹۲ موفق؛ Application: تعداد ۵۱ موفق؛ Presentation.Facade: تعداد ۳ موفق؛ همگی بدون شکست و skip.
- فرمان Build: `dotnet build KetabKhone.slnx --no-restore -t:Rebuild -m:1 -nodeReuse:false`؛ موفق با صفر خطا و ۲۷ هشدار قبلی در Query و تست‌های Domain، بدون هشدار جدید در Infrastructure/Test.Infrastructure.
- فرمان‌های تست بالا با `--no-build -m:1 -nodeReuse:false` پس از Rebuild اجرا شدند؛ گزارش TRX در `Test/Test.Infrastructure/TestResults/complete/infrastructure-complete.trx` است.
- گزارش Cobertura این اجرا: ۱۸۳۶ خط از ۱۸۴۲ خط، معادل ۹۹٫۶۷٪؛ ۱۵۳ شاخه از ۱۶۲ شاخه، معادل ۹۴٫۴۴٪. درصدها با فیلتر فایل‌های تولیدشده توضیح‌داده‌شده در بالا محاسبه شده‌اند.
- تغییر پکیج، schema، snapshot یا migration انجام نشده است؛ تغییر production فقط اتصال صریح دو navigation به فیلد داخلی است.

پوشش خط یا تعداد تست تضمین نبود همه باگ‌ها نیست. مسیر سیستم‌عامل غیر Windows، نبود codec نصب‌شده و برخی failureهای داخلی GDI+ را نمی‌توان با یک اجرای Windows سالم اثبات کرد؛ برای بالا بردن صوری درصد، خطای حافظه یا خراب کردن محیط ایجاد نمی‌کنیم. رفتار adapter در این محدودیت‌ها صریح است و قابلیت‌هایی مثل درگاه واقعی یا outbox هنوز پیاده نشده‌اند که برایشان تست عملیاتی ادعا شود.
