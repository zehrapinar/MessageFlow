document.addEventListener(
    "DOMContentLoaded",
    function () {

        /* =====================================
           MOBILE MENU
        ===================================== */

        const menuButton =
            document.getElementById(
                "landingMenuButton"
            );

        const mobileNav =
            document.getElementById(
                "landingMobileNav"
            );


        menuButton?.addEventListener(
            "click",
            function () {

                mobileNav?.classList.toggle(
                    "show"
                );

                const icon =
                    this.querySelector("i");

                if (!icon)
                    return;


                icon.className =
                    mobileNav.classList.contains("show")
                        ? "bi bi-x-lg"
                        : "bi bi-list";

            }
        );


        mobileNav
            ?.querySelectorAll("a")
            .forEach(link => {

                link.addEventListener(
                    "click",
                    function () {

                        mobileNav
                            .classList
                            .remove("show");


                        const icon =
                            menuButton
                                ?.querySelector("i");


                        if (icon) {
                            icon.className =
                                "bi bi-list";
                        }

                    }
                );

            });



        /* =====================================
           SCROLL REVEAL
        ===================================== */

        const revealElements =
            document.querySelectorAll(
                ".reveal"
            );


        const observer =
            new IntersectionObserver(
                entries => {

                    entries.forEach(
                        entry => {

                            if (!entry.isIntersecting)
                                return;


                            entry.target
                                .classList
                                .add("visible");


                            observer.unobserve(
                                entry.target
                            );

                        }
                    );

                },
                {
                    threshold: 0.13,

                    rootMargin:
                        "0px 0px -35px 0px"
                }
            );


        revealElements.forEach(
            element => {

                observer.observe(
                    element
                );

            }
        );



        /* =====================================
           HEADER SHADOW
        ===================================== */

        const header =
            document.querySelector(
                ".landing-header"
            );


        function updateHeader() {

            if (!header)
                return;


            if (window.scrollY > 20) {

                header.style.boxShadow =
                    "0 6px 22px rgba(23, 57, 43, 0.06)";

            }
            else {

                header.style.boxShadow =
                    "none";

            }

        }


        updateHeader();


        window.addEventListener(
            "scroll",
            updateHeader,
            {
                passive: true
            }
        );

    }
);