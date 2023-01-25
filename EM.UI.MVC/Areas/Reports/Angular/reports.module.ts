module Reports {
    export const reportsModule = angular.module("reports",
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
            "ui.grid",
            "userprofile",
            "angular-confirm",
            "ngSanitize",
            "ngCsv"
        ]);

    $(() => {
        angular.bootstrap(document.getElementById("reports"), ["reports"]);
    });
}
