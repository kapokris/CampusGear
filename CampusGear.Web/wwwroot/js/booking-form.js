
document.addEventListener("DOMContentLoaded", function () {
    const bookingForm = document.getElementById("bookingForm");

    if (!bookingForm) {
        return;
    }

    const startDateInput = bookingForm.querySelector("#StartDate");
    const durationInput = bookingForm.querySelector("#Duration");

    const summaryStartDate = document.getElementById("summaryStartDate");
    const summaryDuration = document.getElementById("summaryDuration");
    const summaryReturnDate = document.getElementById("summaryReturnDate");

    if (!startDateInput ||
        !durationInput ||
        !summaryStartDate ||
        !summaryDuration ||
        !summaryReturnDate) {
        return;
    }

    const dateFormatter = new Intl.DateTimeFormat("en-CA", {
        year: "numeric",
        month: "short",
        day: "numeric",
        timeZone: "UTC"
    });

    function parseDate(value) {
        if (!value) {
            return null;
        }

        const date = new Date(value + "T00:00:00Z");

        return Number.isNaN(date.getTime()) ? null : date;
    }

    function updateBookingSummary() {
        const startDate = parseDate(startDateInput.value);
        const duration = Number(durationInput.value);

        const validDuration =
            Number.isInteger(duration) &&
            duration >= 1 &&
            duration <= 4;

        const validStartDate =
            startDate !== null &&
            startDateInput.validity.valid;

        summaryStartDate.textContent = validStartDate
            ? dateFormatter.format(startDate)
            : "Not selected";

        summaryDuration.textContent = validDuration
            ? `${duration} ${duration === 1 ? "week" : "weeks"}`
            : "Not selected";

        if (!validStartDate || !validDuration) {
            summaryReturnDate.textContent = "Select your booking dates";
            return;
        }

        const returnDate = new Date(startDate.getTime());

        returnDate.setUTCDate(
            returnDate.getUTCDate() + duration * 7
        );

        summaryReturnDate.textContent =
            dateFormatter.format(returnDate);
    }

    startDateInput.addEventListener("input", updateBookingSummary);
    startDateInput.addEventListener("change", updateBookingSummary);

    durationInput.addEventListener("change", updateBookingSummary);

    updateBookingSummary();
});