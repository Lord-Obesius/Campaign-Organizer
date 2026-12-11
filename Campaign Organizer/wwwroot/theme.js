
window.campaignTheme = {
    get: function () {
        return localStorage.getItem("campaign-organizer-theme") || "dark";
    },

    set: function (theme) {
        document.documentElement.setAttribute("data-theme", theme);
        localStorage.setItem("campaign-organizer-theme", theme);
    }
};

window.campaignTextareas = {
    resize: function (textarea) {
        textarea.style.height = "auto";
        textarea.style.height = textarea.scrollHeight + "px";
    },

    resizeAll: function () {
        document.querySelectorAll("textarea.form-control").forEach(textarea => {
            this.resize(textarea);
        });
    },

    initialize: function () {
        // Size all existing textareas when the page first loads.
        this.resizeAll();

        // Automatically resize when the user types or pastes text.
        document.addEventListener("input", event => {
            if (event.target.matches("textarea.form-control")) {
                this.resize(event.target);
            }
        });

        // Recalculate heights if the browser window changes size.
        window.addEventListener("resize", () => {
            this.resizeAll();
        });
    }
};

(function () {
    const savedTheme =
        localStorage.getItem("campaign-organizer-theme") || "dark";

    document.documentElement.setAttribute("data-theme", savedTheme);
})();
