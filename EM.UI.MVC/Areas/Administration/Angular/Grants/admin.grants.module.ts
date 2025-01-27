module admin.grants {
    export const grantsModule = angular.module("admin.grants",
        [
            "tokenmgmt",
            "gateway",
            "ngResource",
            "ngAnimate",
            "treasure-overlay-spinner",
            "ui.router",
            "account",
            "ngAria",
            "util",
            "checklist-model",
            "jcs-autoValidate",
            "uic",
            "userprofile",
            "admin.grants.services",
            "admin.documentManagement.listDirectives"
        ]
    );

    $(() => {
        angular.bootstrap(document.getElementById("admin.grants"), ["admin.grants"]);
    });
}
