// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

//Verwijderd alert binnen 3 seconden
document.addEventListener("DOMContentLoaded", function () {
    var alerts = document.querySelectorAll('.alert-success, .alert-danger');

    alerts.forEach(function (alert) {
        // 3 seconden (3000 milliseconden)
        setTimeout(function () {
            var bsAlert = new bootstrap.Alert(alert);
            bsAlert.close();
        }, 3000);
    });
});