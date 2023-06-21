module Reports {
    export const reportsBuilderModule = angular.module("reports.builder",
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
            "ngSanitize"
        ]
    );

    $(() => {
        angular.bootstrap(document.getElementById("reports.builder"), ["reports.builder"])
    });
}
