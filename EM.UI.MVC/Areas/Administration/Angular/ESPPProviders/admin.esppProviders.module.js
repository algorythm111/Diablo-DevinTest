(function () {
    angular.module("admin.esppProviders",
        [
            "tokenmgmt",
            "gateway",
            "ngResource",
            "ngAnimate",
            "ngTouch",
            "treasure-overlay-spinner",
            "ui.router",
            "ui.bootstrap",
            "ngStorage",
            "account",
            "ngAria",
            "util",
            "checklist-model",
            "jcs-autoValidate",
            "uic",
            "ui.grid",
            "ui.grid.grouping",
            "ui.grid.resizeColumns",
            "ui.grid.autoResize",
            "ui.grid.selection",
            "userprofile",
            "angular-confirm",
            "ngMaterial",
            "md.time.picker"
        ]);

    angular.element(document).ready(function () {
        angular.bootstrap(document.getElementById("admin.esppProviders"), ["admin.esppProviders"]);
    });
})();