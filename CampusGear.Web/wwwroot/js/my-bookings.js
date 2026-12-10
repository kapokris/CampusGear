document.addEventListener("DOMContentLoaded", function () {
    "use strict";

    const bookingList = document.getElementById("bookingList");
    const searchInput = document.getElementById("bookingSearch");
    const resultsSummary = document.getElementById("bookingResults");
    const noResults = document.getElementById("bookingNoResults");
    const clearFilters = document.getElementById("clearBookingFilters");

    // No booking controls are rendered when the API fails
    // or when the student has no bookings.
    if (!bookingList || !searchInput || !resultsSummary || !noResults) {
        return;
    }

    const cards = Array.from(
        bookingList.querySelectorAll(".cg-booking-card")
    );

    const filterButtons = Array.from(
        document.querySelectorAll("[data-booking-filter]")
    );

    let activeStatus = "all";

    function applyFilters() {
        const query = searchInput.value
            .trim()
            .toLowerCase();

        let visibleCount = 0;

        cards.forEach(function (card) {
            const status = card.dataset.bookingStatus || "";

            const name = (card.dataset.bookingName || "")
                .toLowerCase();

            const id = card.dataset.bookingId || "";

            const matchesStatus =
                activeStatus === "all" ||
                status === activeStatus;

            const matchesSearch =
                query === "" ||
                name.includes(query) ||
                id.includes(query) ||
                ("#" + id).includes(query);

            const isVisible = matchesStatus && matchesSearch;

            card.hidden = !isVisible;

            if (isVisible) {
                visibleCount++;
            }
        });

        resultsSummary.textContent =
            `Showing ${visibleCount} of ${cards.length} bookings`;

        noResults.hidden = visibleCount !== 0;
        bookingList.hidden = visibleCount === 0;
    }

    function setActiveFilter(status) {
        activeStatus = status;

        filterButtons.forEach(function (button) {
            const isActive =
                button.dataset.bookingFilter === status;

            button.classList.toggle("active", isActive);

            button.setAttribute(
                "aria-pressed",
                String(isActive)
            );
        });

        applyFilters();
    }

    filterButtons.forEach(function (button) {
        button.addEventListener("click", function () {
            setActiveFilter(button.dataset.bookingFilter);
        });
    });

    searchInput.addEventListener("input", applyFilters);

    if (clearFilters) {
        clearFilters.addEventListener("click", function () {
            searchInput.value = "";
            setActiveFilter("all");
            searchInput.focus();
        });
    }

    applyFilters();
});