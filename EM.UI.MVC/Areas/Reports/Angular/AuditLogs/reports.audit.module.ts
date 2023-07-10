module Reports {
    export const auditModule = angular.module("reports.audit",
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
        angular.bootstrap(document.getElementById("reports.audit"), ["reports.audit"]);
    });
}
