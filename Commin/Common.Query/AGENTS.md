# راهنمای Common.Query

## محدوده و معماری
- این راهنما همراه AGENTS ریشه اجرا شود. پیش از تغییر status و diff خوانده و تغییرات قبلی کاربر حفظ شوند؛ بازآرایی نامرتبط، نصب پکیج و بازنویسی کار کاربر مجاز نیست.
- این پروژه قراردادهای مشترک خواندن و محاسبات خالص pagination را نگه می‌دارد؛ net10.0، MediatR 14.2.0 و بدون ProjectReference است.
- EF، Dapper، SqlClient، DbContext، ASP.NET Core، Application، Domain اختصاصی فروشگاه، اتصال و اجرای SQL به این پروژه وارد نشوند.
- IQuery و IQueryHandler فقط قرارداد خواندن هستند. Save، mutation، عملیات مالی، فایل و اثر بیرونی در Query ممنوع است؛ MediatR به معنی وجود validation pipeline اختصاصی نیست.

## ساختار و نام‌گذاری
- Queries: قراردادهای IQuery، IQueryHandler و PagedQuery. namespace این قراردادها Common.Query است تا با قراردادهای موجود درخواست/Handler هماهنگ بماند.
- Dtos: BaseDto در namespace Common.Query.Dtos، با Id از نوع long و CreatedAt nullable؛ همه read modelها ملزم به ارث‌بری از آن نیستند.
- Pagination: PaginationParameters، PagedFilterResult، PagedFilterResultOfT، PageRequest و PagedResult در namespace Common.Query.Pagination.
- نوع generic و nongeneric نتیجه در فایل‌های جدا قرار دارند؛ پسوند OfT در نام فایل نسخه generic است، نام خود نوع PagedFilterResult<TData,TParameters> باقی می‌ماند.
- نام نوع، متد و عضو عمومی PascalCase، interface با I، پارامتر camelCase و فیلد خصوصی _camelCase باشد. namespace بلوکی و چهار فاصله را حفظ کن.
- نام Abstract صرفاً برای اعلام abstract بودن انتخاب نشود؛ نام باید نقش نوع را بیان کند. helper محاسباتی نامی داشته باشد که خروجی و اثرش روشن باشد.
- IQueryHandler از IRequestHandler ارث می‌برد؛ Handle را بدون نیاز دوباره اعلام نکن.

## قرارداد و صفحه‌بندی
- PaginationParameters فقط PageId با پیش‌فرض ۱ و Take با پیش‌فرض ۱۰ دارد؛ فیلترهای خاص فروشگاه در Shop.Query بمانند.
- PageRequest.CalculateOffset ورودی را اعتبارسنجی و offset را برمی‌گرداند؛ صفحه و اندازه مثبت، maximumTake مثبت، سقف اندازه و overflow کنترل شوند. سقف پیش‌فرض ۱۰۰ است؛ تغییر آن تغییر رفتار عمومی است.
- PagedFilterResult.SetPagination تعداد از قبل محاسبه‌شده را می‌گیرد و I/O ندارد. CountAsync، فیلتر، ترتیب پایدار و اجرای SQL در Shop.Query باشند. metadata تاریخی سقف ۱۰۰ را تحمیل نمی‌کند و اعتبار offset را با int.MaxValue می‌سنجد.
- EntityCount، CurrentPage، PageCount، StartPage، EndPage و Take برای صفر رکورد، آخرین صفحه و صفحه خارج محدوده قرارداد سازگار داشته باشند؛ در خطا تمام وضعیت قبلی حفظ شود.
- Data در PagedFilterResult<TData,TParameters> ابتدا خالی و FilterParams ابتدا نمونه معتبر است؛ assignment مقدار null رد شود. PagedQuery نیز null را در سازنده و setter نپذیرد.
- PagedResult<T> قرارداد ساده TotalCount/Items برای Queryهای جدید است؛ آن را با نتیجه تاریخی Data/EntityCount بدون بررسی مصرف‌کننده و serialization یکی نکن.
- نام فیلدهای serialized مانند PageId، Take، FilterParams و EntityCount بخشی از قراردادند. تغییر نام نوع یا متد C# نیز باید همراه اصلاح تمام مصرف‌کننده‌ها و گزارش سازگاری باشد.
- شمارش پیش از paging روی همان فیلتر و مالکیت انجام شود؛ metadata یا helper مشترک query و هویت را حدس نزند.
- نتیجه خالی، نبود جزئیات، خطای ورودی و خطای dependency معنای متفاوت دارند؛ null واقعی صریح مدل شود و با suppression پنهان نشود.
- DTO رفتار کسب‌وکار یا وراثت از Entity ندارد؛ مفهوم اختصاصی فروشگاه، timezone، واحد پول و policy امنیتی به Common منتقل نشوند.

## کیفیت و تست
- SRP، قرارداد کوچک و نام روشن حفظ شوند؛ abstraction، interface یا کلاس پایه برای اشتراک صوری اضافه نکن.
- خطای ورودی عمومی با exception استاندارد مناسب گزارش شود؛ exception سفارشی فقط برای خطای مستقل قابل واکنش و بدون تشخیص مبتنی بر متن پیام باشد.
- هر رفتار جدید یا اصلاح‌شده در Test/Test.Query/Common تست شود؛ assignment ساده DTO یا interface بی‌رفتار تست مستقل نمی‌خواهد.
- صفر، منفی، سقف، overflow، مضرب دقیق، صفحه خارج محدوده، حفظ وضعیت پس از شکست و عدم پذیرش null متناسب با تغییر تست شوند.
- تست جدید یا ویرایش‌شده بخش‌های //Arrange، //Acct و //Assert با همین املا داشته باشد.
- helper خالص بدون SQL تست شود؛ ترجمه predicate، CountAsync و SQL به تست یکپارچه مربوط‌اند. تست‌های LocalDB فقط با opt-in ریشه اجرا شوند.
- پروژه Test.Query به Shop.Query و برای fixtureهای یکپارچه به Shop.Application ارجاع دارد؛ پکیج mock جدید برای قرارداد ساده اضافه نکن.
- مرز assembly از نظر عدم وابستگی به EF/Dapper/HTTP و Domain بررسی شود؛ نام namespace به‌تنهایی تضمین معماری نیست.

## اجرا و گزارش
- متناسب با تغییر، از ریشه dotnet build KetabKhone.slnx --no-restore و dotnet test Test/Test.Query/Test.Query.csproj --no-restore اجرا شوند.
- در پایان diff/status، نام‌های تغییرکرده، اثر قرارداد، فرمان واقعی، تعداد موفق/ناموفق/skip و محدودیت محیط گزارش شوند. نتیجه اجرا‌نشده موفق اعلام نشود.
