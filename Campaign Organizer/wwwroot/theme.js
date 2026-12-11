
window.campaignTheme = {
    get: function () {
        return localStorage.getItem("campaign-organizer-theme") || "dark";
    },

    set: function (theme) {
        document.documentElement.setAttribute("data-theme", theme);
        localStorage.setItem("campaign-organizer-theme", theme);
    }
};

(function () {
    const savedTheme =
        localStorage.getItem("campaign-organizer-theme") || "dark";

    document.documentElement.setAttribute("data-theme", savedTheme);
})();
