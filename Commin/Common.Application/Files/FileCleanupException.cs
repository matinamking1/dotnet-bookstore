namespace Common.Application.Files
{
    public sealed class FileCleanupException : Exception
    {
        public bool DataWasSaved => true;
        public FileCleanupException(Exception innerException)
            : base("داده ذخیره شد؛ پاک‌سازی فایل قبلی نیازمند پیگیری است", innerException) { }
    }
}
