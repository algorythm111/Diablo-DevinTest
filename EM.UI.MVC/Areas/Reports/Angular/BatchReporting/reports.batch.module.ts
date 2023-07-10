module reports {
    export const batchReportsModule = angular.module("reports.batch",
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
            "userprofile",
            "ngAria",
            "util",
            "checklist-model",
            "jcs-autoValidate",
            "uic",
            "ui.grid",
            "userprofile",
            "angular-confirm",
            "ngSanitize",
            "ngCsv",
            "reports"
        ]
    );

    $(() => {
        angular.bootstrap(document.getElementById("reports.batch"), ["reports.batch"]);
    });
}
