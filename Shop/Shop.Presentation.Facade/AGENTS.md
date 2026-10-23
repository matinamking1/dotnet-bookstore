# قواعد Presentation Facade

- راهنمای ریشه را رعایت کن. هر حوزه مطابق Domain پوشه مستقل، interface صریح `I<Aggregate>Facade`، پیاده‌سازی internal sealed و پوشه Requests دارد؛ هر نوع فایل جدا دارد.
- API فقط interface اختصاصی Facade را مصرف کند. متد عمومی Send یا ورودی آزاد Command/Query در Facade نساز؛ هر use case ورودی، خروجی و CancellationToken مشخص داشته باشد.
- Facade adapter مرز HTTP است: IFormFile را با FormFileAdapter تبدیل کند، هویت را از ICurrentActor بگیرد و به Application/Query dispatch کند. EF، SQL، hash، token generation و invariant بیزنس اینجا پیاده نشوند.
- UserId و SellerId خود کاربر از body/query دریافت نشوند؛ شناسه منبع هدف در route با مالکیت و مجوز همان use case کنترل شود. متدهای مدیریتی RequirePermission مشخص داشته باشند؛ داشتن یک مجوز به معنی مدیر کل نیست.
- سمت Query نیز QueryAccess برقرار بماند. permission روی endpoint جای بررسی مالکیت در مسیر نوشتن را نمی‌گیرد.
- نام فایل عکس عرضه پیش از Command با IFileOwnershipStore در همان area و همان کاربر بررسی شود. وضعیت تأیید فروشنده، شارژ تأییدشده و مجوزها از ورودی خود کاربر پذیرفته نشوند.
- mapping ساده ورودی HTTP به Command اینجاست؛ guard و validation Application حفظ شوند. CancellationToken بدون جایگزینی منتقل شود.
- رمز، token و اطلاعات خصوصی در ToString، log یا exception response افشا نشوند. پاسخ Login/Refresh تنها محل خروج token خام است.
- registration و password change حداقل ۱۲ و حداکثر ۳۰ کاراکتر دارند؛ محدودیت فعلی Domain/Application را بدون مهاجرت قرارداد تغییر نده.
- در FacadeBootstrapper ثبت هر interface را کامل کن. برای هویت، منع دسترسی، mapping و انتقال cancellation تست در Test.Presentation.Facade بنویس؛ سه کامنت Arrange/Acct/Assert دقیق الزامی‌اند.
