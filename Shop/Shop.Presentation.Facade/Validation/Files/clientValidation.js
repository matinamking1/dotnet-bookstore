/* Optional jQuery adapters; server-side content validation is authoritative. */
(function ($) {
    function file(element) { return element.files && element.files.length ? element.files[0] : null; }
    function extension(name) { return name.slice(name.lastIndexOf(".") + 1).toLowerCase(); }
    $.validator.addMethod("maximumfilesize", function (_, element, bytes) {
        var upload = file(element);
        return !upload || upload.size <= Number(bytes);
    });
    $.validator.addMethod("fileextension", function (_, element, allowed) {
        var upload = file(element);
        return !upload || extension(upload.name) === allowed.toLowerCase();
    });
    $.validator.addMethod("imagefilename", function (_, element) {
        var upload = file(element);
        return !upload || ["png", "jpg", "jpeg", "bmp", "gif", "tif", "tiff"].indexOf(extension(upload.name)) >= 0;
    });
    $.validator.unobtrusive.adapters.addSingleVal("maximumfilesize", "bytes");
    $.validator.unobtrusive.adapters.addSingleVal("fileextension", "extension");
    $.validator.unobtrusive.adapters.addBool("imagefilename");
})(jQuery);
