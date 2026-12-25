// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.
document.addEventListener("DOMContentLoaded", () => {
    const cultureSelect = document.getElementById("culture-select");
    if (cultureSelect && cultureSelect.form) {
        cultureSelect.addEventListener("change", () => {
            cultureSelect.form.submit();
        });
    }
});