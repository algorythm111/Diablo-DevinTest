(function () {
    angular.module("settings.company",
        [
            "tokenmgmt",
            "gateway",
            "ngResource",
            "ngAnimate",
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
            "userprofile",
            "angular-confirm",
        ]);

    angular.element(document)
        .ready(function () {
            angular.bootstrap(document.getElementById("settings.company"), ["settings.company"]);
        });
})();