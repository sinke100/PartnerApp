// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
(function () {
    $(document).on('submit', 'form.needs-validation', function () {
        var form = this;
        setTimeout(function () {
            $(form).find('.input-validation-error').addClass('is-invalid');
            $(form).find('.field-validation-error').addClass('invalid-feedback').show();
        }, 0);
    });
})();
