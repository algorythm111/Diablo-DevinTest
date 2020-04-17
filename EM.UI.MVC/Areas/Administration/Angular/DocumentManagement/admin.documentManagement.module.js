(function(){
    angular.module("admin.documentManagement",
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
            "angular-confirm"
        ]);

    angular.element(document).ready(function () {
        angular.bootstrap(document.getElementById("admin.documentManagement"), ["admin.documentManagement"]);
    });
}) ();