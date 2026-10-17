# مدل نویسنده

Author در Catalog/Authors یک Aggregate مستقل است. نام نمایشی هویت نیست؛ نویسندگان هم‌نام مجازند. شناسه پایدار و slug یکتا دارد و بیوگرافی اختیاری است. نسخه رقابت با هر Edit افزایش می‌یابد. Root کتاب فقط مجموعه شناسه نویسندگان خود را تغییر می‌دهد؛ تغییر نام یا بیوگرافی نویسنده به ویرایش کتاب‌ها نیاز ندارد.

```mermaid
erDiagram
    Authors ||--o{ BookAuthors : referenced_by
    Books ||--o{ BookAuthors : owns
    Authors {
        bigint Id PK
        string Name
        string Slug UK
        string Biography
        bigint Version
    }
    Books {
        bigint Id PK
    }
    BookAuthors {
        bigint BookId PK,FK
        bigint AuthorId PK,FK
    }
```

## مرزها و قواعد

- Author از AggregateRoot ارث می‌برد. BookAuthor پیشین به‌عنوان Value Object حذف شد؛ کلاس هم‌نام جدید Entity ارتباطی با کلید ترکیبی است و در پوشه Books قرار دارد. هیچ نام یا بیوگرافی در این ارتباط کپی نمی‌شود.
- SetAuthors یک فهرست غیرخالی از شناسه‌های مثبت و غیرتکراری می‌گیرد؛ ورودی کپی و همه شروط پیش از تغییر بررسی می‌شوند. ارتباط‌های موجود حفظ می‌شوند تا جایگزینی مجموعه tracked در EF برای کلید یکسان مشکل ایجاد نکند.
- Application وجود شناسه‌های نویسنده را پیش از تغییر کتاب/آپلود بررسی می‌کند. FK پایگاه داده صحت نهایی وجود نویسنده را تضمین می‌کند. حذف Book فقط ارتباط‌هایش را cascade می‌کند؛ حذف Author متصل Restrict است. حذف/ادغام نویسنده هنوز use case ندارد.
- نام تا 200، slug تا 200 و بیوگرافی اختیاری تا 20000 نویسه است. null بیوگرافی به معنی نداشتن/حذف بیوگرافی است؛ متن خالی ورودی معتبر نیست. ویرایش شکست‌خورده نام، slug، بیوگرافی و Version را تغییر نمی‌دهد.
- کلید مرکب (BookId, AuthorId) ارتباط تکراری را رد می‌کند؛ index روی AuthorId برای کتاب‌های یک نویسنده است. index یکتای slug مکمل بررسی Domain Service است. روی Name عمداً unique index وجود ندارد.

## قراردادهای استفاده

- CreateAuthorCommand(Name, Slug, Biography) شناسه نویسنده ایجادشده را برمی‌گرداند؛ EditAuthorCommand(AuthorId, Name, Slug, Biography) پروفایل را تغییر می‌دهد. میزبان باید دسترسی مدیریتی را اعمال کند.
- فرمان‌های تاریخی CreateProductCommand و EditProductCommand اکنون AuthorIds می‌گیرند؛ ارسال نام نویسنده به آن‌ها دیگر معتبر نیست. نویسنده ابتدا باید ایجاد شود.
- BookDetailsDto.Authors به فهرست BookAuthorDto(Id, Name, Slug) تغییر کرده است؛ مشتری از Id/Slug برای لینک پروفایل استفاده کند.
- GetAuthorsQuery فهرست قابل جست‌وجو و صفحه‌بندی، GetAuthorByIdQuery پروفایل و تعداد کتاب‌ها، GetAuthorBooksQuery کتاب‌های صفحه‌بندی‌شده را می‌خوانند. صفحه‌بندی و ترتیب پایدار در SQL اجرا می‌شوند.
- مقاله، مسیر HTTP و صفحه UI نویسنده هنوز در این تغییر ساخته نشده‌اند. مقاله آینده می‌تواند با AuthorId به این هویت متصل شود؛ مجموعه مقاله یا تمام کتاب‌ها به Aggregate نویسنده بارگذاری نمی‌شود.

## انتقال داده

migration جدید IntroduceAuthorAggregate و SQL کامل Bookstore.sql برای مدل جدید تولید شده‌اند؛ migrationهای قبلی حفظ شده‌اند. وجود creditهای نام قدیمی با خطای 51003 متوقف می‌شود تا افراد هم‌نام به‌صورت حدسی ادغام نشوند. rollback در حضور Author با خطای 51004 متوقف می‌شود تا پروفایل‌ها حذف نشوند. روی دیتابیس واقعی کاربر چیزی اجرا نشده است؛ تست‌ها فقط دیتابیس‌های موقت خود را می‌سازند.
