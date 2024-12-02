namespace admin.status {
    export const statusModule = angular.module("admin.status",
            [
                "tokenmgmt", "gateway", "ngResource", "ngAnimate", "treasure-overlay-spinner",
                "ui.router", "ui.bootstrap", "ngStorage", "account", "ngAria", "util", "checklist-model", 
                "jcs-autoValidate", "uic", "userprofile", "angular-confirm", "ngSanitize", "ngCsv",
            ])
    $(() => {
        angular.bootstrap(document.getElementById("admin.status"), ["admin.status"]);
    });
}
