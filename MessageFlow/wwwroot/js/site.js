// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.addEventListener("DOMContentLoaded", function () {

    const sidebar =
        document.getElementById("messageFlowSidebar");

    const overlay =
        document.getElementById("sidebarOverlay");

    const openButton =
        document.getElementById("sidebarOpenButton");

    const closeButton =
        document.getElementById("sidebarCloseButton");


    function openSidebar() {

        if (!sidebar || !overlay) return;

        sidebar.classList.add("open");
        overlay.classList.add("show");

        document.body.style.overflow = "hidden";

    }


    function closeSidebar() {

        if (!sidebar || !overlay) return;

        sidebar.classList.remove("open");
        overlay.classList.remove("show");

        document.body.style.overflow = "";

    }


    if (openButton) {
        openButton.addEventListener(
            "click",
            openSidebar
        );
    }


    if (closeButton) {
        closeButton.addEventListener(
            "click",
            closeSidebar
        );
    }


    if (overlay) {
        overlay.addEventListener(
            "click",
            closeSidebar
        );
    }


    document.addEventListener(
        "keydown",
        function (event) {

            if (event.key === "Escape") {
                closeSidebar();
            }

        }
    );


    window.addEventListener(
        "resize",
        function () {

            if (window.innerWidth > 850) {
                closeSidebar();
            }

        }
    );

});