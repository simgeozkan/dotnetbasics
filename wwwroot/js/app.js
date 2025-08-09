"use strict";
document.addEventListener("DOMContentLoaded", () => {
    const detailsButton = document.querySelector(".btn-secondary");
    if (detailsButton) {
        detailsButton.addEventListener("click", (e) => {
            e.preventDefault(); // sayfa yenilenmesini önle
            alert("Butona tıklandı! Burada Ajax veya popup açabilirsin.");
            // Ajax isteği yapmak veya başka frontend işlemi burada
        });
    }
});
