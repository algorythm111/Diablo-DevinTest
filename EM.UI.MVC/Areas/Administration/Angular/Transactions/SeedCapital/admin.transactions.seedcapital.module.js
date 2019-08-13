(function() {
    "use strict";

    /**
     * Determines if two string values are equal ignoring case and any leading or trailing whitespace.
     * @param {string} value the value to compare.
     * @returns {boolean} true if the values are equal; otherwise, false.
     */
    String.prototype.equalsIgnoreCase = function(value) {
        if (typeof this !== "undefined" && this !== null && typeof value === "string") {
            return this.toString().trim().toLowerCase() === value.trim().toLowerCase();
        }
        return this === value;
    };

    angular.module("admin.transactions.seedcapital",
        [
            "ngAnimate",
            "ngAria",
            "ngResource",
            "ngStorage",
            "account",
            "angular-confirm",
            "checklist-model",
            "gateway",
            "jcs-autoValidate",
            "tokenmgmt",
            "treasure-overlay-spinner",
            "ui.bootstrap",
            "ui.router",
            "uic",
            "userprofile",
            "util"
        ]);

    angular.element(document).ready(function() {
        angular.bootstrap(document.getElementById("admin.transactions.seedcapital"), 
            ["admin.transactions.seedcapital"]);
    });
})();
