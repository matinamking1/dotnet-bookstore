# راهنمای Common.Query

## محدوده و هدف
- این راهنما برای `Commin/Common.Query` و همراه AGENTS ریشه است؛ دستور صریح کاربر اولویت دارد. قبل از تغییر status و diff را بخوان و کار قبلی کاربر را حفظ کن.
- این پروژه قراردادهای مشترک خواندن را نگه می‌دارد، نه بیزنس کتاب‌فروشی، اتصال دیتابیس یا اجرای SQL. قواعد اختصاصی Shop.Query در راهنمای همان پروژه قرار دارند.
- ساختار فعلی شامل `IQuery`، `IQueryHandler`، `AbstractDto`، `AbstractQueryFilter` و پوشه `Filter` است؛ net10.0 و MediatR 14.2.0 دارد و ProjectReference ندارد.
- EF، Dapper، SqlClient، DbContext، ASP.NET Core، DI میزبان، Domain اختصاصی فروشگاه و Application به این پروژه وارد نشوند. قرارداد MediatR فعلی مجاز است؛ ابزار یا پکیج تازه بدون نیاز اضافه نکن.
- قابلیت موجود را دقیق توصیف کن؛ provider مستقل یا validation pipeline و pagination async در وضعیت فعلی پیاده نشده‌اند.

## CQRS و قرارداد
- IQuery فقط قرارداد درخواست خواندنی و IQueryHandler قرارداد پاسخ async آن است؛ Command، Save، mutation، عملیات مالی و اثر بیرونی وارد قراردادهای مشترک نشوند.
- DTO عمومی از Entity یا Aggregate مشتق نشود و رفتار بیزنس نداشته باشد. AbstractDto فعلاً Id از نوع long و CreatedAt nullable دارد؛ همه read modelها الزاماً Entity دارای این شناسه نیستند، بنابراین وراثت اجباری تحمیل نکن.
- filter مشترک فقط مفاهیم عمومی مثل صفحه و اندازه صفحه را نگه دارد؛ UserId، SellerId، وضعیت سفارش و فیلترهای کتاب متعلق به feature فروشگاه‌اند.
- نتیجه خالی، نبود جزئیات، خطای اعتبارسنجی و خطای dependency معنای جدا دارند. nullable واقعی را صریح مدل کن و برای پنهان کردن هشدار از `!` یا suppression عمومی استفاده نکن.
- IQueryHandler فعلی Handle را دوباره اعلام کرده و warning پنهان کردن عضو ایجاد می‌کند؛ آن را الگوی ضروری برای interface جدید ندان. اصلاح آن با بررسی همه Handlerها انجام شود، نه افزودن `new` صرفاً برای خاموشی هشدار.
- تغییر نام، امضا، nullable، default یا ساختار serialization باید با مصرف‌کننده‌ها و تست همراه باشد؛ قرارداد DTO فقط جزئیات داخلی محسوب نمی‌شود.

## صفحه‌بندی و استقلال اجرا
- PageId پیش‌فرض یک و Take پیش‌فرض ده است؛ تغییر این مقادیر می‌تواند رفتار مصرف‌کننده را عوض کند. مقدار صفر/منفی و overflow قبل از محاسبات رد شوند.
- سقف Take باید سیاست روشن داشته باشد؛ سقف اختصاصی هر feature را بدون بررسی به همه قراردادهای مشترک تحمیل نکن.
- شمارش قبل از paging، روی همان فیلتر و مالکیت باشد. helper مشترک ترتیب، query یا هویت را حدس نزند؛ اجرای آن‌ها در Shop.Query باقی بماند.
- GeneratePaging فعلی IQueryable<object> می‌گیرد و Count همگام انجام می‌دهد. IQueryable از BCL است، اما این متد به اجرای query وابسته می‌شود؛ آن را خالص یا async فرض نکن.
- هنگام اصلاح، ترجیحاً metadata صفحه‌بندی از totalCount محاسبه شود و CountAsync/SQL در Shop.Query بماند؛ برای async کردن helper، EF یا اتصال به Common.Query اضافه نکن.
- EntityCount، CurrentPage، PageCount، StartPage، EndPage و Take باید برای نتیجه صفر، یک صفحه، آخرین صفحه و صفحه خارج محدوده قرارداد سازگار داشته باشند. تقسیم بر صفر و محدوده نامعتبر پنهان نشوند.
- Data برای لیست خالی مجموعه خالی باشد؛ null بودن خود collection یا عناصر آن فقط با نیاز واقعی قرارداد مجاز است. nullable فعلی `List<TData?>` را بدون بررسی مصرف‌کننده تغییر نده و آن را دلیل مجاز بودن row خالی در feature جدید ندان.
- DateTime و decimal صرفاً نوع قراردادند؛ timezone، واحد پول و rounding اختصاصی Domain در helper مشترک بازتعریف نشوند.

## پوشه‌بندی، Clean Code و SOLID
- قراردادهای درخواست/Handler، DTO و pagination مسئولیت جدا داشته باشند. اگر بازآرایی لازم شد، پوشه‌هایی مثل `Queries`، `Dtos` و `Pagination` با بررسی namespace و مصرف‌کننده ایجاد شوند؛ این راهنما به‌تنهایی دستور جابه‌جایی فایل‌های فعلی نیست.
- هر فایل نوع اصلی روشن و نام منطبق داشته باشد. PascalCase، I برای interface، camelCase، `_camelCase`، namespace بلوکی و چهار فاصله رعایت شوند.
- مسئولیت محدود، قرارداد کوچک و رفتار قابل جانشینی حفظ شود؛ کلاس پایه عمومی، interface یا generic تازه برای اشتراک صوری ساخته نشود.
- DTO اختصاصی، mapper فروشگاه، policy امنیتی میزبان و ابزار SQL وارد Utils عمومی نشوند. abstraction نباید محل اجرای پنهانی I/O باشد.
- خطای ورودی عمومی را از خطای بیزنس یا provider جدا کن؛ exception سفارشی فقط برای failure مستقل و قابل واکنش اضافه شود. تشخیص خطا به متن پیام وابسته نباشد.

## تست اجباری
- هر قرارداد رفتاری، helper یا تغییر pagination با تست مرتبط در `Test/Test.Query/Common` همراه باشد. برای interface و DTO بی‌رفتار، تست property assignment یا mock صرف لازم نیست؛ سازگاری در آزمون مصرف‌کننده و dispatch بررسی شود.
- مرز صفر/منفی، overflow، empty، تعداد دقیق مضرب صفحه، صفحه آخر/خارج محدوده، داده nullable و رفتار خطا متناسب با تغییر تست شوند.
- helper محاسباتی باید بدون دیتابیس تست شود؛ صحت CountAsync و SQL در تست یکپارچه Shop.Query با SQL Server واقعی بررسی شود.
- `Test.Query` فعلاً فقط csproj xUnit و collector دارد و به Common.Query/Shop.Query reference ندارد؛ هنگام پیاده‌سازی تست reference لازم اضافه شود و اجرای بدون تست موفقیت پوشش معرفی نشود.
- پکیج mock تازه برای قراردادهای ساده نصب نکن. مرز framework و استقلال این assembly از EF/Dapper/HTTP با بررسی وابستگی و Build مصرف‌کننده‌ها حفظ شود.

## اجرا و گزارش
از ریشه مخزن، برای تغییر کد:
```powershell
dotnet build KetabKhone.slnx --no-restore
dotnet test Test/Test.Query/Test.Query.csproj --no-restore
```
- تست‌های Query مصرف‌کننده و رگرسیون SQL مربوط نیز طبق راهنمای Shop.Query اجرا شوند؛ هر تست فقط resource موقت خود را استفاده کند.
- محدودیت SDK، restore یا محیط، هشدار Build، بدون تست بودن پروژه و تعداد موفق/ناموفق/skip دقیق گزارش شوند؛ هیچ نتیجه اجرا‌نشده موفق اعلام نشود.
- در پایان diff/status و تغییرات قرارداد گزارش شوند؛ تغییر صرفاً مستنداتی نیازی به ادعای Build یا تست موفق ندارد. کار قبلی کاربر و فایل نامرتبط تغییر نکند.
