// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// 1. Verwijder alerts automatisch binnen 3 seconden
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


document.addEventListener("DOMContentLoaded", function () {
    var header = document.querySelector(".casa-header");
    var body = document.body;
    var heroSection = document.querySelector(".hero-section");

    if (heroSection) {

        if (header) {
            header.classList.add("header-transparent");
        }

        if (body) {
            body.classList.add("home-body");
        }

        window.addEventListener("scroll", function () {
            if (header) {
                if (window.scrollY > 50) {
                    header.classList.remove("header-transparent");
                } else {
                    header.classList.add("header-transparent");
                }
            }
        });
    }
});