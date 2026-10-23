# قواعد EndPoints و میزبان API

- قواعد ریشه و docs/API.md مبنا هستند. Shop.Api میزبان و Shop.Config composition root است؛ Controllerها بر اساس حوزه Domain پوشه‌بندی شوند.
- Controller فقط interface اختصاصی Facade را مصرف کند؛ ISender، Repository، ShopContext، Dapper و منطق بیزنس وارد Controller نشوند. هر نوع عمومی فایل جدا داشته باشد.
- routeها زیر /api/v1 و اسم منابع جمع باشند. از HTTP verb درست، route constraint، DTO ورودی صریح، cancellation و status معنادار استفاده کن. نتیجه پیدا‌نشدن 404، خطای ورودی 400، بدون هویت 401، مجوز ناکافی 403 و conflict ذخیره 409 باشد.
- fallback policy احراز هویت باقی بماند؛ endpoint عمومی حتماً AllowAnonymous صریح و endpoint مدیریتی policy دقیق Permission داشته باشد. تست انعکاسی AuthorizationCoverageTests باید endpointهای جدید را پوشش دهد.
- Access Token از نوع JWT با امضای RS256 و refresh از نوع opaque است؛ کنترل نشست سمت سرور برای ابطال فوری حفظ می‌شود. امضا، الگوریتم مجاز، issuer، audience، نوع at+jwt، nbf/exp و شناسه‌های sub/sid/jti باید پیش از اعتماد بررسی شوند. کلید خصوصی فقط از secret store و یکسان بین instanceها تأمین شود. token فقط از Authorization header، refresh فقط از body دریافت شود؛ querystring، cookie و log محل token نیستند. secret خام در DB ذخیره نشود.
- refresh یکبارمصرف، چرخش اتمیک، تشخیص replay و ابطال خانواده حفظ شوند؛ logout/current، logout/all و تغییر رمز باید دسترسی نشست را قطع کنند. اعتبار نقش از DB خوانده شود.
- UserId و SellerId خود کاربر فقط از CurrentActor باشند؛ RequirePermission در Facade نیز اجرا شود. عملیات پرداخت و انقضای رزرو عمومی نشوند؛ adapter پرداخت واقعی الزامی است، stub موفق نساز.
- HTTPS، proxy allowlist، CORS صریح بدون wildcard، rate limit، timeout، محدودیت body و JSON، headerهای امنیتی و ProblemDetails بدون جزئیات داخلی حفظ شوند. X-Forwarded-* از proxy نامطمئن پذیرفته نشود.
- تصاویر عمومی فقط از wwwroot/images با پسوند مجاز تصویر سرو شوند؛ SVG، HTML، directory listing، ServeUnknownFileTypes و static root عمومی ممنوع‌اند. ورودی تصویر از مسیر validator و storage عبور کند.
- secret در appsettings و sample قرار نگیرد. پیکربندی ضروری در startup بررسی شود؛ خودکار migration، ساخت مدیر اولیه با رمز ثابت یا اتصال تست به DB واقعی ممنوع است.
- OpenAPI فقط Development و با مجوز ManageRoles ارائه شود. برای تست از WebApplicationFactory و adapter تستی مستقل استفاده کن؛ fake وارد برنامه نشود.
- راهنمای راه‌اندازی، فهرست routeها و اثر migration را با تغییر API به‌روز کن. امنیت کامل را بدون بررسی deployment/provider ادعا نکن.
