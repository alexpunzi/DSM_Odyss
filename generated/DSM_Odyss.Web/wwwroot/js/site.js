// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Muestra los toasts (mensajes breves de confirmación) que el servidor haya dejado en la página.
document.addEventListener("DOMContentLoaded", function () {
    if (!window.bootstrap) return;
    document.querySelectorAll(".odyss-toast").forEach(function (el) {
        bootstrap.Toast.getOrCreateInstance(el).show();
    });
});
