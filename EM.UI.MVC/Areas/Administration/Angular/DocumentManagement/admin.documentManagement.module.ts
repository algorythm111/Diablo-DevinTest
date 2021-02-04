(function () {
    angular.module("admin.documentManagement",
        [
            "gateway",
            "ngResource",
            "ui.router",
            "ui.bootstrap",
            "ngStorage",
            "account",
            "ngAria",
            "util",
            "jcs-autoValidate",
            "uic",
            "userprofile",
            "angular-confirm",
            "ui.sortable",
            "settings.company.contacts",
            "admin.documentManagement.selectorDirectives",
            "admin.documentManagement.documentPackages",
            "settings.utilities.lookups.services",
            "admin.part.services",
            "admin.documentManagement.documentEnvelopes",
            "treasure-overlay-spinner",
            "admin.transactions.services",
            "admin.grants.services",
            "admin.documentManagement.listDirectives"
        ]);

    angular.element(document).ready(function () {
        angular.bootstrap(document.getElementById("admin.documentManagement"), ["admin.documentManagement"]);
    });
})();