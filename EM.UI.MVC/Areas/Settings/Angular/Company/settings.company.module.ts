module Settings {
    export const settingsModule = angular.module("settings.company",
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
            "settings.company.contacts"
        ]
    );
}

(() => {
    angular.element(document)
        .ready(() => {
            angular.bootstrap(document.getElementById("settings.company"), ["settings.company"]);
        });
})();
