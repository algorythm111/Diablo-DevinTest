(() => {
    angular.module("nav", 
        [
            "tokenmgmt", "gateway", "ngResource", "ngAnimate", "treasure-overlay-spinner", 
            "ui.router", "ui.bootstrap", "ngStorage", "account", "ngAria", "util", 
            "checklist-model", "jcs-autoValidate", "ui.grid", "uic", "nvd3", "tour", "userprofile"
        ]
    ).config(["$locationProvider", ($locationProvider: ng.ILocationProvider) => {
            console.log(`nav module`);
            console.log(`nav hashPrefix = ${$locationProvider.hashPrefix()}`);
            $locationProvider.hashPrefix("");
            console.log(`nav hashPrefix = ${$locationProvider.hashPrefix()}`);
            console.log(`nav  html5Mode`, $locationProvider.html5Mode());
        }]
    );
    angular.element(document)
        .ready(() => {
            angular.bootstrap(document.getElementById("nav"), ["nav"]);
        });
})();

