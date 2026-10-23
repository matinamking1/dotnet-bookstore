# ساختار لایه Query

## مسئولیت و مسیرها
Query فقط DTO می‌خواند. نگاشت EF و اتصال Dapper در Infrastructure هستند؛ اجرای query اختصاصی در Shop.Query مجاز است. هیچ وابستگی به Shop.Application یا HTTP اضافه نشده است.

تمام حوزه‌ها با مسیر Domain هماهنگ‌اند. هر Query، Handler، DTO و helper نوع مستقل و فایل هم‌نام دارد. namespace دقیقاً از مسیر ساخته می‌شود.

```text
<Area>/<Feature>/
    Index/
        Get...Query.cs
        Get...QueryHandler.cs
        DTOs/               خروجی اختصاصی فهرست
        Filters/            فیلتر اختصاصی، در صورت وجود
    Show/
        Get...ByIdQuery.cs
        Get...ByIdQueryHandler.cs
        DTOs/               خروجی اختصاصی جزئیات
    Shared/
        DTOs/               قرارداد مشترک واقعی بین چند عملیات
        Mappers/            mapper مشترک خالص، در صورت نیاز
```

عملیات وابسته تو‌در‌تو هستند: Categories/Children/Index، Listings/Books/Index، Listings/Sellers/Index، Sellers/Profile/Show و Wishlists/Matches/Index. Wallets/Show مانده و یک صفحه گردش را برمی‌گرداند و قرارداد اختصاصی مالی خود را حفظ می‌کند. Reviews و Orders metadata تاریخی فیلتر را حفظ می‌کنند؛ فهرست‌های ساده از PagedResult<T> استفاده می‌کنند.

## تغییر نام قراردادهای C#
- GetListCategoryQuery → GetCategoriesQuery
- GetByIdCategoryQuery → GetCategoryByIdQuery
- GetByParentIdCategoryQuery → GetChildCategoriesQuery
- GetByFilterCommentQuery → GetCommentsQuery
- GetByIdCommentQuery → GetCommentByIdQuery
- GetOrderByFilterQuery → GetOrdersQuery

Handlerها نیز نام متناظر گرفته‌اند. مصرف‌کننده‌ها و تست‌های مخزن به namespace جدید منتقل شده‌اند. این جابه‌جایی، سازگاری نام نوع C# برای مصرف‌کننده بیرونی را تغییر می‌دهد؛ نام فیلدها، enumها، پیش‌فرض‌ها و شکل JSON پاسخ‌های قبلی حفظ شده‌اند. WishlistMatchesResult با PagedResult<WishlistMatchDto> جایگزین شده؛ TotalCount و Items حفظ شده‌اند.

## انتخاب EF و Dapper
- فیلترها، JOINها و projectionهای روشن و قابل ترجمه با EF باقی مانده‌اند؛ صرف تفکیک فایل‌ها دلیل تبدیل به Dapper نیست.
- Show نویسنده و کتاب، گردش Wallet و Show نقش با Dapper خوانده می‌شوند. Show نقش دو نتیجه برای نقش و مجوزهای مرتب‌شده می‌خواند و کنترل مدیریتی پیش از اتصال انجام می‌شود.
- SQL پارامتری، نام جدول از DatabaseTables، CancellationToken روی CommandDefinition و آزادسازی connection/GridReader الزامی‌اند. چند SELECT به معنی snapshot تراکنشی نیست؛ Wallet سیاست تراکنش موجود خود را حفظ کرده است.
- Queryهای شخصی کنترل مالکیت و Queryهای مدیریتی کنترل مجوز خود را حفظ می‌کنند؛ DTO یا serialization جای مجوز نیست.
- شمارش و paging در SQL بمانند. فهرست‌های ساده از ReadPaging با ترتیب پایدار و حذف SQL غیرضروری صفحه خالی استفاده می‌کنند.
- index، migration و schema در این بازآرایی تغییر نکرده‌اند. انتخاب EF یا Dapper تضمین سرعت بیشتر نیست؛ ترجمه SQL، رفتار و تعداد فرمان با تست بررسی شوند.

## تست
تست‌های قبلی Integration و Common حفظ و مصرف‌کننده‌های آن‌ها اصلاح شده‌اند. تست‌های جدید مطابق مسیر حوزه و عملیات قرار می‌گیرند. نمایش نقش با داده بدون مجوز، چند مجوز و نتیجه پیدا‌نشده با SQL موقت بررسی می‌شود؛ کنترل دسترسی و لغو از مسیر dispatch نیز در تست‌های مشترک پوشش داده می‌شوند.
