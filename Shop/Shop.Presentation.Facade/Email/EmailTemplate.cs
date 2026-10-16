using System.Net;

namespace Shop.Presentation.Facade.Email
{
    public static class EmailTemplate
    {
        // Accept plain text only; rich HTML needs a separate, explicitly sanitized rendering path.
        public static string BuildView(this string body)
        {
            ArgumentNullException.ThrowIfNull(body);
            var text = WebUtility.HtmlEncode(body).Replace("\r\n", "\n").Replace("\n", "<br />");
            return $"<!doctype html><html lang=\"fa\" dir=\"rtl\"><body><div>{text}</div></body></html>";
        }
    }
}
