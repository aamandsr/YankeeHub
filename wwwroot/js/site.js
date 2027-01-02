(() => {
    const navigation = document.querySelector("#main-navigation");
    const navToggle = document.querySelector(".nav-toggle");

    if (navigation && navToggle) {
        const mobileNavigation = window.matchMedia("(max-width: 760px)");
        const updateNavigation = () => {
            navigation.hidden = mobileNavigation.matches && navToggle.getAttribute("aria-expanded") !== "true";
        };

        navToggle.addEventListener("click", () => {
            const expanded = navToggle.getAttribute("aria-expanded") === "true";
            navToggle.setAttribute("aria-expanded", String(!expanded));
            updateNavigation();
        });

        mobileNavigation.addEventListener("change", updateNavigation);
        updateNavigation();
    }

    const normalize = (value) => value
        .toLocaleLowerCase("pt-BR")
        .normalize("NFD")
        .replace(/[\u0300-\u036f]/g, "");

    document.querySelectorAll("[data-filter-input]").forEach((input) => {
        const list = input.closest("form")?.nextElementSibling?.matches("[data-filter-list]")
            ? input.closest("form").nextElementSibling
            : document.querySelector("[data-filter-list]");

        if (!list) return;

        const items = Array.from(list.querySelectorAll("[data-filter-item]"));
        const noResults = list.querySelector("[data-no-results]");

        input.addEventListener("input", () => {
            const query = normalize(input.value.trim());
            let visibleCount = 0;

            items.forEach((item) => {
                const matches = normalize(item.dataset.search || "").includes(query);
                item.hidden = !matches;
                if (matches) visibleCount += 1;
            });

            if (noResults) noResults.hidden = visibleCount > 0;
        });
    });

    document.querySelectorAll("form[data-confirm]").forEach((form) => {
        form.addEventListener("submit", (event) => {
            if (!window.confirm(form.dataset.confirm)) {
                event.preventDefault();
            }
        });
    });
})();
