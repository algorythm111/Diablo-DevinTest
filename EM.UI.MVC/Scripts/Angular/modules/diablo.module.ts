(() => {
    angular.module("diablo",
        [
            "tokenmgmt", "gateway", "ngResource", "ngAnimate", "treasure-overlay-spinner", "ui.router",
            "ui.bootstrap", "ngStorage", "account", "ngAria", "util", "checklist-model", "jcs-autoValidate",
            "ui.grid", "uic", "nvd3", "tour", "userprofile"
        ]
    ).config([
        "$locationProvider",
        ($locationProvider: ng.ILocationProvider) => {
            console.log(`diablo module`);
            console.log(`diablo hashPrefix = ${$locationProvider.hashPrefix()}`);
            console.log(`diablo  html5Mode = ${$locationProvider.html5Mode()}`);
            $locationProvider.hashPrefix("");
        }
    ]);

    angular.element(document)
        .ready(() => {
            angular.bootstrap(document.getElementsByTagName("body").item(0), ["diablo"]);
        });
})();
