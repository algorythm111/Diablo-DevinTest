(() => {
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
                "settings.company.contacts"
            ])
        .config([
            "$locationProvider", ($locationProvider: ng.ILocationProvider) => {
                console.log(`settings.company module`);
                console.log(`settings.company hashPrefix = ${$locationProvider.hashPrefix()}`);
                console.log(`settings.company  html5Mode = ${$locationProvider.html5Mode()}`);
                $locationProvider.hashPrefix("");
            }
        ]);

    angular.element(document)
        .ready(function() {
            angular.bootstrap(document.getElementById("settings.company"), ["settings.company"]);
        });
})();
